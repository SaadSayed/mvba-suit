using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using EtlGate;

using MvbaCore;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
	public static class MappingFileTools
	{
		
#if DEBUG
		// ReSharper disable once UnusedMember.Local
		private static readonly HashSet<string> seenComment = new HashSet<string>();
#endif
		public static void Write(IList<MapoutFileRecord> records, string maxTaxYearWanted, Action<MapoutFileRecord> write, Notification notification, DataloadConversionStats dataloadFileReportInfo)
		{
			FixMultipleGeoNumbers(records, notification);
			var toWrite = new List<MapoutFileRecord>();
			foreach (var item in records.OrderBy(x => x.SubjurisdictionCode).ThenBy(x => x.TaxYear))
			{
				dataloadFileReportInfo.TotalRecordsWritten++;
				
				if (item.IsBpp)
				{
					dataloadFileReportInfo.TotalBppRead += item.BaseTax;
				}
				else
				{
					dataloadFileReportInfo.TotalTaxDueRead += item.BaseTax;
				}

				var doNotWrite = false;
                if (!(item.ReasonNotToWrite is null))
                {
                    dataloadFileReportInfo.TotalBaseTaxNotWritten += item.BaseTax;
                    dataloadFileReportInfo.TotalRecordsNotWritten++;
                    doNotWrite = true;
                    if (item.BaseTax > 0)
                    {
                        notification.Add(Notification.InfoFor("Not writing tax record for account " + item.AccountNumber+" "+item.ReasonNotToWrite));
                    }
                }

                if (item.SubjurisdictionCode.IsNullOrEmpty(true))
				{
					dataloadFileReportInfo.TotalBaseTaxNotWritten += item.BaseTax;
					dataloadFileReportInfo.TotalRecordsDroppedForUnmappedSubjurisdiction++;
					dataloadFileReportInfo.TotalTaxDroppedForUnmappedSubjurisdiction += item.BaseTax;
					dataloadFileReportInfo.TotalRecordsNotWritten++;
					doNotWrite = true;
					if (item.BaseTax > 0 && !item.TheirSubjurisdictionCodeIsMarkedIgnore)
					{
						var condition = " with subjurisdiction code " + item.TheirSubjurisdictionCode + " in " + item.TaxYear + " due to blank subjurisdiction.";
						if (!notification.Messages.Where(x => x.Severity == NotificationSeverity.Info).Any(x => x.Message.Contains(condition)))
						{
							notification.Add(Notification.InfoFor("Not writing tax record for account " + item.AccountNumber + condition));
						}
					}
				}

				if (item.BaseTax == 0)
				{
					if (!doNotWrite)
					{
						dataloadFileReportInfo.TotalRecordsNotWritten++;
						doNotWrite = true;
					}

					dataloadFileReportInfo.TotalRecordsWithZeroBaseTaxNotWritten++;
				}

				if (item.BaseTax < 0)
				{
					if (!doNotWrite)
					{
						dataloadFileReportInfo.TotalRecordsNotWritten++;
						doNotWrite = true;
					}

					dataloadFileReportInfo.TotalRecordsDroppedForCreditBalance++;
					dataloadFileReportInfo.TotalTaxDroppedForCreditBalance += item.BaseTax;
					// notification.Add(Notification.InfoFor("Not writing tax record for account " + item.AccountNumber + " in subjurisdiction " + item.SubjurisdictionCode + " in " + item.TaxYear + " due to negative base tax."));
				}

				if (string.CompareOrdinal(item.TaxYear, maxTaxYearWanted) > 0)
				{
					dataloadFileReportInfo.TotalTaxDroppedForTaxYearOutOfRange += item.BaseTax;
					dataloadFileReportInfo.TotalRecordsDroppedForYearOutOfRange++;
					if (!doNotWrite)
					{
						dataloadFileReportInfo.TotalBaseTaxNotWritten += item.BaseTax;
						dataloadFileReportInfo.TotalRecordsNotWritten++;
						doNotWrite = true;
					}
				}

				// uncomment to only write accounts with comment or name2
//#if DEBUG
//				if (string.IsNullOrEmpty(item.Comment) && string.IsNullOrEmpty(item.Name2) || !seenComment.Add(item.Comment+item.Name2))
//				{
//   				doNotWrite = true;
//					continue;
//				}
//#endif

				if (doNotWrite)
				{
					continue;
				}

				if (item.IsBpp)
				{
					dataloadFileReportInfo.TotalBppWritten += item.BaseTax;
				}

				dataloadFileReportInfo.TotalTaxWritten+=item.BaseTax;
				toWrite.Add(item);
			}

			var multipleForSameYearAndSubj = toWrite
				.GroupBy(x => new { x.AccountNumber, x.TaxYear, x.SubjurisdictionCode })
				.Where(x => x.Count() > 1)
				.ToList();

			var differentPaidIndicatorsForSameYearAndSubj = multipleForSameYearAndSubj
				.Where(x => x.Select(y => y.PaidIndicator).Distinct().Count() > 1)
				.ToList();

			foreach (var paidIndicatorProblem in differentPaidIndicatorsForSameYearAndSubj)
			{
				var paidIndicators = paidIndicatorProblem.Select(x => x.PaidIndicator).Distinct().ToList();
				var excludingEmpty = paidIndicators.Where(x => !x.IsNullOrEmpty(true)).ToList();
				var taxRecordKey = paidIndicatorProblem.Key.AccountNumber + " " + (paidIndicatorProblem.Key.SubjurisdictionCode??"") + " " +
				                   (paidIndicatorProblem.Key.TaxYear??"");
				if (excludingEmpty.Count == 1)
				{
					var paidIndicator = excludingEmpty.First();
					// up-convert them all to the one we have left, should be 'Q' or 'H'
					foreach (var taxRecord in paidIndicatorProblem.Where(x => x.PaidIndicator != paidIndicator))
					{
						taxRecord.PaidIndicator = paidIndicator;
						notification.Add(Notification.InfoFor("Changed paid indicator for "+taxRecordKey+" from (Blank) to "+paidIndicator+" to match another record for the same account+subjurisdiction+year combination."));
					}
				}
				else
				{
					notification.Add(Notification.ErrorFor("Tax record for "+taxRecordKey+" appears "+paidIndicatorProblem.Count()+" times in the file with different paid indicators: " + paidIndicators.Select(x=>x.EmptyToNull()??"(Blank)").ToArray().CombineAsEnglishSentence()));
				}
			}

			foreach (var item in toWrite)
			{
				write(item);
			}
		}

		public static void FixMultipleGeoNumbers(IList<MapoutFileRecord> records, Notification notification)
		{
			if (records.Count == 1)
			{
				return;
			}

            var groupedByAccountNumber = records.GroupBy(x => x.AccountNumber).ToList();
            // there can be multiple groups if a split file was used to change the account numbers
            foreach (var accountNumberGroup in groupedByAccountNumber)
            {
                FixMultipleGeoNumbersForAccountNumber(accountNumberGroup, notification);
            }
        }

        private static void FixMultipleGeoNumbersForAccountNumber(IGrouping<string, MapoutFileRecord> accountNumberGroup, Notification notification)
        {
            var accountNumber = accountNumberGroup.Key;
            var records = accountNumberGroup.ToList();

            var geoNumbers = records.OrderByDescending(x => x.TaxYear).Select(x => x.GeoNumber).Distinct().ToList();
            if (geoNumbers.Count == 1)
            {
                return;
            }

            var nonBlank = geoNumbers.Where(x => !x.IsNullOrEmpty(true)).ToList();
            if (nonBlank.Count == 0)
            {
                return; // all null or blank
            }

            var mostRecentNonBlank = nonBlank.First();
            foreach (var item in records.Where(x => x.GeoNumber != mostRecentNonBlank))
            {
                item.GeoNumber = mostRecentNonBlank;
            }

            var changedGeoNumbers = geoNumbers.Where(x => x != mostRecentNonBlank).ToList();
            foreach (var item in changedGeoNumbers)
            {
                notification.Add(Notification.InfoFor("Account " + accountNumber + " has multiple Geo numbers. Replaced " + (item.EmptyToNull() ?? "BLANK") + " with " + mostRecentNonBlank));
            }
        }

        public static void Write(IReadOnlyCollection<MapoutFileColumn> mapoutFileColumnsInOrder, TextWriter writer, MapoutFileRecord item)
		{
            writer.Write(GetQuotedCsvValue(mapoutFileColumnsInOrder.First().GetStringValue(item)));
			foreach (var column in mapoutFileColumnsInOrder.Skip(1))
			{
				writer.Write(',');
				var value = GetQuotedCsvValue(column.GetStringValue(item));
				writer.Write(value);
			}

			writer.WriteLine();
            return;

            string GetQuotedCsvValue(string value)
            {
                if (string.IsNullOrEmpty(value))
                {
                    return "\"\"";
                }
                value = Csv.Escape(value);
                var quoted = value[0] == '"';
                return !quoted ? $"\"{value}\"" : value;
            }
        }
	}
}