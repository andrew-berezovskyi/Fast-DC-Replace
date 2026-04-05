using FastCdReplace.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FastDcReplace.Core
{
    public sealed class DcAlgorithmProcessor
    {
        private readonly DcTextTransformer _textTransformer;
        private readonly DcBinaryReader _binaryReader;

        public DcAlgorithmProcessor()
        {
            _textTransformer = new DcTextTransformer();
            _binaryReader = new DcBinaryReader();
        }

        public async Task<FileProcessResult> ProcessFileAsync(
            string inputFilePath,
            string? outputFolderPath,
            bool createOutputFiles,
            Encoding encoding,
            IProgress<FileProgressInfo>? progress,
            long totalBytesAllFiles,
            Func<long>? getProcessedBytesAllFiles,
            Action<long>? addProcessedBytesAllFiles,
            CancellationToken cancellationToken)
        {
            string extension = Path.GetExtension(inputFilePath).ToLowerInvariant();

            return extension switch
            {
                ".txt" => await ProcessTextFileAsync(
                    inputFilePath,
                    outputFolderPath,
                    createOutputFiles,
                    encoding,
                    progress,
                    totalBytesAllFiles,
                    getProcessedBytesAllFiles,
                    addProcessedBytesAllFiles,
                    cancellationToken),

                ".bin" => await ProcessBinaryFileAsync(
                    inputFilePath,
                    outputFolderPath,
                    createOutputFiles,
                    encoding,
                    progress,
                    totalBytesAllFiles,
                    getProcessedBytesAllFiles,
                    addProcessedBytesAllFiles,
                    cancellationToken),

                _ => throw new InvalidDataException($"Неподдерживаемый тип файла: {Path.GetFileName(inputFilePath)}")
            };
        }

        private async Task<FileProcessResult> ProcessTextFileAsync(
            string inputFilePath,
            string? outputFolderPath,
            bool createOutputFiles,
            Encoding encoding,
            IProgress<FileProgressInfo>? progress,
            long totalBytesAllFiles,
            Func<long>? getProcessedBytesAllFiles,
            Action<long>? addProcessedBytesAllFiles,
            CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();

            var inputFileInfo = new FileInfo(inputFilePath);
            long inputFileSizeBytes = inputFileInfo.Length;

            string inputFileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputFilePath);
            string baseName = inputFileNameWithoutExtension.EndsWith("-CDout", StringComparison.OrdinalIgnoreCase)
                ? inputFileNameWithoutExtension[..^6]
                : inputFileNameWithoutExtension;

            string outputTextFilePath = string.Empty;

            if (createOutputFiles)
            {
                if (string.IsNullOrWhiteSpace(outputFolderPath))
                    throw new ArgumentException("Путь к выходной папке не задан.", nameof(outputFolderPath));

                Directory.CreateDirectory(outputFolderPath);
                outputTextFilePath = Path.Combine(outputFolderPath, $"{baseName}-DCout.txt");
            }

            int blocksCount = 0;
            int inputNumbersCount = 0;
            int outputNumbersCount = 0;
            long inputNumbersSum = 0;
            long outputNumbersSum = 0;

            var inputValueTotals = new Dictionary<int, long>();
            var outputValueTotals = new Dictionary<int, long>();

            using var inputFs = new FileStream(
                inputFilePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 1024 * 1024,
                options: FileOptions.SequentialScan);

            using var reader = new StreamReader(
                inputFs,
                encoding,
                detectEncodingFromByteOrderMarks: true,
                bufferSize: 1024 * 1024);

            using StreamWriter? outputTextWriter = createOutputFiles
                ? new StreamWriter(
                    new FileStream(
                        outputTextFilePath,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None,
                        bufferSize: 1024 * 1024,
                        options: FileOptions.SequentialScan),
                    encoding,
                    bufferSize: 1024 * 1024)
                : null;

            using var tokenReader = new NumberTokenReader(
                reader,
                Path.GetFileName(inputFilePath),
                inputFileSizeBytes,
                totalBytesAllFiles,
                getProcessedBytesAllFiles,
                addProcessedBytesAllFiles,
                progress,
                cancellationToken);

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int? blockCountValue = await tokenReader.ReadNextIntAsync();
                if (blockCountValue == null)
                    break;

                int declaredCount = blockCountValue.Value;
                if (declaredCount < 1)
                    throw new InvalidDataException($"Некорректный размер блока: {declaredCount}. Ожидается число >= 1.");

                var sourceBlock = new List<int>(declaredCount);

                for (int i = 0; i < declaredCount; i++)
                {
                    int? number = await tokenReader.ReadNextIntAsync();
                    if (number == null)
                    {
                        throw new InvalidDataException(
                            $"Файл повреждён: для блока заявлено {declaredCount} чисел, но файл закончился раньше.");
                    }

                    sourceBlock.Add(number.Value);
                }

                IReadOnlyList<int> transformedBlock = _textTransformer.Transform(sourceBlock);

                blocksCount++;
                inputNumbersCount += sourceBlock.Count;
                outputNumbersCount += transformedBlock.Count;

                for (int i = 0; i < sourceBlock.Count; i++)
                {
                    int value = sourceBlock[i];
                    inputNumbersSum += value;
                    AddValueContribution(inputValueTotals, value);
                }

                for (int i = 0; i < transformedBlock.Count; i++)
                {
                    int value = transformedBlock[i];
                    outputNumbersSum += value;
                    AddValueContribution(outputValueTotals, value);
                }

                if (createOutputFiles && outputTextWriter != null)
                {
                    await outputTextWriter.WriteLineAsync(transformedBlock.Count.ToString());

                    for (int i = 0; i < transformedBlock.Count; i++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        await outputTextWriter.WriteLineAsync(transformedBlock[i].ToString());
                    }
                }
            }

            if (blocksCount == 0)
                throw new InvalidDataException("Входной файл пуст или не содержит ни одного корректного блока.");

            if (createOutputFiles && outputTextWriter != null)
                await outputTextWriter.FlushAsync();

            progress?.Report(new FileProgressInfo
            {
                FileName = Path.GetFileName(inputFilePath),
                BytesProcessed = inputFileSizeBytes,
                TotalBytes = inputFileSizeBytes,
                TotalProcessedBytesAllFiles = getProcessedBytesAllFiles?.Invoke() ?? inputFileSizeBytes,
                TotalBytesAllFiles = totalBytesAllFiles
            });

            stopwatch.Stop();

            long outputTextSizeBytes = 0;
            if (createOutputFiles)
                outputTextSizeBytes = new FileInfo(outputTextFilePath).Length;

            return new FileProcessResult
            {
                InputFilePath = inputFilePath,
                OutputTextFilePath = outputTextFilePath,
                OutputBinFilePath = string.Empty,
                InputFileSizeBytes = inputFileSizeBytes,
                OutputTextFileSizeBytes = outputTextSizeBytes,
                OutputBinFileSizeBytes = 0,
                InputNumbersCount = inputNumbersCount,
                OutputNumbersCount = outputNumbersCount,
                BlocksCount = blocksCount,
                InputNumbersSum = inputNumbersSum,
                OutputNumbersSum = outputNumbersSum,
                NumberStatistics = BuildNumberStatistics(inputValueTotals, outputValueTotals),
                Elapsed = stopwatch.Elapsed
            };
        }

        private async Task<FileProcessResult> ProcessBinaryFileAsync(
            string inputFilePath,
            string? outputFolderPath,
            bool createOutputFiles,
            Encoding encoding,
            IProgress<FileProgressInfo>? progress,
            long totalBytesAllFiles,
            Func<long>? getProcessedBytesAllFiles,
            Action<long>? addProcessedBytesAllFiles,
            CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();

            var inputFileInfo = new FileInfo(inputFilePath);
            long inputFileSizeBytes = inputFileInfo.Length;

            string inputFileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputFilePath);
            string baseName = inputFileNameWithoutExtension.EndsWith("-CDout", StringComparison.OrdinalIgnoreCase)
                ? inputFileNameWithoutExtension[..^6]
                : inputFileNameWithoutExtension;

            string outputTextFilePath = string.Empty;

            if (createOutputFiles)
            {
                if (string.IsNullOrWhiteSpace(outputFolderPath))
                    throw new ArgumentException("Путь к выходной папке не задан.", nameof(outputFolderPath));

                Directory.CreateDirectory(outputFolderPath);
                outputTextFilePath = Path.Combine(outputFolderPath, $"{baseName}-DCout-bin.txt");
            }

            int blocksCount = 0;
            int inputNumbersCount = 0;
            int outputNumbersCount = 0;
            long inputNumbersSum = 0;
            long outputNumbersSum = 0;

            var inputValueTotals = new Dictionary<int, long>();
            var outputValueTotals = new Dictionary<int, long>();

            using var inputFs = new FileStream(
                inputFilePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 1024 * 1024,
                options: FileOptions.SequentialScan);

            using StreamWriter? outputTextWriter = createOutputFiles
                ? new StreamWriter(
                    new FileStream(
                        outputTextFilePath,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None,
                        bufferSize: 1024 * 1024,
                        options: FileOptions.SequentialScan),
                    encoding,
                    bufferSize: 1024 * 1024)
                : null;

            long lastReportedPosition = 0;

            await foreach (List<int> sourceBlock in _binaryReader.ReadBlocksAsync(inputFs, cancellationToken))
            {
                cancellationToken.ThrowIfCancellationRequested();

                IReadOnlyList<int> transformedBlock = _textTransformer.Transform(sourceBlock);

                blocksCount++;
                inputNumbersCount += sourceBlock.Count;
                outputNumbersCount += transformedBlock.Count;

                for (int i = 0; i < sourceBlock.Count; i++)
                {
                    int value = sourceBlock[i];
                    inputNumbersSum += value;
                    AddValueContribution(inputValueTotals, value);
                }

                for (int i = 0; i < transformedBlock.Count; i++)
                {
                    int value = transformedBlock[i];
                    outputNumbersSum += value;
                    AddValueContribution(outputValueTotals, value);
                }

                if (createOutputFiles && outputTextWriter != null)
                {
                    await outputTextWriter.WriteLineAsync(transformedBlock.Count.ToString());

                    for (int i = 0; i < transformedBlock.Count; i++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        await outputTextWriter.WriteLineAsync(transformedBlock[i].ToString());
                    }
                }

                long currentPosition = inputFs.Position;
                long delta = currentPosition - lastReportedPosition;
                if (delta < 0)
                    delta = 0;

                lastReportedPosition = currentPosition;

                if (delta > 0)
                    addProcessedBytesAllFiles?.Invoke(delta);

                progress?.Report(new FileProgressInfo
                {
                    FileName = Path.GetFileName(inputFilePath),
                    BytesProcessed = currentPosition,
                    TotalBytes = inputFileSizeBytes,
                    TotalProcessedBytesAllFiles = getProcessedBytesAllFiles?.Invoke() ?? currentPosition,
                    TotalBytesAllFiles = totalBytesAllFiles
                });

                await Task.Yield();
            }

            if (lastReportedPosition < inputFileSizeBytes)
            {
                long tail = inputFileSizeBytes - lastReportedPosition;
                addProcessedBytesAllFiles?.Invoke(tail);
            }

            if (blocksCount == 0)
                throw new InvalidDataException("Входной BIN-файл пуст или не содержит ни одного корректного блока.");

            if (createOutputFiles && outputTextWriter != null)
                await outputTextWriter.FlushAsync();

            progress?.Report(new FileProgressInfo
            {
                FileName = Path.GetFileName(inputFilePath),
                BytesProcessed = inputFileSizeBytes,
                TotalBytes = inputFileSizeBytes,
                TotalProcessedBytesAllFiles = getProcessedBytesAllFiles?.Invoke() ?? inputFileSizeBytes,
                TotalBytesAllFiles = totalBytesAllFiles
            });

            stopwatch.Stop();

            long outputTextSizeBytes = 0;
            if (createOutputFiles)
                outputTextSizeBytes = new FileInfo(outputTextFilePath).Length;

            return new FileProcessResult
            {
                InputFilePath = inputFilePath,
                OutputTextFilePath = outputTextFilePath,
                OutputBinFilePath = string.Empty,
                InputFileSizeBytes = inputFileSizeBytes,
                OutputTextFileSizeBytes = outputTextSizeBytes,
                OutputBinFileSizeBytes = 0,
                InputNumbersCount = inputNumbersCount,
                OutputNumbersCount = outputNumbersCount,
                BlocksCount = blocksCount,
                InputNumbersSum = inputNumbersSum,
                OutputNumbersSum = outputNumbersSum,
                NumberStatistics = BuildNumberStatistics(inputValueTotals, outputValueTotals),
                Elapsed = stopwatch.Elapsed
            };
        }

        private static void AddValueContribution(Dictionary<int, long> totals, int value)
        {
            if (totals.TryGetValue(value, out long current))
                totals[value] = current + value;
            else
                totals[value] = value;
        }

        private static List<FileProcessResult.NumberStatisticRow> BuildNumberStatistics(
            Dictionary<int, long> inputTotals,
            Dictionary<int, long> outputTotals)
        {
            var allNumbers = new SortedSet<int>();

            foreach (int value in inputTotals.Keys)
                allNumbers.Add(value);

            foreach (int value in outputTotals.Keys)
                allNumbers.Add(value);

            var rows = new List<FileProcessResult.NumberStatisticRow>();

            foreach (int number in allNumbers)
            {
                inputTotals.TryGetValue(number, out long inputValue);
                outputTotals.TryGetValue(number, out long outputValue);

                rows.Add(new FileProcessResult.NumberStatisticRow
                {
                    Number = number,
                    InputValue = inputValue,
                    OutputValue = outputValue
                });
            }

            rows.Sort((a, b) => b.Number.CompareTo(a.Number));
            return rows;
        }

        private sealed class NumberTokenReader : IDisposable
        {
            private readonly StreamReader _reader;
            private readonly string _fileName;
            private readonly long _currentFileTotalBytes;
            private readonly long _totalBytesAllFiles;
            private readonly Func<long>? _getProcessedBytesAllFiles;
            private readonly Action<long>? _addProcessedBytesAllFiles;
            private readonly IProgress<FileProgressInfo>? _progress;
            private readonly CancellationToken _cancellationToken;

            private readonly char[] _buffer;
            private readonly StringBuilder _tokenBuilder;

            private int _bufferLength;
            private int _bufferIndex;
            private long _lastReportedPosition;
            private bool _endOfStream;

            public NumberTokenReader(
                StreamReader reader,
                string fileName,
                long currentFileTotalBytes,
                long totalBytesAllFiles,
                Func<long>? getProcessedBytesAllFiles,
                Action<long>? addProcessedBytesAllFiles,
                IProgress<FileProgressInfo>? progress,
                CancellationToken cancellationToken)
            {
                _reader = reader ?? throw new ArgumentNullException(nameof(reader));
                _fileName = fileName;
                _currentFileTotalBytes = currentFileTotalBytes;
                _totalBytesAllFiles = totalBytesAllFiles;
                _getProcessedBytesAllFiles = getProcessedBytesAllFiles;
                _addProcessedBytesAllFiles = addProcessedBytesAllFiles;
                _progress = progress;
                _cancellationToken = cancellationToken;

                _buffer = new char[8192];
                _tokenBuilder = new StringBuilder(32);
            }

            public async Task<int?> ReadNextIntAsync()
            {
                while (true)
                {
                    _cancellationToken.ThrowIfCancellationRequested();

                    if (_bufferIndex >= _bufferLength)
                    {
                        if (_endOfStream)
                        {
                            if (_tokenBuilder.Length == 0)
                                return null;

                            int valueAtEnd = ParsePositiveInt(_tokenBuilder.ToString());
                            _tokenBuilder.Clear();
                            return valueAtEnd;
                        }

                        _bufferLength = await _reader.ReadAsync(_buffer.AsMemory(0, _buffer.Length), _cancellationToken);
                        _bufferIndex = 0;

                        if (_bufferLength == 0)
                        {
                            _endOfStream = true;
                            continue;
                        }

                        long currentPosition = _reader.BaseStream.Position;
                        long delta = currentPosition - _lastReportedPosition;
                        if (delta < 0)
                            delta = 0;

                        _lastReportedPosition = currentPosition;

                        if (delta > 0)
                            _addProcessedBytesAllFiles?.Invoke(delta);

                        _progress?.Report(new FileProgressInfo
                        {
                            FileName = _fileName,
                            BytesProcessed = currentPosition,
                            TotalBytes = _currentFileTotalBytes,
                            TotalProcessedBytesAllFiles = _getProcessedBytesAllFiles?.Invoke() ?? currentPosition,
                            TotalBytesAllFiles = _totalBytesAllFiles
                        });
                    }

                    while (_bufferIndex < _bufferLength)
                    {
                        char c = _buffer[_bufferIndex++];

                        if (char.IsWhiteSpace(c))
                        {
                            if (_tokenBuilder.Length > 0)
                            {
                                int value = ParsePositiveInt(_tokenBuilder.ToString());
                                _tokenBuilder.Clear();
                                return value;
                            }
                        }
                        else
                        {
                            _tokenBuilder.Append(c);
                        }
                    }
                }
            }

            public void Dispose()
            {
            }

            private static int ParsePositiveInt(string token)
            {
                if (!int.TryParse(token, out int value))
                    throw new InvalidDataException($"Некорректное число во входном файле: '{token}'.");

                if (value < 1)
                    throw new InvalidDataException($"Некорректное число во входном файле: '{token}'. Ожидается целое число >= 1.");

                return value;
            }
        }
    }
}