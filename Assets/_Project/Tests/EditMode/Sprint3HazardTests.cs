using NUnit.Framework;
using TrueDevLife.Enemies;
using TrueDevLife.Hazards;
using UnityEngine;

namespace TrueDevLife.Tests
{
    public class LoopPathTests
    {
        const float Width = 6f;
        const float Height = 2f;

        [Test]
        public void StartsAtCenter()
        {
            Assert.That(LoopPath.Offset(0f, Width, Height).magnitude, Is.LessThan(1e-4f));
        }

        [Test]
        public void ClosesAfterOneLoop()
        {
            var start = LoopPath.Offset(0.1f, Width, Height);
            var afterLoop = LoopPath.Offset(1.1f, Width, Height);
            Assert.That((start - afterLoop).magnitude, Is.LessThan(1e-4f));
        }

        [Test]
        public void ReachesBothSidesAndStaysInsideBox()
        {
            float minX = float.MaxValue, maxX = float.MinValue, maxAbsY = 0f;
            for (int i = 0; i < 400; i++)
            {
                var p = LoopPath.Offset(i / 400f, Width, Height);
                minX = Mathf.Min(minX, p.x);
                maxX = Mathf.Max(maxX, p.x);
                maxAbsY = Mathf.Max(maxAbsY, Mathf.Abs(p.y));
            }

            Assert.That(maxX, Is.EqualTo(Width / 2f).Within(0.01f));
            Assert.That(minX, Is.EqualTo(-Width / 2f).Within(0.01f));
            Assert.That(maxAbsY, Is.LessThanOrEqualTo(Height / 2f + 1e-4f));
        }

        [Test]
        public void CrossesCenterTwicePerLoop()
        {
            // Formato de "∞": passa pelo centro na fase 0 e na fase 0,5.
            Assert.That(LoopPath.Offset(0.5f, Width, Height).magnitude, Is.LessThan(1e-4f));
        }
    }

    public class NullPointerRangeTests
    {
        [Test]
        public void PlayerClose_IsInRange()
        {
            Assert.IsTrue(NullPointer.IsPlayerInRange(Vector2.zero, new Vector2(-4f, 0.5f), 5f, 1.5f));
        }

        [Test]
        public void PlayerFarAway_IsOutOfRange()
        {
            Assert.IsFalse(NullPointer.IsPlayerInRange(Vector2.zero, new Vector2(6f, 0f), 5f, 1.5f));
        }

        [Test]
        public void PlayerOnPlatformAbove_IsOutOfRange()
        {
            Assert.IsFalse(NullPointer.IsPlayerInRange(Vector2.zero, new Vector2(1f, 3f), 5f, 1.5f));
        }
    }

    public class ElectricCycleTests
    {
        [Test]
        public void StartsLive()
        {
            Assert.IsTrue(ElectricCycle.IsLive(0f, 2f, 1.5f, 0f));
        }

        [Test]
        public void TurnsOffAfterLiveDuration()
        {
            Assert.IsFalse(ElectricCycle.IsLive(2.5f, 2f, 1.5f, 0f));
        }

        [Test]
        public void TurnsBackOnAfterFullPeriod()
        {
            Assert.IsTrue(ElectricCycle.IsLive(3.6f, 2f, 1.5f, 0f));
        }

        [Test]
        public void OffsetShiftsCycle()
        {
            Assert.IsFalse(ElectricCycle.IsLive(0f, 2f, 1.5f, 2.5f));
        }

        [Test]
        public void NoOffTime_IsAlwaysLive()
        {
            Assert.IsTrue(ElectricCycle.IsLive(123f, 2f, 0f, 0f));
        }
    }
}
