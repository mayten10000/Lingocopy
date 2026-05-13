using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Lingo.Core
{
    [Serializable]
    public class StarEntry
    {
        public string SceneId;
        public int Stars;
    }

    [Serializable]
    public class SaveData
    {
        public int Version = 1;
        public string ProfileName = "Player";
        public List<string> CompletedScenes = new();
        public List<StarEntry> Stars = new();
        public float MusicVolume = 1f;
        public float SfxVolume = 1f;

        public int GetStars(string sceneId)
        {
            var e = Stars.Find(s => s.SceneId == sceneId);
            return e != null ? e.Stars : 0;
        }

        public void SetStars(string sceneId, int stars)
        {
            var e = Stars.Find(s => s.SceneId == sceneId);
            if (e == null) Stars.Add(new StarEntry { SceneId = sceneId, Stars = stars });
            else if (stars > e.Stars) e.Stars = stars;
        }
    }

    public class SaveSystem : Singleton<SaveSystem>
    {
        private const string FileName = "save.json";
        private string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        public SaveData Data { get; private set; } = new();

        protected override void Awake()
        {
            base.Awake();
            Load();
        }

        public void Load()
        {
            if (!File.Exists(SavePath))
            {
                Data = new SaveData();
                return;
            }
            try
            {
                var json = File.ReadAllText(SavePath);
                Data = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] failed to load: {e.Message}");
                Data = new SaveData();
            }
        }

        public void Save()
        {
            try
            {
                var json = JsonUtility.ToJson(Data, prettyPrint: true);
                File.WriteAllText(SavePath, json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] failed to save: {e.Message}");
            }
        }

        public void MarkCompleted(string sceneId, int stars)
        {
            if (!Data.CompletedScenes.Contains(sceneId)) Data.CompletedScenes.Add(sceneId);
            Data.SetStars(sceneId, stars);
            Save();
        }
    }
}
