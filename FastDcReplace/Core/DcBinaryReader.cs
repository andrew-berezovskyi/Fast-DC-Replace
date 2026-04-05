using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace FastDcReplace.Core
{
    public sealed class DcBinaryReader
    {
        public async IAsyncEnumerable<List<int>> ReadBlocksAsync(
            Stream stream,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            var bitReader = new BitReader(stream);

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                bool hasBlockCount = bitReader.TryReadBits(24, out int blockCount);
                if (!hasBlockCount)
                    yield break;

                if (blockCount < 1)
                    throw new InvalidDataException($"Некорректный размер блока в BIN-файле: {blockCount}.");

                var block = new List<int>(blockCount);

                for (int i = 0; i < blockCount; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    int value = bitReader.ReadUnaryPositiveInt();
                    block.Add(value);
                }

                yield return block;
                await Task.Yield();
            }
        }

        private sealed class BitReader
        {
            private readonly Stream _stream;
            private int _currentByte;
            private int _bitPosition;

            public BitReader(Stream stream)
            {
                _stream = stream ?? throw new ArgumentNullException(nameof(stream));
                _currentByte = -1;
                _bitPosition = 8;
            }

            public bool TryReadBits(int count, out int value)
            {
                value = 0;

                for (int i = 0; i < count; i++)
                {
                    if (!TryReadBit(out bool bit))
                    {
                        value = 0;
                        return false;
                    }

                    value = (value << 1) | (bit ? 1 : 0);
                }

                return true;
            }

            public int ReadUnaryPositiveInt()
            {
                int ones = 0;

                while (true)
                {
                    if (!TryReadBit(out bool bit))
                        throw new InvalidDataException("BIN-файл повреждён: не удалось завершить чтение унарного числа.");

                    if (!bit)
                        return ones + 1;

                    ones++;
                }
            }

            private bool TryReadBit(out bool bit)
            {
                bit = false;

                if (_bitPosition >= 8)
                {
                    _currentByte = _stream.ReadByte();
                    if (_currentByte < 0)
                        return false;

                    _bitPosition = 0;
                }

                bit = ((_currentByte >> (7 - _bitPosition)) & 1) != 0;
                _bitPosition++;
                return true;
            }
        }
    }
}