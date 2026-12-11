using Greed.SaveLoad;
using System;
using System.IO;
using UnityEngine;

namespace Greed.Saving
{
    /// <summary>
    /// Save service. Knows nothing about actual game logic.
    /// Writes to a temp file and then swaps to prevent save loss from mid-write crash.
    /// TryLoad never throws, just return false on corrupt file and start a fresh profile.
    /// </summary>
    public class JsonFileSaveService : ISaveService
    {
        private readonly string path;

        public JsonFileSaveService(string fileName = "profile.json")
        {
            path = Path.Combine(Application.persistentDataPath, fileName);
        }

        public void Save(ProfileSaveData profile)
        {
            string json = JsonUtility.ToJson(profile, true); // true = readable formatting
            string tempPath = path + ".tmp";

            File.WriteAllText(tempPath, json);

            if (File.Exists(path)) { File.Replace(tempPath, path, null); }
            else { File.Move(tempPath, path); }
        }

        public bool TryLoad(out ProfileSaveData profile)
        {
            profile = null;
            if (!File.Exists(path)) { return false; }

            try
            {
                profile = JsonUtility.FromJson<ProfileSaveData>(File.ReadAllText(path));
                return profile != null;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Save file unreadable, starting fresh: {e.Message}");
                return false;
            }
        }

        public void Delete()
        {
            if (File.Exists(path)) { File.Delete(path); }
        }
    }
}