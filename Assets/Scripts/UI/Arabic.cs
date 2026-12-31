using System.Text;
using System.Text.RegularExpressions;

// Unity does not shape or reorder Arabic. Every Arabic string goes through Fix().
public static class Arabic
{
    static readonly int[] Start = new int[0x2A];
    static readonly int[] Count = new int[0x2A];

    static Arabic()
    {
        int cp = 0xFE80;
        Add(0x621, "12222424244444222244444444", ref cp);
        Add(0x641, "4444444224", ref cp);
    }

    static void Add(int first, string counts, ref int cp)
    {
        for (int i = 0; i < counts.Length; i++)
        {
            int k = first - 0x621 + i;
            Start[k] = cp; Count[k] = counts[i] - '0'; cp += Count[k];
        }
    }

    static int Forms(char c) => c >= 0x621 && c <= 0x64A ? Count[c - 0x621] : 0;

    public static string Fix(string s)
    {
        var o = new StringBuilder();
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            int n = Forms(c);
            if (n == 0) { o.Append(c); continue; }
            bool prev = n > 1 && i > 0 && Forms(s[i - 1]) == 4;
            if (c == 'ل' && i + 1 < s.Length)
            {
                int lig = s[i + 1] == 'آ' ? 0xFEF5 : s[i + 1] == 'أ' ? 0xFEF7 :
                          s[i + 1] == 'إ' ? 0xFEF9 : s[i + 1] == 'ا' ? 0xFEFB : 0;
                if (lig != 0) { o.Append((char)(lig + (prev ? 1 : 0))); i++; continue; }
            }
            bool next = n == 4 && i + 1 < s.Length && Forms(s[i + 1]) > 1;
            o.Append((char)(Start[c - 0x621] + (prev && next ? 3 : prev ? 1 : next ? 2 : 0)));
        }
        var a = o.ToString().ToCharArray();
        System.Array.Reverse(a);
        // digits and latin runs stay left-to-right
        return Regex.Replace(new string(a), @"[A-Za-z0-9]+([:./ ][A-Za-z0-9]+)*", m =>
        {
            var r = m.Value.ToCharArray(); System.Array.Reverse(r); return new string(r);
        });
    }
}
