using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class MaxIncreasingSubArrayAsJsonSolver
{
    // İstenen imza:
    // public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
    public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
    {
        if (numbers == null || numbers.Count == 0)
            return JsonSerializer.Serialize(Array.Empty<int>());

        int bestStart = 0, bestEnd = 0;           // [bestStart, bestEnd] dahil
        long bestSum = numbers[0];

        int curStart = 0;
        long curSum = numbers[0];

        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] > numbers[i - 1])      // artış devam ediyorsa alt diziye ekle
            {
                curSum += numbers[i];
            }
            else                                   // artış bozuldu, yeni alt dizi başlat
            {
                // mevcutu best ile kıyasla
                if (curSum > bestSum || (curSum == bestSum && (i - 1 - curStart) > (bestEnd - bestStart)))
                {
                    bestSum = curSum;
                    bestStart = curStart;
                    bestEnd = i - 1;
                }
                curStart = i;
                curSum = numbers[i];
            }
        }

        // son alt diziyi de kontrol et
        if (curSum > bestSum || (curSum == bestSum && (numbers.Count - 1 - curStart) > (bestEnd - bestStart)))
        {
            bestSum = curSum;
            bestStart = curStart;
            bestEnd = numbers.Count - 1;
        }

        // Eğer tek elemanlı ve hiç artış yoksa yine o tek eleman en iyi olarak kalır.
        var result = numbers.Skip(bestStart).Take(bestEnd - bestStart + 1).ToArray();
        return JsonSerializer.Serialize(result);
    }
}
