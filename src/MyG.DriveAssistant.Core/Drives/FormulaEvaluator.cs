using System.Globalization;

namespace MyG.DriveAssistant.Core.Drives;

/// <summary>Tariflerdeki küçük aritmetik: + - * / parantez, sayılar ve "motor.current" gibi değişkenler.</summary>
public static class FormulaEvaluator
{
    public static decimal Evaluate(string formula, Func<string, decimal?> variable)
    {
        ArgumentNullException.ThrowIfNull(formula);
        var p = new Parser(formula, variable);
        return p.Run();
    }

    private sealed class Parser(string s, Func<string, decimal?> variable)
    {
        private int _i;

        public decimal Run()
        {
            var v = Sum();
            return _i == s.Length ? v : throw Error("beklenmeyen karakter");
        }

        private decimal Sum()
        {
            var v = Product();
            while (true)
            {
                if (Take('+')) v += Product();
                else if (Take('-')) v -= Product();
                else return v;
            }
        }

        private decimal Product()
        {
            var v = Atom();
            while (true)
            {
                if (Take('*')) v *= Atom();
                else if (Take('/'))
                {
                    var d = Atom();
                    v = d == 0 ? throw Error("sıfıra bölme") : v / d;
                }
                else return v;
            }
        }

        private decimal Atom()
        {
            if (Take('-')) return -Atom();
            if (Take('('))
            {
                var v = Sum();
                return Take(')') ? v : throw Error("')' eksik");
            }
            var start = _i;
            while (_i < s.Length && (char.IsAsciiLetterOrDigit(s[_i]) || s[_i] == '.')) _i++;
            var token = s[start.._i];
            SkipSpaces();
            if (token.Length == 0) throw Error("değer bekleniyordu");
            if (char.IsAsciiDigit(token[0]))
            {
                return decimal.TryParse(token, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var n) ? n : throw Error($"'{token}' sayı değil");
            }
            return variable(token) ?? throw Error($"'{token}' tanımlı değil");
        }

        private bool Take(char c)
        {
            SkipSpaces();
            if (_i >= s.Length || s[_i] != c) return false;
            _i++;
            SkipSpaces();
            return true;
        }

        private void SkipSpaces()
        {
            while (_i < s.Length && s[_i] == ' ') _i++;
        }

        private FormatException Error(string message) => new($"Formül '{s}': {message}.");
    }
}
