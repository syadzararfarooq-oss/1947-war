using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace War1947.SaveSystem
{
    /// <summary>Three local save slots. Scene and registered object state are stored under persistentDataPath.</summary>
    [DisallowMultipleComponent]
    public sealed class SaveGameManager : MonoBehaviour
    {
        public const int SlotCount = 3;
        private const string FilePrefix = "1947war_save_slot_";
        private static SaveGameManager instance;

        [Serializable] private sealed class SaveEntry { public string id; public string state; }
        [Serializable] private sealed class SaveFile
        {
            public int formatVersion = 1;
            public string sceneName;
            public string savedAtUtc;
            public float sessionElapsedSeconds;
            public List<SaveEntry> entries = new List<SaveEntry>();
        }

        private float sessionElapsedSeconds;
        private SaveFile pendingLoad;
        private Coroutine restoreRoutine;
        public static SaveGameManager Instance => instance;
        public float SessionElapsedSeconds => sessionElapsedSeconds;

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void Update() { sessionElapsedSeconds += Time.unscaledDeltaTime; }

        private void OnDestroy()
        {
            if (instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }

        public bool SaveSlot(int slot)
        {
            if (!IsValidSlot(slot)) return false;
            SaveFile save = new SaveFile
            {
                sceneName = SceneManager.GetActiveScene().name,
                savedAtUtc = DateTime.UtcNow.ToString("o"),
                sessionElapsedSeconds = sessionElapsedSeconds
            };
            MonoBehaviour[] behaviours = FindObjectsOfType<MonoBehaviour>(true);
            HashSet<string> ids = new HashSet<string>();
            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (!(behaviour is IGameSaveParticipant participant)) continue;
                if (string.IsNullOrWhiteSpace(participant.SaveId) || !ids.Add(participant.SaveId))
                {
                    Debug.LogError("Save skipped: every save participant needs a non-empty, unique SaveId.");
                    return false;
                }
                save.entries.Add(new SaveEntry { id = participant.SaveId, state = participant.CaptureSaveState() });
            }
            try { File.WriteAllText(GetSlotPath(slot), JsonUtility.ToJson(save, true)); return true; }
            catch (Exception exception)
            {
                Debug.LogError("Could not write save slot " + slot + ": " + exception.Message);
                return false;
            }
        }

        public bool LoadSlot(int slot)
        {
            if (!IsValidSlot(slot)) return false;
            string path = GetSlotPath(slot);
            if (!File.Exists(path)) return false;
            try
            {
                SaveFile save = JsonUtility.FromJson<SaveFile>(File.ReadAllText(path));
                if (save == null || save.formatVersion != 1 || string.IsNullOrWhiteSpace(save.sceneName)) return false;
                pendingLoad = save;
                sessionElapsedSeconds = save.sessionElapsedSeconds;
                SceneManager.LoadScene(save.sceneName);
                return true;
            }
            catch (Exception exception)
            {
                pendingLoad = null;
                Debug.LogError("Could not load save slot " + slot + ": " + exception.Message);
                return false;
            }
        }

        public bool HasSave(int slot) => IsValidSlot(slot) && File.Exists(GetSlotPath(slot));

        public bool DeleteSave(int slot)
        {
            if (!IsValidSlot(slot)) return false;
            string path = GetSlotPath(slot);
            if (!File.Exists(path)) return true;
            try { File.Delete(path); return true; }
            catch (Exception exception)
            {
                Debug.LogError("Could not delete save slot " + slot + ": " + exception.Message);
                return false;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (pendingLoad == null || scene.name != pendingLoad.sceneName) return;
            if (restoreRoutine != null) StopCoroutine(restoreRoutine);
            restoreRoutine = StartCoroutine(RestoreAfterSceneInitialization(scene.name));
        }

        // SceneManager.sceneLoaded fires before scene objects have completed Start().
        // Wait one frame so scene bootstraps can create their runtime objects first.
        private IEnumerator RestoreAfterSceneInitialization(string sceneName)
        {
            yield return null;
            if (pendingLoad == null || SceneManager.GetActiveScene().name != sceneName || pendingLoad.sceneName != sceneName)
            {
                restoreRoutine = null;
                yield break;
            }

            Dictionary<string, IGameSaveParticipant> participants = new Dictionary<string, IGameSaveParticipant>();
            MonoBehaviour[] behaviours = FindObjectsOfType<MonoBehaviour>(true);
            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour is IGameSaveParticipant participant &&
                    !string.IsNullOrWhiteSpace(participant.SaveId) && !participants.ContainsKey(participant.SaveId))
                    participants.Add(participant.SaveId, participant);
            }
            foreach (SaveEntry entry in pendingLoad.entries)
            {
                if (entry != null && participants.TryGetValue(entry.id, out IGameSaveParticipant participant))
                    participant.RestoreSaveState(entry.state);
                else
                    Debug.LogWarning("Save participant missing during load: " + (entry == null ? "(null)" : entry.id));
            }
            sessionElapsedSeconds = pendingLoad.sessionElapsedSeconds;
            pendingLoad = null;
            restoreRoutine = null;
        }

        private static bool IsValidSlot(int slot) => slot >= 1 && slot <= SlotCount;
        private static string GetSlotPath(int slot) =>
            Path.Combine(Application.persistentDataPath, FilePrefix + slot + ".json");
    }
}
