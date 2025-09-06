using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class LongestVowelSubsequenceAsJsonSolver
{
    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        if (words == null || words.Count == 0)
            return JsonSerializer.Serialize(Array.Empty<object>());

        bool IsVowel(char c)
        {
            char ch = char.ToLowerInvariant(c);
            return ch is 'a' or 'e' or 'i' or 'o' or 'u';
        }

        var payload = new List<object>(words.Count);

        foreach (var w in words)
        {
            if (string.IsNullOrEmpty(w))
            {
                payload.Add(new { word = w ?? "", sequence = "", length = 0 });
                continue;
            }

            int bestStart = -1, bestLen = 0;
            int curStart = -1, curLen = 0;

            for (int i = 0; i < w.Length; i++)
            {
                if (IsVowel(w[i]))
                {
                    if (curLen == 0) curStart = i;
                    curLen++;

                    if (curLen > bestLen)
                    {
                        bestLen = curLen;
                        bestStart = curStart;
                    }
                }
                else
                {
                    curLen = 0;
                    curStart = -1;
                }
            }

            string seq = (bestLen > 0 && bestStart >= 0) ? w.Substring(bestStart, bestLen) : "";
            payload.Add(new { word = w, sequence = seq, length = bestLen });
        }

        return JsonSerializer.Serialize(payload);
    }
}
