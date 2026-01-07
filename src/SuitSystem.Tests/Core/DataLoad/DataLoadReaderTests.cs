using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.DataLoad;
using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.DataLoad
{
	[UsedImplicitly]
	public class DataLoadReaderTests
	{
		private static readonly IFileSystemService FileSystemService = new FileSystemService();

        [TestFixture]
        [Explicit]
        public class When_asked_to_read_from_a_file : IntegrationTestBase
		{
			private ReadDataloadCsvFile _reader;

			[Test][Retry(2)]
			public void Given_a_small_file__should_return_correct_number_of_records_processed_and_no_errors()
			{
				const string smallFileName = "./Core/TestData/DataLoad/l043c3_l043c32a_20120105_dl12948.csv";
				var stPaulSubjurisdictionCodeList = new[] { "BPP", "STP" };
				SetupTheReader(stPaulSubjurisdictionCodeList);

				using (var stream = FileSystemService.OpenRead(smallFileName))
				{
					var result = _reader.ReadFrom(stream);
					WriteErrorsToConsole(result, 10);
					result.RecordsProcessed.ShouldBeEqualTo(72);
					result.Errors.Count.ShouldBeEqualTo(0);
				}
			}

			[Test][Retry(2)]
			public void Given_an_average_file__should_return_correct_number_of_records_processed_and_no_errors()
			{
				const string averageFileName = "./Core/TestData/DataLoad/l246_l246002b_20120209_dl12986.csv";
				var williamsonCountySubjurisdictionCodeList = new[]
				{
					"000", "101", "102", "103", "104", "105",
					"107", "108", "109", "110", "111", "112",
					"1AU", "1JA", "201", "204", "205", "208",
					"209", "213", "215", "218", "231", "233",
					"902", "904", "905", "906", "907", "908",
					"911", "912", "913", "914", "ACC", "AUI",
					"BCW", "BPP", "CED", "CFI", "CLI", "CPF",
					"CRI", "DBC", "DCS", "DSS", "E10", "E11",
					"E12", "ES3", "ES4", "ES5", "ES6", "ES7",
					"ES8", "ES9", "F90", "F91", "I00", "J02",
					"JOI", "L01", "LHI", "M11", "M12", "M23",
					"M24", "M27", "M28", "M29", "M33", "M34",
					"M35", "M38", "M42", "M45", "M46", "M47",
					"M48", "P01", "PID", "R59", "R70", "R75",
					"RD1", "RFM", "SBU", "SLI", "SPF", "SRI",
					"W12", "WD1"
				};

				SetupTheReader(williamsonCountySubjurisdictionCodeList);

				using (var stream = FileSystemService.OpenRead(averageFileName))
				{
					var result = _reader.ReadFrom(stream);
					WriteErrorsToConsole(result, 10);
					result.RecordsProcessed.ShouldBeEqualTo(118110);
					result.Errors.Count.ShouldBeEqualTo(0);
				}
			}

			[Test][Retry(2)]
			public void Given_one_of_the_largest_files__should_return_correct_number_of_records_processed_and_no_errors()
			{
				const string hugeFileName = "./Core/TestData/DataLoad/l107_l107003b_20130207_dl13712.csv";

				var hendersonCountySubjurisdictionCodeList = new[]
				{
					"000", "102", "103", "104", "105", "106", "107", "108", "110", "112", "201", "901",
					"904", "906", "907", "908", "910", "AMW", "BP4", "BPP", "CCC", "CE2", "CE3", "CE4",
					"CE5", "CED", "CPS", "CTL", "ES4", "ES5", "EUS", "FM ", "FR ", "HFD", "LF ", "LVD",
					"MLD", "N  ", "PFD", "RBG", "RD ", "ROW", "SCH", "SOT"
				};
				SetupTheReader(hendersonCountySubjurisdictionCodeList);

				using (var stream = FileSystemService.OpenRead(hugeFileName))
				{
					var result = _reader.ReadFrom(stream);
					WriteErrorsToConsole(result, 1000);
					result.RecordsProcessed.ShouldBeEqualTo(731510);
					result.Errors.Count.ShouldBeEqualTo(0);
				}
			}

			private static void CreateSubjurisdictionList(IEnumerable<string> subjurisdictionCodes)
			{
				foreach (var subjurisdictionCode in subjurisdictionCodes)
				{
					Repository.Save(new Subjurisdiction { SubjurisdictionCode = subjurisdictionCode });
				}
			}

			private void SetupTheReader(IEnumerable<string> subjurisdictionList)
			{
				CreateSubjurisdictionList(subjurisdictionList);
				_reader = IoCUtility.GetInstance<ReadDataloadCsvFile>();
			}


			private static void WriteErrorsToConsole(DataLoadResult result, int limit)
			{
				var errorNumber = 0;
				foreach (var error in result.Errors)
				{
					errorNumber++;
					Console.WriteLine("Error #{0}: {1}", errorNumber, error);
					if (errorNumber == limit)
					{
						break;
					}
				}
			}


		}

		[TestFixture]
		public class When_asked_to_read_from_a_stream : IntegrationTestBase
		{
			private ReadDataloadCsvFile _reader;

			[Test][Retry(2)]
			public void Given_1_data_row_that_is_missing_the_Jurisdiction_Code__should_return_a_result_with_RecordsProcessed_equal_to_1_and_an_error_message_for_the_Jurisdiction_Code()
			{
				const string input = @"DATA_LOAD_EVENT_ID,ID,TAX_ROLL_KEY,JURISDICTION_CODE,SUBJURISDICTION_CODE,NAME_1,NAME_2,MAILING_STREET,MAILING_CITY,MAILING_STATE,MAILING_ZIPCODE,MAILING_ZIPPLUS,RETURN_INDICATOR,PROPERTY_TYPE,ACCOUNT_NUMBER,GEO_NUMBER,TAX_ROLL_LEGAL_DESCRIPTION,SELECT_FLAG,CAUSE_NUMBER,BANKRUPTCY,JURIS_CAUSE,JUDGMENT_DATE,SITUS_STREET,SITUS_CITY,SITUS_STATE,SITUS_ZIPCODE,SITUS_ZIPPLUS,ACRES,TRACT,BLOCK,LOT,ADDITION,MINERAL_INTEREST,TYPE_INTEREST,DECIMAL_INTEREST,LEASE_TYPE,MINERAL_LEASE_NUMBER,RECEIPT,PROPERTY_LOAD_COMMENT,HOLD_INDICATOR,TAX_YEAR,DELINQUENCY_DATE,ORIGINAL_TAX,BASE_TAX,MAINTENANCE_OPERATIONS_TAX,INTEREST_SINKING_TAX,CANCEL_INDICATOR,PAID_INDICATOR,ROLLBACK_INDICATOR,DATA_LOAD_PIP_ID,JUDGMENT_FROM_DATE,JUDGMENT_TO_DATE,PAYOUT_DATE,MVBA_ACCOUNT_NUMBER,LAW_3311_FLAG,^@^@^
13838,11570,013240,,000,""HARRISON, BENJAMIN & CHRISTA"",,PO BOX 231,WALNUT SPRINGS,TX,76690,0023,N,R,R11367,,""ABST A0749 SMITH, W H  28X69  LABEL # RAD054068 3.610000 AC"", ,,,,,8108 FM 927 ,,,,,3.61,,,,,,,,,,,,O,2012,,,222.94,0,0,No,No,N,1047,,,,R11367,,^@^@^
";
				var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
				var result = _reader.ReadFrom(stream);
				result.RecordsProcessed.ShouldBeEqualTo(1);
				result.Errors.Count.ShouldBeEqualTo(1);

				var error = result.Errors.Single();
				error.ShouldBeEqualTo("Row 1 error: Jurisdiction Code cannot be blank.");
			}

			[Test][Retry(2)]
			public void Given_1_data_row_with_an_invalid_Paid_Indicator_code__should_return_a_result_with_with_RecordsProcessed_equal_to_1_and_an_error_message_for_the_Paid_Indicator_Code()
			{
				const string input = @"DATA_LOAD_EVENT_ID,ID,TAX_ROLL_KEY,JURISDICTION_CODE,SUBJURISDICTION_CODE,NAME_1,NAME_2,MAILING_STREET,MAILING_CITY,MAILING_STATE,MAILING_ZIPCODE,MAILING_ZIPPLUS,RETURN_INDICATOR,PROPERTY_TYPE,ACCOUNT_NUMBER,GEO_NUMBER,TAX_ROLL_LEGAL_DESCRIPTION,SELECT_FLAG,CAUSE_NUMBER,BANKRUPTCY,JURIS_CAUSE,JUDGMENT_DATE,SITUS_STREET,SITUS_CITY,SITUS_STATE,SITUS_ZIPCODE,SITUS_ZIPPLUS,ACRES,TRACT,BLOCK,LOT,ADDITION,MINERAL_INTEREST,TYPE_INTEREST,DECIMAL_INTEREST,LEASE_TYPE,MINERAL_LEASE_NUMBER,RECEIPT,PROPERTY_LOAD_COMMENT,HOLD_INDICATOR,TAX_YEAR,DELINQUENCY_DATE,ORIGINAL_TAX,BASE_TAX,MAINTENANCE_OPERATIONS_TAX,INTEREST_SINKING_TAX,CANCEL_INDICATOR,PAID_INDICATOR,ROLLBACK_INDICATOR,DATA_LOAD_PIP_ID,JUDGMENT_FROM_DATE,JUDGMENT_TO_DATE,PAYOUT_DATE,MVBA_ACCOUNT_NUMBER,LAW_3311_FLAG,^@^@^
13838,11570,13240,L018,000,""HARRISON, BENJAMIN & CHRISTA"",,PO BOX 231,WALNUT SPRINGS,TX,76690,23,N,R,R11367,,""ABST A0749 SMITH, W H  28X69  LABEL # RAD054068 3.610000 AC"", ,,,,,8108 FM 927 ,,,,,3.61,,,,,,,,,,,,O,2012,,,222.94,0,0,No,ZZZ,N,1047,,,,R11367,,^@^@^
";
				var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
				var result = _reader.ReadFrom(stream);
				result.RecordsProcessed.ShouldBeEqualTo(1);
				result.Errors.Count.ShouldBeEqualTo(1);

				var error = result.Errors.Single();
				error.ShouldBeEqualTo("Row 1 error: 'ZZZ' is not a valid Paid Indicator.");
			}

			[Test][Retry(2)]
			public void Given_1_data_row_where_the_Subjurisdiction_Code_is_blank__should_return_a_result_with_RecordsProcessed_equal_to_1_and_an_error_message_for_the_Subjurisdiction_Code()
			{
				const string input = @"DATA_LOAD_EVENT_ID,ID,TAX_ROLL_KEY,JURISDICTION_CODE,SUBJURISDICTION_CODE,NAME_1,NAME_2,MAILING_STREET,MAILING_CITY,MAILING_STATE,MAILING_ZIPCODE,MAILING_ZIPPLUS,RETURN_INDICATOR,PROPERTY_TYPE,ACCOUNT_NUMBER,GEO_NUMBER,TAX_ROLL_LEGAL_DESCRIPTION,SELECT_FLAG,CAUSE_NUMBER,BANKRUPTCY,JURIS_CAUSE,JUDGMENT_DATE,SITUS_STREET,SITUS_CITY,SITUS_STATE,SITUS_ZIPCODE,SITUS_ZIPPLUS,ACRES,TRACT,BLOCK,LOT,ADDITION,MINERAL_INTEREST,TYPE_INTEREST,DECIMAL_INTEREST,LEASE_TYPE,MINERAL_LEASE_NUMBER,RECEIPT,PROPERTY_LOAD_COMMENT,HOLD_INDICATOR,TAX_YEAR,DELINQUENCY_DATE,ORIGINAL_TAX,BASE_TAX,MAINTENANCE_OPERATIONS_TAX,INTEREST_SINKING_TAX,CANCEL_INDICATOR,PAID_INDICATOR,ROLLBACK_INDICATOR,DATA_LOAD_PIP_ID,JUDGMENT_FROM_DATE,JUDGMENT_TO_DATE,PAYOUT_DATE,MVBA_ACCOUNT_NUMBER,LAW_3311_FLAG,^@^@^
13838,11570,013240,L018,,""HARRISON, BENJAMIN & CHRISTA"",,PO BOX 231,WALNUT SPRINGS,TX,76690,0023,N,R,R11367,,""ABST A0749 SMITH, W H  28X69  LABEL # RAD054068 3.610000 AC"", ,,,,,8108 FM 927 ,,,,,3.61,,,,,,,,,,,,O,2012,,,222.94,0,0,No,No,N,1047,,,,R11367,,^@^@^
";
				var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
				var result = _reader.ReadFrom(stream);
				result.RecordsProcessed.ShouldBeEqualTo(1);
				result.Errors.Count.ShouldBeEqualTo(1);

				var error = result.Errors.Single();
				error.ShouldBeEqualTo("Row 1 error: Subjurisdiction Code cannot be blank.");
			}

			[Test][Retry(2)]
			public void Given_1_data_row_where_the_Subjurisdiction_Code_is_not_in_the_database__should_return_with_RecordsProcessed_equal_to_1_and_an_error_message_for_the_Subjurisdiction_Code()
			{
				const string input = @"DATA_LOAD_EVENT_ID,ID,TAX_ROLL_KEY,JURISDICTION_CODE,SUBJURISDICTION_CODE,NAME_1,NAME_2,MAILING_STREET,MAILING_CITY,MAILING_STATE,MAILING_ZIPCODE,MAILING_ZIPPLUS,RETURN_INDICATOR,PROPERTY_TYPE,ACCOUNT_NUMBER,GEO_NUMBER,TAX_ROLL_LEGAL_DESCRIPTION,SELECT_FLAG,CAUSE_NUMBER,BANKRUPTCY,JURIS_CAUSE,JUDGMENT_DATE,SITUS_STREET,SITUS_CITY,SITUS_STATE,SITUS_ZIPCODE,SITUS_ZIPPLUS,ACRES,TRACT,BLOCK,LOT,ADDITION,MINERAL_INTEREST,TYPE_INTEREST,DECIMAL_INTEREST,LEASE_TYPE,MINERAL_LEASE_NUMBER,RECEIPT,PROPERTY_LOAD_COMMENT,HOLD_INDICATOR,TAX_YEAR,DELINQUENCY_DATE,ORIGINAL_TAX,BASE_TAX,MAINTENANCE_OPERATIONS_TAX,INTEREST_SINKING_TAX,CANCEL_INDICATOR,PAID_INDICATOR,ROLLBACK_INDICATOR,DATA_LOAD_PIP_ID,JUDGMENT_FROM_DATE,JUDGMENT_TO_DATE,PAYOUT_DATE,MVBA_ACCOUNT_NUMBER,LAW_3311_FLAG,^@^@^
13838,11570,013240,L018,900,""HARRISON, BENJAMIN & CHRISTA"",,PO BOX 231,WALNUT SPRINGS,TX,76690,0023,N,R,R11367,,""ABST A0749 SMITH, W H  28X69  LABEL # RAD054068 3.610000 AC"", ,,,,,8108 FM 927 ,,,,,3.61,,,,,,,,,,,,O,2012,,,222.94,0,0,No,No,N,1047,,,,R11367,,^@^@^
";
				var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
				var result = _reader.ReadFrom(stream);
				result.RecordsProcessed.ShouldBeEqualTo(1);
				result.Errors.Count.ShouldBeEqualTo(1);

				var error = result.Errors.Single();
				error.ShouldBeEqualTo("Row 1 error: '900' is not a valid Subjurisdiction Code.");
			}

			[Test][Retry(2)]
			public void Given_1_valid_data_row__should_return_a_result_with_with_RecordsProcessed_equal_to_1_and_no_errors()
			{
				const string input = @"DATA_LOAD_EVENT_ID,ID,TAX_ROLL_KEY,JURISDICTION_CODE,SUBJURISDICTION_CODE,NAME_1,NAME_2,MAILING_STREET,MAILING_CITY,MAILING_STATE,MAILING_ZIPCODE,MAILING_ZIPPLUS,RETURN_INDICATOR,PROPERTY_TYPE,ACCOUNT_NUMBER,GEO_NUMBER,TAX_ROLL_LEGAL_DESCRIPTION,SELECT_FLAG,CAUSE_NUMBER,BANKRUPTCY,JURIS_CAUSE,JUDGMENT_DATE,SITUS_STREET,SITUS_CITY,SITUS_STATE,SITUS_ZIPCODE,SITUS_ZIPPLUS,ACRES,TRACT,BLOCK,LOT,ADDITION,MINERAL_INTEREST,TYPE_INTEREST,DECIMAL_INTEREST,LEASE_TYPE,MINERAL_LEASE_NUMBER,RECEIPT,PROPERTY_LOAD_COMMENT,HOLD_INDICATOR,TAX_YEAR,DELINQUENCY_DATE,ORIGINAL_TAX,BASE_TAX,MAINTENANCE_OPERATIONS_TAX,INTEREST_SINKING_TAX,CANCEL_INDICATOR,PAID_INDICATOR,ROLLBACK_INDICATOR,DATA_LOAD_PIP_ID,JUDGMENT_FROM_DATE,JUDGMENT_TO_DATE,PAYOUT_DATE,MVBA_ACCOUNT_NUMBER,LAW_3311_FLAG,^@^@^
13838,11570,013240,L018,000,""HARRISON, BENJAMIN & CHRISTA"",,PO BOX 231,WALNUT SPRINGS,TX,76690,0023,N,R,R11367,,""ABST A0749 SMITH, W H  28X69  LABEL # RAD054068 3.610000 AC"", ,,,,,8108 FM 927 ,,,,,3.61,,,,,,,,,,,,O,2012,,,222.94,0,0,No,No,N,1047,,,,R11367,,^@^@^
";
				var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
				var result = _reader.ReadFrom(stream);
				result.Errors.Any().ShouldBeFalse(() => result.Errors.First());
				result.RecordsProcessed.ShouldBeEqualTo(1);

			}

			[Test][Retry(2)]
			public void Given_2_data_rows_with_different_Jurisdiction_Codes__should_return_a_result_with_RecordsProcessed_equal_to_2_and_an_error_message_for_the_non_matching_Jurisdiction_Code()
			{
				const string input = @"DATA_LOAD_EVENT_ID,ID,TAX_ROLL_KEY,JURISDICTION_CODE,SUBJURISDICTION_CODE,NAME_1,NAME_2,MAILING_STREET,MAILING_CITY,MAILING_STATE,MAILING_ZIPCODE,MAILING_ZIPPLUS,RETURN_INDICATOR,PROPERTY_TYPE,ACCOUNT_NUMBER,GEO_NUMBER,TAX_ROLL_LEGAL_DESCRIPTION,SELECT_FLAG,CAUSE_NUMBER,BANKRUPTCY,JURIS_CAUSE,JUDGMENT_DATE,SITUS_STREET,SITUS_CITY,SITUS_STATE,SITUS_ZIPCODE,SITUS_ZIPPLUS,ACRES,TRACT,BLOCK,LOT,ADDITION,MINERAL_INTEREST,TYPE_INTEREST,DECIMAL_INTEREST,LEASE_TYPE,MINERAL_LEASE_NUMBER,RECEIPT,PROPERTY_LOAD_COMMENT,HOLD_INDICATOR,TAX_YEAR,DELINQUENCY_DATE,ORIGINAL_TAX,BASE_TAX,MAINTENANCE_OPERATIONS_TAX,INTEREST_SINKING_TAX,CANCEL_INDICATOR,PAID_INDICATOR,ROLLBACK_INDICATOR,DATA_LOAD_PIP_ID,JUDGMENT_FROM_DATE,JUDGMENT_TO_DATE,PAYOUT_DATE,MVBA_ACCOUNT_NUMBER,LAW_3311_FLAG,^@^@^
13838,11570,013240,L018,000,""HARRISON, BENJAMIN & CHRISTA"",,PO BOX 231,WALNUT SPRINGS,TX,76690,0023,N,R,R11367,,""ABST A0749 SMITH, W H  28X69  LABEL # RAD054068 3.610000 AC"", ,,,,,8108 FM 927 ,,,,,3.61,,,,,,,,,,,,O,2012,,,222.94,0,0,No,No,N,1047,,,,R11367,,^@^@^
13838,11571,013240,L108,000,""HARRISON, BENJAMIN & CHRISTA"",,PO BOX 231,WALNUT SPRINGS,TX,76690,0023,N,R,R11367,,""ABST A0749 SMITH, W H  28X69  LABEL # RAD054068 3.610000 AC"", ,,,,,8108 FM 927 ,,,,,3.61,,,,,,,,,,,,O,2012,,,7.4,0,0,No,No,N,1047,,,,R11367,,^@^@^
";
				var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
				var result = _reader.ReadFrom(stream);
				result.RecordsProcessed.ShouldBeEqualTo(2);
				result.Errors.Count.ShouldBeEqualTo(1);

				var error = result.Errors.Single();
				error.ShouldBeEqualTo("Row 2 " + ReadDataloadCsvFile.ErrorHasADifferentJurisdictionCode);
			}

			[Test][Retry(2)]
			public void Given_an_empty_stream__should_return__no_records_in_data_load_file__error()
			{
				const string input = "";
				var stream = new MemoryStream(Encoding.ASCII.GetBytes(input));
				var result = _reader.ReadFrom(stream);
				result.Errors.Any(x => x == ReadDataloadCsvFile.ErrorNoRecordsInDataLoadFile).ShouldBeTrue();
			}

			protected override void Before_Each_Test()
			{
				var jurisdiction = new Jurisdiction { JurisdictionCode = "L001", IsTaxCollectionJurisdiction = true };
				Repository.Save(jurisdiction);
				Repository.Save(new Subjurisdiction
				{
					SubjurisdictionCode = "000",
					Jurisdiction = jurisdiction
				});

				_reader = IoCUtility.GetInstance<ReadDataloadCsvFile>();
			}
		}
	}
}
