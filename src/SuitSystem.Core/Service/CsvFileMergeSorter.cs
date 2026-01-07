using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    public interface ICsvFileMergeSorter
    {
        [NotNull]
        string Sort([NotNull] string filepath, [NotNull] Func<Record, IComparable> getSortKey, bool hasHeaderRow, IDictionary<string, Func<string, object>> namedFieldConverters = null, IDictionary<int, Func<string, object>> indexedFieldConverters = null, int recordsPerFile = 100000);
    }

    /// <summary>
    ///     adapted from: http://www.splinter.com.au/sorting-enormous-files-using-a-c-external-mer/
    /// </summary>
    [UsedImplicitly]
    public class CsvFileMergeSorter : ICsvFileMergeSorter
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CsvFileMergeSorter(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        public string Sort(string filepath, Func<Record, IComparable> getSortKey, bool hasHeaderRow, IDictionary<string, Func<string, object>> namedFieldConverters = null, IDictionary<int, Func<string, object>> indexedFieldConverters = null, int recordsPerFile = 100000)
        {
            var csvReader = new CsvReader(new DelimitedDataReader(new StreamTokenizer()));
            var csvWriter = new CsvWriter();

            var chunkFileNamesInOrder = Split(filepath, recordsPerFile, csvReader, csvWriter, hasHeaderRow);
            if (chunkFileNamesInOrder.Count == 0)
            {
                // the file has no data
                var pathToReturn = _mediator.Send(new GetTempFileName.Request()).Result;
                _mediator.CopyFile(filepath, pathToReturn);
                return pathToReturn;
            }

            var totalBytes = chunkFileNamesInOrder.Sum(x => x.Item2);

            var sortedChunkFileNamesInOrder = SortTheChunks(chunkFileNamesInOrder.Select(x => x.Item1), ReadFrom, hasHeaderRow, csvWriter, getSortKey);
            if (sortedChunkFileNamesInOrder.Count == 1)
            {
                return sortedChunkFileNamesInOrder[0];
            }

            return MergeTheChunks(sortedChunkFileNamesInOrder, ReadFrom, hasHeaderRow, csvWriter, getSortKey, totalBytes, recordsPerFile);

            IEnumerable<Record> ReadFrom(Stream s) => csvReader.ReadFrom(s, hasHeaderRow:hasHeaderRow, namedFieldConverters:namedFieldConverters, indexedFieldConverters:indexedFieldConverters);
        }

        private IList<Tuple<string, int>> Split(string file, int maxRecordsPerChunkFile, ICsvReader csvReader, ICsvWriter csvWriter, bool hasHeaderRow)
        {
            var fileName = Path.GetFileName(file) ?? "x";
            var fileNamesAndSizes = new List<Tuple<string, int>>();
            long lineNumber = 0;
            var chunkNumber = 1;
            using (var sr = _fileSystemService.OpenRead(file))
            {
                var records = new List<Record>();
                foreach (var record in csvReader.ReadFrom(sr, hasHeaderRow:hasHeaderRow))
                {
                    lineNumber++;
                    records.Add(record);
                    if (lineNumber == maxRecordsPerChunkFile)
                    {
                        var totalChars = records.SelectMany(r => r.HeadingFieldNames.Select(x => r[x].Length)).Sum();
                        var (writer, splitFilePath) = _mediator.Send(new CreateFileInTempDir.Request(fileName + ".split." + chunkNumber)).Result;
                        fileNamesAndSizes.Add(new Tuple<string, int>(splitFilePath, totalChars));
                        using (writer)
                        {
                            csvWriter.WriteTo(writer, records, hasHeaderRow);
                        }

                        lineNumber = 0;
                        records.Clear();
                        chunkNumber++;
                    }
                }

                if (records.Count > 0)
                {
                    var totalChars = records.SelectMany(r => r.HeadingFieldNames.Select(x => r[x].Length)).Sum();
                    var (writer, splitFilePath) = _mediator.Send(new CreateFileInTempDir.Request(fileName + ".split." + chunkNumber)).Result;
                    fileNamesAndSizes.Add(new Tuple<string, int>(splitFilePath, totalChars));
                    using (writer)
                    {
                        csvWriter.WriteTo(writer, records, hasHeaderRow);
                    }

                    records.Clear();
                }
            }

            return fileNamesAndSizes;
        }

        private IList<string> SortTheChunks(IEnumerable<string> chunkFileNames, Func<Stream, IEnumerable<Record>> readFrom, bool hasHeaderRow, ICsvWriter csvWriter, Func<Record, IComparable> getSortKey)
        {
            var sortedFileNames = new List<string>();
            foreach (var path in chunkFileNames)
            {
                List<Record> sorted;
                using (var sr = _fileSystemService.OpenRead(path))
                {
                    sorted = readFrom(sr)
                        .OrderBy(getSortKey)
                        .ToList();
                }

                var outFile = path.Replace(".split.", ".sorted.");
                sortedFileNames.Add(outFile);
                using (var stream = _mediator.Send(new CreateFile.Request(outFile)).Result)
                {
                    csvWriter.WriteTo(stream, sorted, hasHeaderRow);
                }

                _mediator.DeleteFile(path);
            }

            return sortedFileNames;
        }

        private string MergeTheChunks(IList<string> paths, Func<Stream, IEnumerable<Record>> readFrom, bool hasHeaderRow, ICsvWriter csvWriter, Func<Record, IComparable> getSortKey, long fileSize, int recordsPerFile)
        {
            var numberOfOpenFiles = paths.Count;
            var estRecordSize = Math.Max(1000, fileSize / recordsPerFile);
            const int maxMemoryUsage = 50 * 1000 * 1000;
            var bytesInEachQueue = maxMemoryUsage / numberOfOpenFiles;
            const decimal emptyQueueMemorySize = 7.5m;
            // ReSharper disable once PossibleLossOfFraction
            var numberOfRecordsInEachQueue = Math.Max(1000, (int)(bytesInEachQueue / estRecordSize / emptyQueueMemorySize));

            var finalFilePath = paths[0].Replace(".sorted.1", ".sorted.csv");
            var sortedRecordStream = ReadRecords(paths, readFrom, getSortKey, numberOfOpenFiles, numberOfRecordsInEachQueue);
            using (var stream = _mediator.Send(new CreateFile.Request(finalFilePath)).Result)
            {
                csvWriter.WriteTo(stream, sortedRecordStream, hasHeaderRow);
            }

            return finalFilePath;
        }

        private IEnumerable<Record> ReadRecords(IList<string> paths, Func<Stream, IEnumerable<Record>> readFrom, Func<Record, IComparable> getSortKey, int numberOfOpenFiles, int numberOfRecordsInEachQueue)
        {
            var streams = new Stream[numberOfOpenFiles];
            for (var i = 0; i < numberOfOpenFiles; i++)
            {
                streams[i] = _fileSystemService.OpenRead(paths[i]);
            }

            var readers = new IEnumerator<Record>[numberOfOpenFiles];
            for (var i = 0; i < numberOfOpenFiles; i++)
            {
                readers[i] = readFrom(streams[i]).GetEnumerator();
            }

            // Make the queues
            var queues = new Queue<Record>[numberOfOpenFiles];
            for (var i = 0; i < numberOfOpenFiles; i++)
            {
                queues[i] = new Queue<Record>(numberOfRecordsInEachQueue);
            }

            // Load the queues
            for (var i = 0; i < numberOfOpenFiles; i++)
            {
                LoadQueue(queues[i], readers[i], numberOfRecordsInEachQueue);
            }

            while (queues.Any(x => !(x is null)))
            {
                var indexOfQueueWithNextValue = -1;
                IComparable nextCompareKey = null;

                for (var i = 0; i < numberOfOpenFiles; i++)
                {
                    if (queues[i] is null)
                    {
                        continue;
                    }

                    if (indexOfQueueWithNextValue < 0 ||
                        getSortKey(queues[i].Peek()).CompareTo(nextCompareKey) < 0)
                    {
                        indexOfQueueWithNextValue = i;
                        nextCompareKey = getSortKey(queues[i].Peek());
                    }
                }

                yield return queues[indexOfQueueWithNextValue].Dequeue();

                if (queues[indexOfQueueWithNextValue].Count == 0)
                {
                    LoadQueue(queues[indexOfQueueWithNextValue], readers[indexOfQueueWithNextValue], numberOfRecordsInEachQueue);

                    if (queues[indexOfQueueWithNextValue].Count == 0)
                    {
                        streams[indexOfQueueWithNextValue].Close();
                        streams[indexOfQueueWithNextValue] = null;
                        queues[indexOfQueueWithNextValue] = null;
                        readers[indexOfQueueWithNextValue] = null;
                        _mediator.DeleteFile(paths[indexOfQueueWithNextValue]);
                    }
                }
            }
        }

        private static void LoadQueue(Queue<Record> queue, IEnumerator<Record> recordSource, int records)
        {
            for (var i = 0; i < records; i++)
            {
                if (!recordSource.MoveNext())
                {
                    break;
                }

                queue.Enqueue(recordSource.Current);
            }
        }
    }
}