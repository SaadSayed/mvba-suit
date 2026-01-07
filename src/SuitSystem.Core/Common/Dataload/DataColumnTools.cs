using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;

using CsvHelper;
using CsvHelper.Configuration;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
    public static class DataColumnTools
    {
        [Conditional("DEBUG")]
        public static void CheckForDuplicateKeys(IList<FileColumnDefinition> columnDefinitions)
        {
#if DEBUG
            var duplicateKeys = columnDefinitions.GroupBy(x => x.Key).Where(x => x.Count() > 1).ToList();
            if (duplicateKeys.Any())
            {
                throw new Exception(duplicateKeys.First().Key + " is a duplicate");
            }

            var duplicateIndexes = columnDefinitions.Where(x => x.ZeroBasedFieldNumber > 0).GroupBy(x => x.ZeroBasedFieldNumber).Where(x => x.Count() > 1).ToList();
            if (duplicateIndexes.Any())
            {
                throw new Exception(duplicateIndexes.SelectMany(x => x.ToList().Select(y=>y.Key)).ToArray().CombineAsEnglishSentence() + " have the same ZeroBasedFieldNumber.");
            }

            // check column offsets
            FileColumnDefinition prev = null;
            if (columnDefinitions[0].IsDelimitedField)
            {
                return; // not column based, nothing to check
            }
            foreach (var column in columnDefinitions)
            {
                if (!(prev is null))
                {
                    var expectedStart = prev.ZeroBasedStartingColumn + prev.Length;
                    if (expectedStart != column.ZeroBasedStartingColumn)
                    {
                        throw new Exception("key " + column.Key + " should start at " + (1 + expectedStart) + " but starts at " + (1 + column.ZeroBasedStartingColumn));
                    }
                }

                prev = column;
            }
#endif
        }

        private static readonly CsvConfiguration CsvConfiguration = new CsvConfiguration(CultureInfo.CurrentCulture)
        {
            HasHeaderRecord = false,
            InjectionOptions = InjectionOptions.None,
            LineBreakInQuotedFieldIsBadData = false
        };

        public static string[] GetCsvFieldValues(string line)
        {
            var excelFixRemoved = line.Replace(",=\"", ",\"").Replace("\r\n", " ");
            var stringReader = new StringReader(excelFixRemoved);
            var csv = new CsvReader(stringReader, CsvConfiguration);
            csv.Read();
            try
            {
                IDictionary<string, object> fieldValues = csv.GetRecord<dynamic>();
                return fieldValues.Values.Cast<string>().ToArray();
            }
            catch (CsvHelperException ex)
            {
                throw new Exception("CSV parsing error: " + ex.Message + " during csv import - failed to read line: " + line);
            }
        }

        public static void AddEndOfLine(IEnumerable<FileColumnDefinition> columnDefinitions, IDictionary<string, FileColumnDefinition> dict)
        {
            var length = columnDefinitions.Sum(x => x.Length);
            dict.Add(GdsDataColumn.FieldNames.EndOfLine, new FileColumnDefinition(GdsDataColumn.FieldNames.EndOfLine, "END-OF-LINE", 0, DataColumnContentType.String, length + 1, dict.Count));
        }
    }
}