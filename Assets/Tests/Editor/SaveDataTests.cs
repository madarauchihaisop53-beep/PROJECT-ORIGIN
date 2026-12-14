using System.Text.RegularExpressions;
using NUnit.Framework;
using ProjectOrigin.Persistence;
using UnityEngine;
using UnityEngine.TestTools;

namespace ProjectOrigin.Tests
{
    public sealed class SaveDataTests
    {
        private const string SaveKey = "project_origin_save";
        private const string RecoveryKey = "project_origin_save_recovery";
        private bool _hadSave;
        private bool _hadRecovery;
        private string _previousSave;
        private string _previousRecovery;

        [SetUp]
        public void SetUp()
        {
            _hadSave = PlayerPrefs.HasKey(SaveKey);
            _hadRecovery = PlayerPrefs.HasKey(RecoveryKey);
            _previousSave = PlayerPrefs.GetString(SaveKey, string.Empty);
            _previousRecovery = PlayerPrefs.GetString(RecoveryKey, string.Empty);
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.DeleteKey(RecoveryKey);
            SaveService.ClearCacheForTests();
            SaveService.Load();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.DeleteKey(RecoveryKey);
            if (_hadSave) PlayerPrefs.SetString(SaveKey, _previousSave);
            if (_hadRecovery) PlayerPrefs.SetString(RecoveryKey, _previousRecovery);
            PlayerPrefs.Save();
            SaveService.ClearCacheForTests();
        }

        [Test]
        public void NewProfileStartsAtSchemaOneWithNoDiscoveries()
        {
            Assert.That(SaveService.Data.schemaVersion, Is.EqualTo(1));
            Assert.That(SaveService.Data.discoveries, Is.Empty);
            Assert.That(SaveService.IsReadOnly, Is.False);
        }

        [Test]
        public void RecordDiscoveryPersistsAndDuplicateIdsAreIgnored()
        {
            Assert.That(SaveService.RecordDiscovery("first_resonance"), Is.True);
            Assert.That(SaveService.RecordDiscovery("first_resonance"), Is.False);
            Assert.That(SaveService.Data.discoveries, Is.EqualTo(new[] { "first_resonance" }));
        }

        [Test]
        public void SaveRoundTripsThroughJsonSerialization()
        {
            Assert.That(SaveService.RecordDiscovery("watcher_stone"), Is.True);
            var json = PlayerPrefs.GetString(SaveKey);
            Assert.That(json, Does.Contain("watcher_stone"));

            SaveService.Load();
            Assert.That(SaveService.Data.schemaVersion, Is.EqualTo(1));
            Assert.That(SaveService.Data.discoveries, Is.EqualTo(new[] { "watcher_stone" }));
        }

        [Test]
        public void MalformedSaveIsCopiedToRecoveryAndStartsFresh()
        {
            const string malformed = "{ definitely not valid JSON";
            PlayerPrefs.SetString(SaveKey, malformed);
            PlayerPrefs.Save();
            LogAssert.Expect(LogType.Warning, new Regex("^Save data could not be read; a recovery copy was retained\\."));

            SaveService.Load();

            Assert.That(PlayerPrefs.GetString(RecoveryKey), Is.EqualTo(malformed));
            Assert.That(SaveService.Data.discoveries, Is.Empty);
            Assert.That(SaveService.IsReadOnly, Is.False);
        }

        [Test]
        public void NewerSchemaRemainsReadOnlyAndIsNotOverwritten()
        {
            var future = new OriginSaveData { schemaVersion = 99 };
            future.discoveries.Add("future_discovery");
            var originalJson = JsonUtility.ToJson(future);
            PlayerPrefs.SetString(SaveKey, originalJson);
            PlayerPrefs.Save();
            LogAssert.Expect(LogType.Error, "Save schema is newer than this game build. Profile is read-only to prevent data loss.");

            SaveService.Load();

            Assert.That(SaveService.IsReadOnly, Is.True);
            Assert.That(SaveService.Data.discoveries, Does.Contain("future_discovery"));
            Assert.That(SaveService.RecordDiscovery("new_marker"), Is.False);
            Assert.That(PlayerPrefs.GetString(SaveKey), Is.EqualTo(originalJson));
        }
    }
}
