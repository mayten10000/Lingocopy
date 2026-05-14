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
        [SerializeField] private GameObject bathroomBackground;
        [SerializeField] private GameObject toothbrushBackground;

        [Header("Bathroom panels")]
        [SerializeField] private RectTransform leftBackground;
        [SerializeField] private RectTransform rightBackground;
        [SerializeField] private RectTransform showerCurtainLeft;
        [SerializeField] private RectTransform showerCurtainRight;
        [SerializeField] private float panelSlideDuration = 0.5f;

        [Header("Panel positions")]
        [SerializeField] private float leftPanelOnX = 0f;
        [SerializeField] private float leftPanelOffX = -800f;
        [SerializeField] private float rightPanelOnX = 0f;
        [SerializeField] private float rightPanelOffX = 800f;
        [SerializeField] private float curtainLeftOnX = -300f;
        [SerializeField] private float curtainRightOnX = 300f;

        [Header("Character")]
        [SerializeField] private SpriteSequencePlayer characterPlayer;
        [SerializeField] private Button characterButton;
        [SerializeField] private RectTransform characterRect;

        [Header("Character sizes")]
        [SerializeField] private Vector2 corridorCharacterSize = new Vector2(600f, 800f);
        [SerializeField] private Vector2 toothbrushCharacterSize = new Vector2(900f, 1200f);
        [SerializeField] private Vector2 bathroomCharacterSize = new Vector2(700f, 900f);

        [Header("Corridor animations")]
        [SerializeField] private Sprite[] runFrames;
        [SerializeField] private Sprite[] stoppingFrames;
        [SerializeField] private Sprite[] jumpFrames;

        [Header("Corridor — running positions")]
        [SerializeField] private Vector2 corridorStartPosition = new Vector2(-1400f, 0f);
        [SerializeField] private Vector2 corridorDoorPosition = new Vector2(0f, 0f);
        [SerializeField, Min(0.5f)] private float runDuration = 2.5f;

        [Header("Bathroom positions")]
        [SerializeField] private Vector2 toothbrushPosition = new Vector2(0f, -100f);
        [SerializeField] private Vector2 bathroomWashPosition = new Vector2(0f, 0f);

        [Header("Hint UI")]
        [SerializeField] private GameObject corridorHint;

        [Header("Tooth brushing animations (В ОДЕЖДЕ)")]
        [SerializeField] private Sprite[] idleTeethFrames;          // igra1_ozhidanie_zuby_panda
        [SerializeField] private Sprite[] idleBeforeWaterFrames;    // igra1_ozhidanie_pered_vodoy ← НОВОЕ
        [SerializeField] private Sprite[] openMouthFrames;          // igra1_otkryvaet_rot_panda
        [SerializeField] private Sprite[] brushingFrames;           // igra1_chistit_zuby_panda
        [SerializeField] private Sprite[] closeMouthFrames;         // igra1_zakryvaet_rot
        [SerializeField] private Sprite[] rinsingFrames;            // igra1_poloskaet_rot_panda
        [SerializeField] private Sprite[] teethCleanFrames;         // igra1_zuby_chistye_panda

        [Header("Washing animations (БЕЗ ОДЕЖДЫ)")]
        [SerializeField] private Sprite[] idleShowerFrames;
        [SerializeField] private Sprite[] washingFrames;
        [SerializeField] private Sprite[] showerFrames;

        [Header("Frame rate")]
        [SerializeField, Min(1f)] private float fps = 24f;

        [Header("Toothbrush")]
        [SerializeField] private DraggableItem toothbrushDraggable;
        [SerializeField] private Image toothbrushImage;
        [SerializeField] private Sprite toothbrushWithPaste;
        [SerializeField] private Sprite toothbrushWithoutPaste;

        [Header("Foam (пена во рту)")]
        [SerializeField] private GameObject[] foamSpots;
        [SerializeField] private float foamActivationRadius = 200f;

        [Header("Water Glass")]
        [SerializeField] private GameObject waterGlassVisual;
        [SerializeField] private Image waterGlassImage;
        [SerializeField] private Sprite glassEmptySprite;
        [SerializeField] private Sprite glassFullSprite;
        [SerializeField] private DraggableItem waterGlassDraggable;
        [SerializeField] private SpriteSequencePlayer waterGlassPlayer;
        [SerializeField] private Sprite[] glassFillingFrames;
        [SerializeField] private Sprite[] waterFillingFrames;

        [Header("Bathroom items")]
        [SerializeField] private DraggableItem spongeDraggable;
        [SerializeField] private DraggableItem showerHeadDraggable;

        [Header("Flow")]
        [SerializeField] private GameObject completePanel;
        [SerializeField, Min(0f)] private float completeDelay = 3f;
        [SerializeField] private string nextSceneName = "MainMenu";

        private bool _characterTapped;
        private int _foamSpotsShown;
        private RectTransform _toothbrushRect;

        private void Start() => StartCoroutine(GameFlow());

        private IEnumerator GameFlow()
        {
            // === Начальное состояние ===
            if (corridorBackground != null) corridorBackground.SetActive(true);
            if (bathroomBackground != null) bathroomBackground.SetActive(false);
            if (toothbrushBackground != null) toothbrushBackground.SetActive(false);
            if (corridorHint != null) corridorHint.SetActive(false);
            if (toothbrushDraggable != null) toothbrushDraggable.gameObject.SetActive(false);
            if (waterGlassDraggable != null) waterGlassDraggable.gameObject.SetActive(false);
            if (waterGlassVisual != null) waterGlassVisual.SetActive(false);
            if (spongeDraggable != null) spongeDraggable.gameObject.SetActive(false);
            if (showerHeadDraggable != null) showerHeadDraggable.gameObject.SetActive(false);
            if (completePanel != null) completePanel.SetActive(false);
            HideAllFoam();
            if (leftBackground != null) leftBackground.gameObject.SetActive(false);
            if (rightBackground != null) rightBackground.gameObject.SetActive(false);
            if (showerCurtainLeft != null) showerCurtainLeft.gameObject.SetActive(false);
            if (showerCurtainRight != null) showerCurtainRight.gameObject.SetActive(false);

            SetCharacterSize(corridorCharacterSize);
            if (characterRect != null) characterRect.anchoredPosition = corridorStartPosition;

            // === ЭТАП 1: Коридор ===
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

            yield return PlayOnce(jumpFrames);

            // === ЭТАП 2: Чистка зубов (В ОДЕЖДЕ) ===
            if (corridorBackground != null) corridorBackground.SetActive(false);
            if (bathroomBackground != null) bathroomBackground.SetActive(true);
            if (toothbrushBackground != null) toothbrushBackground.SetActive(true);

            SetCharacterSize(toothbrushCharacterSize);
            if (characterRect != null) characterRect.anchoredPosition = toothbrushPosition;

            if (leftBackground != null)
            {
                leftBackground.gameObject.SetActive(true);
                var p = leftBackground.anchoredPosition; p.x = leftPanelOnX;
                leftBackground.anchoredPosition = p;
            }
            if (rightBackground != null)
            {
                rightBackground.gameObject.SetActive(true);
                var p = rightBackground.anchoredPosition; p.x = rightPanelOnX;
                rightBackground.anchoredPosition = p;
            }

            // Стакан пустой с самого начала
            if (waterGlassVisual != null) waterGlassVisual.SetActive(true);
            if (waterGlassImage != null && glassEmptySprite != null)
                waterGlassImage.sprite = glassEmptySprite;

            // Idle анимация
            PlayLoop(idleTeethFrames);

            // Щётка с пастой
            if (toothbrushImage != null) toothbrushImage.sprite = toothbrushWithPaste;
            if (toothbrushDraggable != null)
            {
                toothbrushDraggable.gameObject.SetActive(true);
                _toothbrushRect = toothbrushDraggable.GetComponent<RectTransform>();
            }

            // Открывает рот
            yield return PlayOnce(openMouthFrames);

            // === Игрок водит щёткой по зубам ===
            _foamSpotsShown = 0;
            HideAllFoam();

            int totalFoamSpots = foamSpots != null ? foamSpots.Length : 0;

            if (toothbrushDraggable != null)
                toothbrushDraggable.OnDragging += OnBrushMoved;

            PlayLoop(brushingFrames);

            while (_foamSpotsShown < totalFoamSpots)
                yield return null;

            if (toothbrushDraggable != null)
                toothbrushDraggable.OnDragging -= OnBrushMoved;

            // Меняем спрайт на без пасты ДО отпускания
            if (toothbrushImage != null) toothbrushImage.sprite = toothbrushWithoutPaste;

            // Ждём отпускания — щётка вернётся без пасты
            bool released = false;
            Action releaseHandler = () => released = true;
            if (toothbrushDraggable != null)
                toothbrushDraggable.OnReleased += releaseHandler;
            yield return new WaitUntil(() => released);
            if (toothbrushDraggable != null)
                toothbrushDraggable.OnReleased -= releaseHandler;

            // Зубы чистые
            yield return PlayOnce(teethCleanFrames);

            // Пена исчезает
            HideAllFoam();

            // Закрывает рот
            yield return PlayOnce(closeMouthFrames);

            // === Ожидание перед стаканом ===
            PlayLoop(idleBeforeWaterFrames); // ← igra1_ozhidanie_pered_vodoy

            // Стакан — вода наливается
            if (waterGlassPlayer != null && glassFillingFrames != null && glassFillingFrames.Length > 0)
            {
                bool glassFilled = false;
                Action onFilled = () => glassFilled = true;
                waterGlassPlayer.OnSequenceComplete += onFilled;
                waterGlassPlayer.Frames = glassFillingFrames;
                waterGlassPlayer.Loop = false;
                waterGlassPlayer.Fps = fps;
                waterGlassPlayer.Play();
                while (!glassFilled) yield return null;
                waterGlassPlayer.OnSequenceComplete -= onFilled;
            }

            // Стакан полный
            if (waterGlassImage != null && glassFullSprite != null)
                waterGlassImage.sprite = glassFullSprite;
            if (waterGlassPlayer != null) waterGlassPlayer.Stop();

            // Теперь стакан можно тащить
            if (waterGlassDraggable != null) waterGlassDraggable.gameObject.SetActive(true);
            yield return WaitForDrop(waterGlassDraggable);

            // Вода убывает + полощет
            if (waterGlassPlayer != null && waterFillingFrames != null && waterFillingFrames.Length > 0)
            {
                waterGlassPlayer.Frames = waterFillingFrames;
                waterGlassPlayer.Loop = false;
                waterGlassPlayer.Fps = fps;
                waterGlassPlayer.Play();
            }
            yield return PlayOnce(rinsingFrames);

            // === ПЕРЕХОД к душу ===
            if (toothbrushBackground != null) toothbrushBackground.SetActive(false);

            yield return Parallel(
                SlideX(leftBackground, leftPanelOnX, leftPanelOffX, panelSlideDuration),
                SlideX(rightBackground, rightPanelOnX, rightPanelOffX, panelSlideDuration)
            );
            if (leftBackground != null) leftBackground.gameObject.SetActive(false);
            if (rightBackground != null) rightBackground.gameObject.SetActive(false);

            SetCharacterSize(bathroomCharacterSize);
            if (characterRect != null) characterRect.anchoredPosition = bathroomWashPosition;

            if (showerCurtainLeft != null)
            {
                showerCurtainLeft.gameObject.SetActive(true);
                var p = showerCurtainLeft.anchoredPosition; p.x = leftPanelOffX;
                showerCurtainLeft.anchoredPosition = p;
            }
            if (showerCurtainRight != null)
            {
                showerCurtainRight.gameObject.SetActive(true);
                var p = showerCurtainRight.anchoredPosition; p.x = rightPanelOffX;
                showerCurtainRight.anchoredPosition = p;
            }
            yield return Parallel(
                SlideX(showerCurtainLeft, leftPanelOffX, curtainLeftOnX, panelSlideDuration),
                SlideX(showerCurtainRight, rightPanelOffX, curtainRightOnX, panelSlideDuration)
            );

            // === ЭТАП 3: Мойка (БЕЗ ОДЕЖДЫ) ===
            PlayLoop(idleShowerFrames);
            if (spongeDraggable != null)
            {
                spongeDraggable.gameObject.SetActive(true);
                yield return WaitForDrop(spongeDraggable);
            }
            yield return PlayOnce(washingFrames);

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

        private void OnBrushMoved()
        {
            if (foamSpots == null || _toothbrushRect == null) return;
            if (_foamSpotsShown >= foamSpots.Length) return;

            var nextSpot = foamSpots[_foamSpotsShown];
            if (nextSpot == null) return;

            var spotRect = nextSpot.GetComponent<RectTransform>();
            if (spotRect == null) return;

            // World position для точного сравнения
            float dist = Vector3.Distance(
                _toothbrushRect.position,
                spotRect.position
            );

            if (dist <= foamActivationRadius)
            {
                nextSpot.SetActive(true);
                _foamSpotsShown++;
            }
        }

        private void HideAllFoam()
        {
            if (foamSpots == null) return;
            foreach (var spot in foamSpots)
                if (spot != null) spot.SetActive(false);
            _foamSpotsShown = 0;
        }

        private void SetCharacterSize(Vector2 size)
        {
            if (characterRect == null) return;
            characterRect.sizeDelta = size;
        }

        private void OnCharacterTapped() => _characterTapped = true;

        private IEnumerator WaitForDrop(DraggableItem item)
        {
            if (item == null) yield break;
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
                characterRect.anchoredPosition = Vector2.Lerp(
                    corridorStartPosition, corridorDoorPosition, eased);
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