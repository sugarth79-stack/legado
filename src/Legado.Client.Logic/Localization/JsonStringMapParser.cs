using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Legado.Client.Logic.Localization
{
    /// <summary>
    /// Lector mínimo de un objeto JSON plano de cadena a cadena. Admite los escapes
    /// \" \\ \/ \b \f \n \r \t \uXXXX. Cualquier otra cosa lanza FormatException.
    /// </summary>
    public static class JsonStringMapParser
    {
        public static Dictionary<string, string> Parse(string json)
        {
            if (json == null) throw new ArgumentNullException(nameof(json));
            var result = new Dictionary<string, string>();
            int i = 0;
            SkipWhitespace(json, ref i);
            Expect(json, ref i, '{');
            SkipWhitespace(json, ref i);
            if (Peek(json, i) == '}')
            {
                i++;
            }
            else
            {
                while (true)
                {
                    SkipWhitespace(json, ref i);
                    var key = ReadString(json, ref i);
                    SkipWhitespace(json, ref i);
                    Expect(json, ref i, ':');
                    SkipWhitespace(json, ref i);
                    var value = ReadString(json, ref i);
                    if (result.ContainsKey(key)) throw new FormatException("Clave duplicada: " + key);
                    result[key] = value;
                    SkipWhitespace(json, ref i);
                    var c = Peek(json, i);
                    i++;
                    if (c == ',') continue;
                    if (c == '}') break;
                    throw new FormatException("Se esperaba ',' o '}' en la posición " + (i - 1));
                }
            }
            SkipWhitespace(json, ref i);
            if (i != json.Length) throw new FormatException("Contenido inesperado tras el objeto");
            return result;
        }

        private static char Peek(string s, int i) => i < s.Length ? s[i] : '\0';

        private static void SkipWhitespace(string s, ref int i)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
        }

        private static void Expect(string s, ref int i, char c)
        {
            if (i >= s.Length || s[i] != c) throw new FormatException("Se esperaba '" + c + "' en la posición " + i);
            i++;
        }

        private static string ReadString(string s, ref int i)
        {
            Expect(s, ref i, '"');
            var sb = new StringBuilder();
            while (true)
            {
                if (i >= s.Length) throw new FormatException("Cadena sin cerrar");
                char c = s[i++];
                if (c == '"') return sb.ToString();
                if (c < ' ') throw new FormatException("Carácter de control sin escapar");
                if (c != '\\') { sb.Append(c); continue; }
                if (i >= s.Length) throw new FormatException("Escape incompleto");
                char e = s[i++];
                switch (e)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (i + 4 > s.Length ||
                            !int.TryParse(s.Substring(i, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int code))
                            throw new FormatException("Escape \\u inválido");
                        sb.Append((char)code);
                        i += 4;
                        break;
                    default: throw new FormatException("Escape no soportado: \\" + e);
                }
            }
        }
    }
}
