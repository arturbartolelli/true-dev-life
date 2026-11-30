using System.Collections.Generic;
using NUnit.Framework;
using TrueDevLife.Core;

namespace TrueDevLife.Tests
{
    public class SecretSeedTests
    {
        sealed class MemoryStore : IProgressStore
        {
            readonly Dictionary<string, string> values = new();
            public string GetString(string key) => values.TryGetValue(key, out var v) ? v : null;
            public void SetString(string key, string value) => values[key] = value;
            public void DeleteKey(string key) => values.Remove(key);
            public void Flush() { }
        }

        [Test]
        public void OneSeedPerLevelFiveInTotal() => Assert.AreEqual(5, SecretSeedLog.Total);

        [Test]
        public void EachLevelCountsOnce()
        {
            var log = new SecretSeedLog(new MemoryStore());
            Assert.IsTrue(log.Register("Level1"));
            Assert.IsFalse(log.Register("Level1"));
            Assert.IsTrue(log.Register("Level3"));
            Assert.AreEqual(2, log.Count);
            Assert.IsTrue(log.Has("Level3"));
            Assert.IsFalse(log.Has("Level2"));
        }

        [Test]
        public void SurvivesANewInstanceOverTheSameStore()
        {
            var store = new MemoryStore();
            new SecretSeedLog(store).Register("Level2");
            Assert.AreEqual(1, new SecretSeedLog(store).Count);
        }

        [Test]
        public void ClearResetsTheCount()
        {
            var log = new SecretSeedLog(new MemoryStore());
            log.Register("Level1"); log.Register("Level2");
            log.Clear();
            Assert.AreEqual(0, log.Count);
        }

        [Test]
        public void InvalidNamesAreIgnored()
        {
            var log = new SecretSeedLog(new MemoryStore());
            Assert.IsFalse(log.Register(""));
            Assert.IsFalse(log.Register("a,b"));
            Assert.AreEqual(0, log.Count);
        }
    }
}
