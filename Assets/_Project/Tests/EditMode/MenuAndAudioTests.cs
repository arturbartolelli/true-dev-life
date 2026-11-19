using NUnit.Framework;
using TrueDevLife.Audio;
using TrueDevLife.UI;
using UnityEngine;

namespace TrueDevLife.Tests
{
    public class MenuAndAudioTests
    {
        [TestCase(0f, "00:00")]
        [TestCase(-1f, "00:00")]
        [TestCase(.1f, "00:01")]
        [TestCase(90f, "01:30")]
        [TestCase(60.01f, "01:01")]
        public void ResultTime_NeverShowsNegativeOrTruncatedSecond(float seconds, string expected) =>
            Assert.AreEqual(expected, GameMenus.FormatTime(seconds));

        [TestCase("MainMenu")]
        [TestCase("Level1")]
        [TestCase("Level2")]
        [TestCase("Level3")]
        [TestCase("Level4")]
        [TestCase("Level5")]
        [TestCase("Story_Prologo")]
        [TestCase("FinalRun")]
        [TestCase("EndingGood")]
        [TestCase("EndingBad")]
        [TestCase("Credits")]
        public void EveryCampaignContext_HasAnImportableMusicClip(string scene)
        {
            var clip = Resources.Load<AudioClip>("Audio/Music/" + GameAudio.TrackFor(scene));
            Assert.NotNull(clip, scene + ": faixa ausente ou inválida.");
            Assert.Greater(clip.length, 0);
        }

        [Test]
        public void Endings_HaveDifferentMusic() =>
            Assert.AreNotEqual(GameAudio.TrackFor("EndingGood"), GameAudio.TrackFor("EndingBad"));

        [Test]
        public void RequiredEffects_AndAmbience_Exist()
        {
            string[] names = { "switch_001", "confirmation_001", "back_001", "select_002", "error_006",
                "open_002", "bong_001", "error_004", "drop_003", "tick_001", "click_002", "confirmation_004" };
            foreach (string name in names) Assert.NotNull(Resources.Load<AudioClip>("Audio/Sfx/" + name), name);
            Assert.NotNull(Resources.Load<AudioClip>("Audio/Ambience/ComputerHum"));
        }
    }
}
