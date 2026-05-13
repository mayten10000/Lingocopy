namespace Lingo.Core
{
    public struct WordCompleted : IGameEvent
    {
        public string WordId;
        public int Stars;
    }

    public struct LetterTraced : IGameEvent
    {
        public string Letter;
        public bool Success;
    }

    public struct SceneCompleted : IGameEvent
    {
        public string SceneId;
        public int Stars;
    }
}
