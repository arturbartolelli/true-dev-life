using NUnit.Framework;
using TrueDevLife.Level;

namespace TrueDevLife.Tests.EditMode
{
    public class VisualTierTests
    {
        [TestCase("Level1", 1)]
        [TestCase("Level3", 3)]
        [TestCase("Level5", 5)]
        [TestCase("FinalRun", 5)]
        [TestCase("Story_Prologo", 5)]
        [TestCase("MainMenu", 5)]
        public void TierFollowsLevel(string scene, int tier) =>
            Assert.AreEqual(tier, VisualTierRules.TierOf(scene));

        [Test]
        public void FirstLevelIsEntirelyFlat()
        {
            foreach (var role in new[] { VisualRole.Player, VisualRole.CodeBlock, VisualRole.Portal,
                         VisualRole.Enemy, VisualRole.Hazard, VisualRole.Prop })
                Assert.IsTrue(VisualTierRules.IsFlat(role, 1), role.ToString());
            Assert.IsFalse(VisualTierRules.ShowsBackground(1));
            Assert.IsTrue(VisualTierRules.FlatGround(1));
        }

        [Test]
        public void SecondLevelGivesSpritesToPlayerBlocksAndPortalOnly()
        {
            Assert.IsFalse(VisualTierRules.IsFlat(VisualRole.Player, 2));
            Assert.IsFalse(VisualTierRules.IsFlat(VisualRole.CodeBlock, 2));
            Assert.IsFalse(VisualTierRules.IsFlat(VisualRole.Portal, 2));
            Assert.IsTrue(VisualTierRules.IsFlat(VisualRole.Enemy, 2));
            Assert.IsTrue(VisualTierRules.IsFlat(VisualRole.Hazard, 2));
            Assert.IsFalse(VisualTierRules.FlatGround(2));
            Assert.IsTrue(VisualTierRules.ShowsBackground(2));
        }

        [Test]
        public void NothingIsFlatFromThirdLevelOn()
        {
            for (int tier = 3; tier <= 5; tier++)
                foreach (VisualRole role in System.Enum.GetValues(typeof(VisualRole)))
                    Assert.IsFalse(VisualTierRules.IsFlat(role, tier), role + " no degrau " + tier);
        }

        [Test]
        public void BackgroundSharpensAndGainsColorEachLevel()
        {
            for (int tier = 2; tier < 5; tier++)
            {
                Assert.Greater(VisualTierRules.BackgroundPixelation(tier), VisualTierRules.BackgroundPixelation(tier + 1));
                Assert.Less(VisualTierRules.BackgroundSaturation(tier), VisualTierRules.BackgroundSaturation(tier + 1));
            }
            Assert.AreEqual(1, VisualTierRules.BackgroundPixelation(5));
            Assert.AreEqual(1f, VisualTierRules.BackgroundSaturation(5));
        }
    }
}
