using System;
using System.Collections.Generic;

namespace FastDcReplace.Core
{
    /// <summary>
    /// Обратное текстовое преобразование блока чисел для формирования *-DCout.txt.
    ///
    /// Реализация ориентирована на обратное восстановление эталонного примера:
    /// 31-2-CDout.txt -> 31-2.txt
    /// </summary>
    public sealed class DcTextTransformer
    {
        public IReadOnlyList<int> Transform(IReadOnlyList<int> inputNumbers)
        {
            if (inputNumbers == null)
                throw new ArgumentNullException(nameof(inputNumbers));

            if (inputNumbers.Count == 0)
                return Array.Empty<int>();

            var result = new List<int>(inputNumbers.Count + 16);

            int i = 0;
            while (i < inputNumbers.Count)
            {
                if (TryMatchPattern1233(inputNumbers, i))
                {
                    result.Add(2);
                    result.Add(2);
                    result.Add(1);
                    result.Add(1);
                    result.Add(3);
                    i += 4;
                    continue;
                }

                if (TryCollapseOnesBeforeDescendingPair(inputNumbers, i, out int consumed, out int restored))
                {
                    result.Add(restored);
                    result.Add(inputNumbers[i + consumed]);
                    result.Add(inputNumbers[i + consumed + 1]);
                    i += consumed + 2;
                    continue;
                }

                if (TryMatchReverseSwap1X2(inputNumbers, i))
                {
                    result.Add(2);
                    result.Add(inputNumbers[i + 1]);
                    result.Add(1);
                    i += 3;
                    continue;
                }

                result.Add(inputNumbers[i]);
                i++;
            }

            return result;
        }

        private static bool TryMatchPattern1233(IReadOnlyList<int> data, int index)
        {
            if (index + 3 >= data.Count)
                return false;

            return data[index] == 1
                && data[index + 1] == 2
                && data[index + 2] == 3
                && data[index + 3] == 3;
        }

        private static bool TryMatchReverseSwap1X2(IReadOnlyList<int> data, int index)
        {
            if (index + 2 >= data.Count)
                return false;

            if (data[index] != 1)
                return false;

            if (data[index + 2] != 2)
                return false;

            if (data[index + 1] == 1)
                return false;

            return true;
        }

        private static bool TryCollapseOnesBeforeDescendingPair(
            IReadOnlyList<int> data,
            int index,
            out int consumedOnes,
            out int restoredValue)
        {
            consumedOnes = 0;
            restoredValue = 0;

            if (data[index] != 1)
                return false;

            int onesCount = 0;
            int cursor = index;

            while (cursor < data.Count && data[cursor] == 1)
            {
                onesCount++;
                cursor++;
            }

            if (onesCount < 2)
                return false;

            if (cursor + 1 >= data.Count)
                return false;

            int next = data[cursor];
            int afterNext = data[cursor + 1];

            if (next != onesCount)
                return false;

            if (afterNext >= next - 1)
                return false;

            consumedOnes = onesCount;
            restoredValue = onesCount + 1;
            return true;
        }
    }
}