using NUnit.Framework;
using TrueDevLife.Code;

namespace TrueDevLife.Tests
{
    public class CodeSequenceTests
    {
        static readonly string[] Level1 = { "x = 5", "y = 10", "print(x + y)" };

        [Test]
        public void CorrectOrder_CompletesCode()
        {
            var seq = new CodeSequence(Level1);

            Assert.AreEqual(CollectResult.Correct, seq.Collect("x = 5"));
            Assert.AreEqual(CollectResult.Correct, seq.Collect("y = 10"));
            Assert.IsFalse(seq.IsComplete);
            Assert.AreEqual(CollectResult.Correct, seq.Collect("print(x + y)"));

            Assert.IsTrue(seq.IsComplete);
            Assert.IsFalse(seq.IsBroken);
        }

        [Test]
        public void OutOfOrder_BreaksCode_AndNeverCompletes()
        {
            var seq = new CodeSequence(Level1);

            Assert.AreEqual(CollectResult.Wrong, seq.Collect("y = 10"));
            Assert.IsTrue(seq.IsBroken);
            Assert.AreEqual(CollectResult.Wrong, seq.Collect("x = 5"));
            Assert.AreEqual(CollectResult.Correct, seq.Collect("print(x + y)"));

            Assert.IsTrue(seq.IsFull);
            Assert.IsFalse(seq.IsComplete);
        }

        [Test]
        public void DecoyBlock_BreaksCode()
        {
            var seq = new CodeSequence(Level1);

            seq.Collect("x = 5");
            Assert.AreEqual(CollectResult.Wrong, seq.Collect("y = 100"));
            Assert.IsTrue(seq.IsBroken);
        }

        [Test]
        public void BlocksAfterFull_AreIgnored()
        {
            var seq = new CodeSequence(Level1);
            foreach (var line in Level1) seq.Collect(line);

            Assert.AreEqual(CollectResult.Ignored, seq.Collect("x = 5"));
            Assert.AreEqual(3, seq.Collected.Count);
            Assert.IsTrue(seq.IsComplete);
        }

        [Test]
        public void SurroundingWhitespace_IsIgnored()
        {
            var seq = new CodeSequence(new[] { "x = 5" });

            Assert.AreEqual(CollectResult.Correct, seq.Collect("  x = 5 "));
        }

        [Test]
        public void RepeatedLines_AreInterchangeable()
        {
            var seq = new CodeSequence(new[] { "i += 1", "i += 1", "print(i)" });

            seq.Collect("i += 1");
            seq.Collect("i += 1");
            seq.Collect("print(i)");

            Assert.IsTrue(seq.IsComplete);
        }

        [Test]
        public void EmptyCode_IsCompleteFromStart()
        {
            Assert.IsTrue(new CodeSequence(new string[0]).IsComplete);
        }
    }
}
