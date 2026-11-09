using NUnit.Framework;
using TrueDevLife.Narrative;

namespace TrueDevLife.Tests
{
    public class TypewriterTests
    {
        [Test]
        public void Start_HidesAllCharacters()
        {
            var typewriter = new Typewriter();
            typewriter.Start(10);

            Assert.AreEqual(0, typewriter.VisibleCharacters);
            Assert.IsFalse(typewriter.IsComplete);
        }

        [Test]
        public void Tick_RevealsCharactersOverTime()
        {
            var typewriter = new Typewriter();
            typewriter.Start(100);

            Assert.AreEqual(4, typewriter.Tick(0.1f, 40f));
            Assert.AreEqual(4, typewriter.VisibleCharacters);
        }

        [Test]
        public void Tick_AccumulatesFractions()
        {
            var typewriter = new Typewriter();
            typewriter.Start(100);

            // 0.016 s a 40 letras/s = 0.64 letra por frame: a primeira letra só aparece no 2º frame.
            Assert.AreEqual(0, typewriter.Tick(0.016f, 40f));
            Assert.AreEqual(1, typewriter.Tick(0.016f, 40f));
        }

        [Test]
        public void Tick_StopsAtEndOfLine()
        {
            var typewriter = new Typewriter();
            typewriter.Start(5);

            Assert.AreEqual(5, typewriter.Tick(10f, 40f));
            Assert.IsTrue(typewriter.IsComplete);
            Assert.AreEqual(0, typewriter.Tick(1f, 40f));
        }

        [Test]
        public void Complete_ShowsWholeLine()
        {
            var typewriter = new Typewriter();
            typewriter.Start(50);
            typewriter.Tick(0.1f, 40f);

            typewriter.Complete();

            Assert.AreEqual(50, typewriter.VisibleCharacters);
            Assert.IsTrue(typewriter.IsComplete);
        }

        [Test]
        public void EmptyLine_IsCompleteFromStart()
        {
            var typewriter = new Typewriter();
            typewriter.Start(0);

            Assert.IsTrue(typewriter.IsComplete);
        }

        [Test]
        public void Start_ResetsPreviousLine()
        {
            var typewriter = new Typewriter();
            typewriter.Start(3);
            typewriter.Complete();

            typewriter.Start(8);

            Assert.AreEqual(0, typewriter.VisibleCharacters);
            Assert.AreEqual(8, typewriter.Length);
        }
    }
}
