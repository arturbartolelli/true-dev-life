using System.Collections.Generic;
using NUnit.Framework;
using TrueDevLife.Core;
using TrueDevLife.Level;

namespace TrueDevLife.Tests
{
    public class FinalRunRaceTests
    {
        [TestCase(Ending.Office, Ending.Farm)]
        [TestCase(Ending.Farm, Ending.Office)]
        public void FirstPortalDeterminesTheEnding(Ending first, Ending second)
        {
            var choice = new FinalRunRace();
            Assert.IsTrue(choice.Choose(first));
            Assert.IsFalse(choice.Choose(second));
            Assert.AreEqual(first, choice.Result);
        }

        [Test]
        public void NoPortalLeavesTheEndingUndecided()
        {
            var choice = new FinalRunRace();
            Assert.IsFalse(choice.Choose(Ending.None));
            Assert.AreEqual(Ending.None, choice.Result);
        }
    }

    public class ProgressSaveTests
    {
        sealed class MemoryStore : IProgressStore
        {
            public readonly Dictionary<string, string> Values = new();
            public int Flushes;
            public string GetString(string key) => Values.TryGetValue(key, out var v) ? v : null;
            public void SetString(string key, string value) => Values[key] = value;
            public void DeleteKey(string key) => Values.Remove(key);
            public void Flush() => Flushes++;
        }

        [Test]
        public void EmptyStore_HasNoSave()
        {
            var save = new ProgressSave(new MemoryStore());
            Assert.IsFalse(save.HasSave);
            Assert.IsNull(save.SavedScene);
        }

        [TestCase("Level1")]
        [TestCase("Story_Estagio")]
        [TestCase("FinalRun")]
        public void CampaignScene_IsSaved(string scene)
        {
            var save = new ProgressSave(new MemoryStore());
            Assert.IsTrue(save.Record(scene));
            Assert.AreEqual(scene, save.SavedScene);
        }

        [TestCase("MainMenu")]
        [TestCase("EndingBad")]
        [TestCase("EndingGood")]
        [TestCase("Credits")]
        [TestCase("")]
        [TestCase(null)]
        public void NonCampaignScene_DoesNotOverwriteSave(string scene)
        {
            var save = new ProgressSave(new MemoryStore());
            save.Record("FinalRun");
            Assert.IsFalse(save.Record(scene));
            Assert.AreEqual("FinalRun", save.SavedScene);
        }

        [Test]
        public void LaterScene_ReplacesSave_AndFlushes()
        {
            var store = new MemoryStore();
            var save = new ProgressSave(store);
            save.Record("Level1");
            save.Record("Story_Estagio");
            Assert.AreEqual("Story_Estagio", save.SavedScene);
            Assert.AreEqual(2, store.Flushes);
        }

        [Test]
        public void SameScene_IsNotWrittenAgain()
        {
            var store = new MemoryStore();
            var save = new ProgressSave(store);
            save.Record("Level2");
            Assert.IsFalse(save.Record("Level2"));
            Assert.AreEqual(1, store.Flushes);
        }

        [Test]
        public void Clear_RemovesSave()
        {
            var save = new ProgressSave(new MemoryStore());
            save.Record("Level3");
            save.Clear();
            Assert.IsFalse(save.HasSave);
        }

        [Test]
        public void SaveSurvivesNewInstance()
        {
            var store = new MemoryStore();
            new ProgressSave(store).Record("Level4");
            Assert.AreEqual("Level4", new ProgressSave(store).SavedScene);
        }
    }
}
