using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using EtlGate;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.DataLoad
{
	[UsedImplicitly]
	public class OrderedRecordReconcilerTests
	{
		private static readonly IFileSystemService FileSystemService = new FileSystemService();

		[TestFixture]
		[Explicit]
		public class When_asked_to_compare_two_dataload_files : IntegrationTestBase
		{
			private CsvReader _newCsvReader;
			private CsvReader _oldCsvReader;

			[Test][Retry(2)]
			public void Given_two_identical_average_files__should_return_no_records()
			{
				const string oldAverageFileName = "./Core/TestData/DataLoad/l246_l246002b_20120209_dl12986.csv";
				const string newAverageFileName = "./Core/TestData/DataLoad/l246_l246002b_20120209_dl12986_2.csv";
				using (var oldStream = FileSystemService.OpenRead(oldAverageFileName))
				using (var newStream = FileSystemService.OpenRead(newAverageFileName))
				{
					var oldRows = _oldCsvReader.ReadFrom(oldStream, FileType.EnterpriseDataloadCsvLineEnding+"\r\n", true);
					var newRows = _newCsvReader.ReadFrom(newStream, FileType.EnterpriseDataloadCsvLineEnding+"\r\n", true);

					var result = CompareResults(oldRows, newRows);
					result.Count().ShouldBeEqualTo(0);
				}
			}

			private static IEnumerable<ReconciliationResult<Record>> CompareResults(IEnumerable<Record> oldRows, IEnumerable<Record> newRows)
			{
				var dataLoadRecordComparer = new RecordKeyComparer(new StringFieldComparer("ACCOUNT_NUMBER"), new StringFieldComparer("TAX_YEAR"), new StringFieldComparer("SUBJURISDICTION_CODE"), new DateFieldComparer("DELINQUENCY_DATE"));

				var result = OrderedRecordReconciler.Reconcile(oldRows, newRows, new RecordReconciler(), dataLoadRecordComparer);
				return result;
			}


			[Test][Retry(2)]
			public void Given_two_identical_small_files__should_return_no_records()
			{
				const string oldSmallFileName = "./Core/TestData/DataLoad/l043c3_l043c32a_20120105_dl12948.csv";
				const string newSmallFileName = "./Core/TestData/DataLoad/l043c3_l043c32a_20120105_dl12948_2.csv";
				using (var oldStream = FileSystemService.OpenRead(oldSmallFileName))
				using (var newStream = FileSystemService.OpenRead(newSmallFileName))
				{
					var oldRows = _oldCsvReader.ReadFrom(oldStream, FileType.EnterpriseDataloadCsvLineEnding+"\r\n", true);
					var newRows = _newCsvReader.ReadFrom(newStream, FileType.EnterpriseDataloadCsvLineEnding+"\r\n", true);

					var result = CompareResults(oldRows, newRows);
					result.Count().ShouldBeEqualTo(0);
				}
			}

			[Test][Retry(2)]
			public void Given_a_file__should_have_all_fields_without_embedded_newlines()
			{
				const string fileName = "./Core/TestData/DataLoad/l107_l107003b_20130207_dl13712.csv";
				using (var oldStream = FileSystemService.OpenRead(fileName))
				{
					var rows = _oldCsvReader.ReadFrom(oldStream, FileType.EnterpriseDataloadCsvLineEnding+"\r\n", true);
					foreach (var record in rows)
					{
						for (var i = 0; i < record.FieldCount - 1; i++)
						{
							var fieldValue = record.GetField(i);
							fieldValue.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
							fieldValue.Contains("\r\n").ShouldBeFalse();
							fieldValue.Contains("\r").ShouldBeFalse();
							fieldValue.Contains("\n").ShouldBeFalse();
						}						
					}
				}

			}

			protected override void Before_Each_Test()
			{
                Debug.Assert(Container != null, nameof(Container) + " != null");
                _oldCsvReader = Container.GetInstance<CsvReader>();
				_newCsvReader = Container.GetInstance<CsvReader>();
			}
		}
	}
}