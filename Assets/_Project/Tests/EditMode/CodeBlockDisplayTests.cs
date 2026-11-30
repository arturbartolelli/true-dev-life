using NUnit.Framework;
using TrueDevLife.Code;

namespace TrueDevLife.Tests
{
    public class CodeBlockDisplayTests
    {
        [Test]
        public void LineWithoutIndentIsShownAsIs() =>
            Assert.AreEqual("<noparse>x = 5</noparse>", CodeBlock.DisplayText("x = 5"));

        [Test]
        public void EachIndentLevelBecomesANarrowGap()
        {
            Assert.AreEqual("<space=0.8em><noparse>print(nota)</noparse>", CodeBlock.DisplayText("    print(nota)"));
            Assert.AreEqual("<space=1.6em><noparse>return a</noparse>", CodeBlock.DisplayText("        return a"));
        }

        [Test]
        public void PartialIndentStillCountsAsALevel() =>
            Assert.AreEqual("<space=0.8em><noparse>x</noparse>", CodeBlock.DisplayText("  x"));

        [Test]
        public void ComparisonSignsAreNotReadAsTags() =>
            StringAssert.Contains("<noparse>if a <b and c> d:</noparse>", CodeBlock.DisplayText("if a <b and c> d:"));

        [Test]
        public void EmptyLineStaysEmpty() => Assert.AreEqual("", CodeBlock.DisplayText(""));
    }
}
