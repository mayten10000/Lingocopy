using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Lingo.Core;

namespace Lingo.Gameplay
{
    public class MorningRoutineController : MonoBehaviour
    {
        [Header("Backgrounds")]
        [SerializeField] private GameObject corridorBackground;
        [SerializeField] private GameObject toothbrushBackground; // table_empty
        [SerializeField] private GameObject bathroomBackground;   // bathroom_background

        [Header("Bathroom panels")]
        [SerializeField] private RectTransform leftBackground;       // left_background
        [SerializeField] private RectTransform rightBackground;      // right_background
        [SerializeField] private RectTransform showerCurtainLeft;    // shower_curtain_left
        [SerializeField] private RectTransform showerCurtainRight;   // shower_curtain_right
        [SerializeField] private float panelSlideDuration = 0.5f;

        [Header("Panel positions")]
        [SerializeField] private float leftPanelOnX = -400f;
        [SerializeField] private float leftPanelOffX = -1400f;
        [SerializeField] private float rightPanelOnX = 400f;
        [SerializeField] private float rightPanelOffX = 1400f;
        [SerializeField] private float curtainLeftOnX = -300f;
        [SerializeField] private float curtainRightOnX = 300f;

        [Header("Character")]
        [SerializeField] private SpriteSequencePlayer characterPlayer;
        [SerializeField] private Button characterButton;
        [SerializeField] private RectTransform characterRect;

        [Header("Corridor animations")]
        [SerializeField] private Sprite[] runFrames;
        [SerializeField] private Sprite[] stoppingFrames;

        [Header("Corridor — running positions")]
        [SerializeField] private Vector2 corridorStartPosition = new Vector2(-1400f, 0f);
        [SerializeField] private Vector2 corridorDoorPosition = new Vector2(0f, 0f);
        [SerializeField, Min(0.5f)] private float runDuration = 2.5f;

        [Header("Bathroom positions")]
        [SerializeField] private Vector2 toothbrushPosition = new Vector2(150f, 200f);
        [SerializeField] private Vector2 bathroomWashPosition = new Vector2(0f, 0f);

        [Header("Hint UI")]
        [SerializeField] private GameObject corridorHint;

        [Header("Tooth brushing animations (В ОДЕЖДЕ)")]
        [SerializeField] private Sprite[] idleTeethFrames;
        [SerializeField] private Sprite[] openMouthFrames;
        [SerializeField] private Sprite[] brushingFrames;
        [SerializeField] private Sprite[] closeMouthFrames;
        [SerializeField] private Sprite[] rinsingFrames;
        [SerializeField] private Sprite[] teethCleanFrames;

        [Header("Washing animations (БЕЗ ОДЕЖДЫ)")]
        [SerializeField] private Sprite[] idleShowerFrames;
        [SerializeField] private Sprite[] washingFrames;
        [SerializeField] private Sprite[] showerFrames;

        [Header("Frame rate")]
        [SerializeField, Min(1f)] private float fps = 24f;

        [Header("Bathroom items")]
        [SerializeField] private DraggableItem toothbrushDraggable;
        [SerializeField] private DraggableItem waterGlassDraggable;
        [SerializeField] private DraggableItem spongeDraggable;
        [SerializeField] private DraggableItem showerHeadDraggable;

        [Header("Flow")]
        [SerializeField] private GameObject completePanel;
        [SerializeField, Min(0f)] private float completeDelay = 3f;
        [SerializeField] private string nextSceneName = "MainMenu";

        private bool _characterTapped;

        private void Start() => StartCoroutine(GameFlow());

        private IEnumerator GameFlow()
        {
            // === Начальное состояние ===
            if (corridorBackground != null) corridorBackground.SetActive(true);
            if (toothbrushBackground != null) toothbrushBackground.SetActive(false);
            if (bathroomBackground != null) bathroomBackground.SetActive(false);
            if (corridorHint != null) corridorHint.SetActive(false);
            if (toothbrushDraggable != null) toothbrushDraggable.gameObject.SetActive(false);
            if (waterGlassDraggable != null) waterGlassDraggable.gameObject.SetActive(false);
            if (spongeDraggable != null) spongeDraggable.gameObject.SetActive(false);
            if (showerHeadDraggable != null) showerHeadDraggable.gameObject.SetActive(false);
            if (completePanel != null) completePanel.SetActive(false);

            // Шторки скрыты, боковые панели на месте
            if (showerCurtainLeft != null) showerCurtainLeft.gameObject.SetActive(false);
            if (showerCurtainRight != null) showerCurtainRight.gameObject.SetActive(false);
            if (leftBackground != null)
            {
                leftBackground.gameObject.SetActive(true);
                var p = leftBackground.anchoredPosition;
                p.x = leftPanelOnX;
                leftBackground.anchoredPosition = p;
            }
            if (rightBackground != null)
            {
                rightBackground.gameObject.SetActive(true);
                var p = rightBackground.anchoredPosition;
                p.x = rightPanelOnX;
                rightBackground.anchoredPosition = p;
            }

            if (characterRect != null) characterRect.anchoredPosition = corridorStartPosition;

            // === ЭТАП 1: Коридор (В ОДЕЖДЕ) ===
            yield return RunToDoor();
            yield return PlayOnce(stoppingFrames);

            if (corridorHint != null) corridorHint.SetActive(true);
            if (characterButton != null)
            {
                _characterTapped = false;
                characterButton.onClick.AddListener(OnCharacterTapped);
                while (!_characterTapped) yield return null;
                characterButton.onClick.RemoveListener(OnCharacterTapped);
            }
            if (corridorHint != null) corridorHint.SetActive(false);

            // === ЭТАП 2: Чистка зубов — раковина (В ОДЕЖДЕ) ===
            if (corridorBackground != null) corridorBackground.SetActive(false);
            if (toothbrushBackground != null) toothbrushBackground.SetActive(true);
            if (characterRect != null) characterRect.anchoredPosition = toothbrushPosition;

            // --- 2a: Idle у раковины ---
            PlayLoop(idleTeethFrames);

            // --- 2b: Открывает рот, ждёт щётку ---
            yield return PlayOnce(openMouthFrames);
            if (toothbrushDraggable != null)
            {
                toothbrushDraggable.gameObject.SetActive(true);
                yield return WaitForDrop(toothbrushDraggable);
            }

            // --- 2c: Чистит зубы ---
            yield return PlayOnce(brushingFrames);

            // --- 2d: Закрывает рот ---
            yield return PlayOnce(closeMouthFrames);

            // --- 2e: Ждёт стакан воды ---
            PlayLoop(idleTeethFrames);
            if (waterGlassDraggable != null)
            {
                waterGlassDraggable.gameObject.SetActive(true);
                yield return WaitForDrop(waterGlassDraggable);
            }

            // --- 2f: Полощет рот ---
            yield return PlayOnce(rinsingFrames);

            // --- 2g: Зубы чистые ---
            yield return PlayOnce(teethCleanFrames);

            // === ПЕРЕХОД: боковые панели уезжают, заезжают шторки ===
            yield return Parallel(
                SlideX(leftBackground, leftPanelOnX, leftPanelOffX, panelSlideDuration),
                SlideX(rightBackground, rightPanelOnX, rightPanelOffX, panelSlideDuration)
            );
            leftBackground.gameObject.SetActive(false);
            rightBackground.gameObject.SetActive(false);

            if (toothbrushBackground != null) toothbrushBackground.SetActive(false);
            if (bathroomBackground != null) bathroomBackground.SetActive(true);
            if (characterRect != null) characterRect.anchoredPosition = bathroomWashPosition;

            // Шторки заезжают с краёв
            if (showerCurtainLeft != null)
            {
                showerCurtainLeft.gameObject.SetActive(true);
                var p = showerCurtainLeft.anchoredPosition;
                p.x = leftPanelOffX;
                showerCurtainLeft.anchoredPosition = p;
            }
            if (showerCurtainRight != null)
            {
                showerCurtainRight.gameObject.SetActive(true);
                var p = showerCurtainRight.anchoredPosition;
                p.x = rightPanelOffX;
                showerCurtainRight.anchoredPosition = p;
            }
            yield return Parallel(
                SlideX(showerCurtainLeft, leftPanelOffX, curtainLeftOnX, panelSlideDuration),
                SlideX(showerCurtainRight, rightPanelOffX, curtainRightOnX, panelSlideDuration)
            );

            // === ЭТАП 3: Мойка — ванна (БЕЗ ОДЕЖДЫ) ===

            // --- 3a: Губка ---
            PlayLoop(idleShowerFrames);
            if (spongeDraggable != null)
            {
                spongeDraggable.gameObject.SetActive(true);
                yield return WaitForDrop(spongeDraggable);
            }
            yield return PlayOnce(washingFrames);

            // --- 3b: Душ ---
            PlayLoop(idleShowerFrames);
            if (showerHeadDraggable != null)
            {
                showerHeadDraggable.gameObject.SetActive(true);
                yield return WaitForDrop(showerHeadDraggable);
            }
            yield return PlayOnce(showerFrames);

            // === ЭТАП 4: Завершение ===
            if (completePanel != null) completePanel.SetActive(true);
            yield return new WaitForSeconds(completeDelay);

            if (!string.IsNullOrEmpty(nextSceneName))
                SceneManager.LoadScene(nextSceneName);
        }

        private void OnCharacterTapped() => _characterTapped = true;

        private IEnumerator WaitForDrop(DraggableItem item)
        {
            bool dropped = false;
            Action handler = () => dropped = true;
            item.OnDroppedOnTarget += handler;
            while (!dropped) yield return null;
            item.OnDroppedOnTarget -= handler;
        }

        private void PlayLoop(Sprite[] frames)
        {
            if (characterPlayer == null || frames == null || frames.Length == 0) return;
            characterPlayer.Frames = frames;
            characterPlayer.Loop = true;
            characterPlayer.Fps = fps;
            characterPlayer.Play();
        }

        private IEnumerator PlayOnce(Sprite[] frames)
        {
            if (characterPlayer == null || frames == null || frames.Length == 0) yield break;
            bool done = false;
            Action handler = () => done = true;
            characterPlayer.OnSequenceComplete += handler;
            characterPlayer.Frames = frames;
            characterPlayer.Loop = false;
            characterPlayer.Fps = fps;
            characterPlayer.Play();
            while (!done) yield return null;
            characterPlayer.OnSequenceComplete -= handler;
        }

        private IEnumerator RunToDoor()
        {
            if (characterRect == null) yield break;
            PlayLoop(runFrames);
            float elapsed = 0f;
            characterRect.anchoredPosition = corridorStartPosition;
            while (elapsed < runDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / runDuration);
                float eased = 1f - (1f - t) * (1f - t);
                characterRect.anchoredPosition = Vector2.Lerp(corridorStartPosition, corridorDoorPosition, eased);
                yield return null;
            }
            characterRect.anchoredPosition = corridorDoorPosition;
            if (characterPlayer != null) characterPlayer.Stop();
        }

        private IEnumerator SlideX(RectTransform rect, float fromX, float toX, float duration)
        {
            if (rect == null) yield break;
            float elapsed = 0f;
            Vector2 pos = rect.anchoredPosition;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - (1f - t) * (1f - t);
                pos.x = Mathf.Lerp(fromX, toX, eased);
                rect.anchoredPosition = pos;
                yield return null;
            }
            pos.x = toX;
            rect.anchoredPosition = pos;
        }

        private IEnumerator Parallel(IEnumerator a, IEnumerator b)
        {
            bool doneA = false, doneB = false;
            StartCoroutine(Run(a, () => doneA = true));
            StartCoroutine(Run(b, () => doneB = true));
            while (!doneA || !doneB) yield return null;
        }

        private IEnumerator Run(IEnumerator routine, Action onDone)
        {
            yield return routine;
            onDone?.Invoke();
        }
    }
}