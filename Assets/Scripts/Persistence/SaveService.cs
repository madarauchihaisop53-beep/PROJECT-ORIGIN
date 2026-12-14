using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectOrigin.Persistence
{
    [Serializable]
    public sealed class OriginSaveData
    {
        public int schemaVersion = 1;
        public List<string> discoveries = new List<string>();
    }

    /// <summary>Offline-first, versioned JSON save. Migrations are explicit and must preserve unknown newer data.</summary>
    public static class SaveService
    {
        private const string Key = "project_origin_save";
        private const string RecoveryKey = "project_origin_save_recovery";
        private const int CurrentSchemaVersion = 1;
        private static OriginSaveData _cached;
        private static bool _writesDisabled;
        public static bool IsReadOnly
        {
            get
            {
                if (_cached == null) Load();
                return _writesDisabled;
            }
        }

        public static OriginSaveData Data
        {
            get
            {
                if (_cached == null) Load();
                return _cached;
            }
        }

#if UNITY_EDITOR
        internal static void ClearCacheForTests()
        {
            _cached = null;
            _writesDisabled = false;
        }
#endif

        public static void Load()
        {
            var json = PlayerPrefs.GetString(Key, string.Empty);
            if (string.IsNullOrEmpty(json)) { _cached = new OriginSaveData(); _writesDisabled = false; return; }
            try
            {
                _cached = JsonUtility.FromJson<OriginSaveData>(json) ?? new OriginSaveData();
                if (_cached.schemaVersion > CurrentSchemaVersion)
                {
                    _writesDisabled = true;
                    Debug.LogError("Save schema is newer than this game build. Profile is read-only to prevent data loss.");
                    if (_cached.discoveries == null) _cached.discoveries = new List<string>();
                    return;
                }
                _writesDisabled = false;
                Migrate(_cached);
            }
            catch (Exception exception)
            {
                // Keep a copy of malformed data before any later save replaces the active key.
                if (!PlayerPrefs.HasKey(RecoveryKey))
                {
                    PlayerPrefs.SetString(RecoveryKey, json);
                    PlayerPrefs.Save();
                }
                Debug.LogWarning("Save data could not be read; a recovery copy was retained. " + exception.Message);
                _writesDisabled = false;
                _cached = new OriginSaveData();
            }
        }

        public static bool RecordDiscovery(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return false;
            var data = Data;
            if (_writesDisabled || data.discoveries.Contains(id)) return false;
            data.discoveries.Add(id);
            Persist();
            return true;
        }

        public static void Persist()
        {
            if (_writesDisabled) return;
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        private static void Migrate(OriginSaveData data)
        {
            if (data.schemaVersion > CurrentSchemaVersion) throw new InvalidOperationException("Save schema is newer than this game build.");
            if (data.discoveries == null) data.discoveries = new List<string>();
            data.schemaVersion = CurrentSchemaVersion;
        }
    }
}
