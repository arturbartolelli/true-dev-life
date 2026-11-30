using System.Collections.Generic;
using System.Text;

namespace TrueDevLife.UI
{
    /// <summary>
    /// Realce de sintaxe Python simples, em rich text do TextMeshPro, para o painel de código do HUD.
    /// Cobre só o que aparece nas fases: palavras-chave, funções embutidas, strings e números.
    /// </summary>
    public static class CodeHighlighter
    {
        public const string Keyword = "#C586C0";
        public const string Builtin = "#DCDCAA";
        public const string Constant = "#569CD6";
        public const string String = "#CE9178";
        public const string Number = "#B5CEA8";

        static readonly HashSet<string> Keywords = new()
        {
            "if", "elif", "else", "for", "in", "while", "def", "return", "and", "or", "not",
            "import", "from", "as", "break", "continue", "pass", "class", "is", "lambda"
        };
        static readonly HashSet<string> Builtins = new()
        {
            "print", "len", "range", "sorted", "sum", "min", "max", "str", "int", "float", "list", "dict", "input", "abs"
        };
        static readonly HashSet<string> Constants = new() { "True", "False", "None" };

        public static string Highlight(string line)
        {
            if (string.IsNullOrEmpty(line)) return line ?? "";
            var sb = new StringBuilder(line.Length * 3);
            int i = 0;
            while (i < line.Length)
            {
                char c = line[i];
                if (c == '"' || c == '\'')
                {
                    int end = line.IndexOf(c, i + 1);
                    end = end < 0 ? line.Length : end + 1;
                    Colored(sb, line.Substring(i, end - i), String);
                    i = end;
                }
                else if (char.IsDigit(c))
                {
                    int start = i;
                    while (i < line.Length && (char.IsDigit(line[i]) || line[i] == '.')) i++;
                    Colored(sb, line.Substring(start, i - start), Number);
                }
                else if (char.IsLetter(c) || c == '_')
                {
                    int start = i;
                    while (i < line.Length && (char.IsLetterOrDigit(line[i]) || line[i] == '_')) i++;
                    string word = line.Substring(start, i - start);
                    string color = Keywords.Contains(word) ? Keyword : Builtins.Contains(word) ? Builtin :
                        Constants.Contains(word) ? Constant : null;
                    if (color != null) Colored(sb, word, color); else Plain(sb, word);
                }
                else
                {
                    Plain(sb, c.ToString());
                    i++;
                }
            }
            return sb.ToString();
        }

        static void Colored(StringBuilder sb, string text, string color) =>
            sb.Append("<color=").Append(color).Append('>').Append(Escape(text)).Append("</color>");

        static void Plain(StringBuilder sb, string text) => sb.Append(Escape(text));

        /// <summary>Evita que "&lt;" do código seja lido como tag de rich text.</summary>
        public static string Escape(string text) => text.Replace("<", "<noparse><</noparse>");
    }
}
