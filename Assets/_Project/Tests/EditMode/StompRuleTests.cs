using NUnit.Framework;
using TrueDevLife.Enemies;
using UnityEngine;

namespace TrueDevLife.Tests
{
    public class StompRuleTests
    {
        // Inimigo 1x1 apoiado no chão (y = 0): centro em y = 0.5, topo em y = 1.
        static readonly Bounds Enemy = new(new Vector3(0f, 0.5f), new Vector3(1f, 1f));

        static Bounds PlayerWithFeetAt(float feetY) =>
            new(new Vector3(0f, feetY + 0.75f), new Vector3(0.8f, 1.5f));

        [Test]
        public void FallingOntoHead_IsStomp()
        {
            Assert.IsTrue(StompRule.IsStomp(PlayerWithFeetAt(0.9f), -8f, Enemy));
        }

        [Test]
        public void WalkingIntoSide_IsDamage()
        {
            Assert.IsFalse(StompRule.IsStomp(PlayerWithFeetAt(0f), 0f, Enemy));
        }

        [Test]
        public void JumpingUpPastEnemy_IsDamage()
        {
            Assert.IsFalse(StompRule.IsStomp(PlayerWithFeetAt(0.9f), 6f, Enemy));
        }

        [Test]
        public void FallingButFeetBelowMiddle_IsDamage()
        {
            Assert.IsFalse(StompRule.IsStomp(PlayerWithFeetAt(0.3f), -8f, Enemy));
        }
    }
}
