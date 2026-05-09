using System;
using System.Collections;
using Lingo.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lingo.Gameplay
{
    public class ShowerGameController : MonoBehaviour
    {
        [Header("Animation Players")]
        [SerializeField] private SpriteSequencePlayer characterPlayer;
        [SerializeField] private SpriteSequencePlayer bubblesPlayer;

        [Header("Character frames (Panda)")]
        [SerializeField] private Sprite[] undressingFrames;
        [SerializeField] private Sprite[] waitingShowerFrames;
        [SerializeField] private Sprite[] showeringFrames;
        [SerializeField] private Sprite[] washingFrames;

        [Header("Frame rate")]
        [SerializeField, Min(1f)] private float fps = 24f;

        [Header("Interactive items")]
        [SerializeField] private DraggableItem showerHeadDraggable;
        [SerializeField] private DraggableItem spongeDraggable;

        [Header("UI / Flow")]
        [SerializeField] private GameObject completePanel;
        [SerializeField, Min(0f)] private float completeDelay = 2f;
        [SerializeField] private string nextSceneName = "MainMenu";

        private void Start()
        {
            StartCoroutine(GameFlow());
        }

        private IEnumerator GameFlow()
        {
            if (showerHeadDraggable != null) showerHeadDraggable.gameObject.SetActive(false);
            if (spongeDraggable != null) spongeDraggable.gameObject.SetActive(false);
            if (completePanel != null) completePanel.SetActive(false);
            if (bubblesPlayer != null) bubblesPlayer.gameObject.SetActive(false);

            yield return PlayOnce(undressingFrames);

            PlayLoop(waitingShowerFrames);
            yield return WaitForDrop(showerHeadDraggable);

            yield return PlayOnce(showeringFrames);

            PlayLoop(waitingShowerFrames);
            yield return WaitForDrop(spongeDraggable);

            if (bubblesPlayer != null)
            {
                bubblesPlayer.gameObject.SetActive(true);
                bubblesPlayer.Loop = true;
                bubblesPlayer.Play();
            }
            yield return PlayOnce(washingFrames);
            if (bubblesPlayer != null)
            {
                bubblesPlayer.Stop();
                bubblesPlayer.gameObject.SetActive(false);
            }

            if (completePanel != null) completePanel.SetActive(true);
            yield return new WaitForSeconds(completeDelay);

            if (!string.IsNullOrEmpty(nextSceneName))
                SceneManager.LoadScene(nextSceneName);
        }

        private IEnumerator WaitForDrop(DraggableItem item)
        {
            if (item == null) yield break;
            item.gameObject.SetActive(true);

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
    }
}
