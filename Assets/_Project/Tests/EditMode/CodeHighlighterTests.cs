using NUnit.Framework;
using TrueDevLife.UI;

namespace TrueDevLife.Tests
{
    public class CodeHighlighterTests
    {
        static string C(string color, string text) => $"<color={color}>{text}</color>";

        [Test]
        public void KeywordsBuiltinsNumbersAndStringsGetColors()
        {
            Assert.AreEqual(C(CodeHighlighter.Keyword, "if") + " nota >= " + C(CodeHighlighter.Number, "7") + ":",
                CodeHighlighter.Highlight("if nota >= 7:"));
            Assert.AreEqual("    " + C(CodeHighlighter.Builtin, "print") + "(nota)",
                CodeHighlighter.Highlight("    print(nota)"));
            Assert.AreEqual("notas[" + C(CodeHighlighter.String, "\"Caio\"") + "] = " + C(CodeHighlighter.Number, "8"),
                CodeHighlighter.Highlight("notas[\"Caio\"] = 8"));
        }

        [Test]
        public void IdentifiersContainingKeywordsAreNotHighlighted() =>
            Assert.AreEqual("nota_final = info", CodeHighlighter.Highlight("nota_final = info"));

        [Test]
        public void LessThanIsEscaped() =>
            StringAssert.Contains("<noparse><</noparse>", CodeHighlighter.Highlight("if a < b:"));

        [Test]
        public void UnterminatedStringRunsToEndOfLine() =>
            Assert.AreEqual("x = " + C(CodeHighlighter.String, "\"abc"), CodeHighlighter.Highlight("x = \"abc"));

        [Test]
        public void EmptyLineStaysEmpty() => Assert.AreEqual("", CodeHighlighter.Highlight(""));
    }
}
