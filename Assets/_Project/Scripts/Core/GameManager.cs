using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lingo.Core
{
    public enum GameState { Boot, Menu, Loading, InGame, Paused }

    public struct GameStateChanged : IGameEvent
    {
        public GameState Previous;
        public GameState Current;
    }

    public class GameManager : Singleton<GameManager>
    {
        [SerializeField] private string menuSceneName = "Menu";

        public GameState State { get; private set; } = GameState.Boot;

        public void SetState(GameState next)
        {
            if (next == State) return;
            var prev = State;
            State = next;
            EventBus.Publish(new GameStateChanged { Previous = prev, Current = next });
        }

        public void LoadScene(string sceneName)
        {
            SetState(GameState.Loading);
            SceneManager.LoadSceneAsync(sceneName).completed += _ => SetState(GameState.InGame);
        }

        public void GoToMenu() => LoadScene(menuSceneName);
    }
}
