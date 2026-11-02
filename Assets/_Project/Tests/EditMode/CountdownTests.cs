using NUnit.Framework;
using TrueDevLife.Core;

namespace TrueDevLife.Tests
{
    public class CountdownTests
    {
        [Test]
        public void Tick_DecreasesRemaining()
        {
            var countdown = new Countdown(60f);

            Assert.IsFalse(countdown.Tick(1.5f));

            Assert.AreEqual(58.5f, countdown.Remaining, 1e-4f);
            Assert.IsTrue(countdown.IsRunning);
        }

        [Test]
        public void ReachingZero_FinishesOnce()
        {
            var countdown = new Countdown(2f);

            Assert.IsFalse(countdown.Tick(1f));
            Assert.IsTrue(countdown.Tick(1.5f));
            Assert.IsFalse(countdown.Tick(1f));

            Assert.AreEqual(0f, countdown.Remaining);
            Assert.IsTrue(countdown.IsFinished);
        }

        [Test]
        public void ZeroDuration_FinishesOnFirstTick()
        {
            var countdown = new Countdown(0f);

            Assert.IsTrue(countdown.Tick(0.016f));
        }

        [Test]
        public void Add_ExtendsRemaining()
        {
            var countdown = new Countdown(5f);
            countdown.Tick(4f);

            Assert.IsTrue(countdown.Add(10f));

            Assert.AreEqual(11f, countdown.Remaining, 1e-4f);
        }

        [Test]
        public void Add_IgnoresNonPositiveSeconds()
        {
            var countdown = new Countdown(5f);

            Assert.IsFalse(countdown.Add(0f));
            Assert.IsFalse(countdown.Add(-3f));
            Assert.AreEqual(5f, countdown.Remaining);
        }

        [Test]
        public void Add_AfterFinished_IsIgnored()
        {
            var countdown = new Countdown(1f);
            countdown.Tick(1f);

            Assert.IsFalse(countdown.Add(10f));
            Assert.AreEqual(0f, countdown.Remaining);
        }

        [Test]
        public void Stop_FreezesTime()
        {
            var countdown = new Countdown(1f);
            countdown.Stop();

            Assert.IsFalse(countdown.Tick(5f));
            Assert.IsFalse(countdown.Add(10f));
            Assert.AreEqual(1f, countdown.Remaining);
            Assert.IsFalse(countdown.IsFinished);
        }
    }
}
