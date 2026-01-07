using System.Collections.Generic;
using System.Linq;

using EtlGate;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class CsvFileMergeSorterTests
	{
		[TestFixture]
		public class When_asked_to_sort_a_file : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_file_with_2_records__should_sort_the_records()
			{
				var tempFileName = IoCUtility.GetInstance<IMediator>().Send(new GetTempFileName.Request()).Result;
				const string content = @"JURISDICTION_CODE,ACCOUNT_NUMBER,ENTERPRISE_ID,PROPERTY_TYPE,TAX_ROLL_ADDRESS_TYPE,IS_CURRENT_TAX_ROLL_ADDRESS,TAX_ROLL_OWNER_ID,TAX_ROLL_NAME_1,TAX_ROLL_NAME_2,TAX_ROLL_STREET,TAX_ROLL_CITY,TAX_ROLL_STATE,TAX_ROLL_ZIPCODE,TAX_ROLL_ZIPPLUS,TAX_ROLL_DELIVERY_POINT,TAX_ROLL_ADDR_RESULT_CODE,TAX_ROLL_OWN_ALTER_LOGIN_NAME,TAX_ROLL_ADDR_ADD_DATE,TAX_ROLL_ACCT_OWN_LOGIN_NAME,TAX_ROLL_ADDR_RETURN_DATE,TAX_ROLL_ADDR_RETURN_TYPE,MVBA_ADDRESS_TYPE,MVBA_IS_CURRENT_ADDRESS,MVBA_OWNER_ID,MVBA_NAME_1,MVBA_NAME_2,MVBA_STREET,MVBA_CITY,MVBA_STATE,MVBA_ZIPCODE,MVBA_ZIPPLUS,MVBA_DELIVERY_POINT,MVBA_ADDR_RESULT_CODE,MVBA_OWNER_ALTERING_LOGIN_NAME,MVBA_ADDR_ADD_DATE,MVBA_ACCT_OWN_LOGIN_NAME,MVBA_ADDR_RETURN_DATE,MVBA_ADDR_RETURN_TYPE,GEO_NUMBER,TAX_ROLL_LEGAL_DESCRIPTION,MVBA_LEGAL_DESCRIPTION,FEE_3311_LETTER_SENT_FLAG,LEGAL_INFO_SOURCE,CAUSE_NUMBER,BANKRUPTCY_CASE_NUMBER,BANKRUPTCY_THRU_YEAR,JUDGMENT_DATE,JUDGMENT_FROM_YEAR,JUDGMENT_TO_YEAR,HOLDS,SITUS_ADDRESS_SOURCE,SITUS_STREET,SITUS_CITY,SITUS_STATE,SITUS_ZIPCODE,SITUS_ZIPPLUS,ACRES,TRACT,BLOCK,LOT,ADDITION,MINERAL_INTEREST,TYPE_INTEREST,DECIMAL_INTEREST,LEASE_TYPE,MINERAL_LEASE_NUMBER,LAST_WORKSHEET_DATE,LAST_WORKSHEET_USER_LOGIN_NAME,ALTERING_USER_LOGIN_NAME,DATA_LOAD_EVENT_ID,DATA_LOAD_FILE_DATE,DATA_LOAD_FILE_NAME,SUBJURISDICTION_CODE,TAX_YEAR,DELINQUENCY_DATE,ORIGINAL_TAX,BASE_TAX,MAINTENANCE_OPERATIONS_TAX,INTEREST_SINKING_TAX,CURRENT_DUE_DATE,CURRENT_PENALTY_DUE,CURRENT_INTEREST_DUE,CURRENT_FEE_SOURCE,CURRENT_FEE_DUE,CURRENT_TOTAL_DUE,NEXT_DUE_DATE,NEXT_PENALTY_DUE,NEXT_INTEREST_DUE,NEXT_FEE_SOURCE,NEXT_FEE_DUE,NEXT_TOTAL_DUE,CANCEL_INDICATOR,PAID_INDICATOR,ROLLBACK_INDICATOR,TAX_RECORD_ALTER_USER_LOGIN
L196WD,0003,5375490,Real,Tax Office,Y,484821,ALANIZ ALFONZO,,PO Box 331,Tivoli,TX,77990,0331,317,0,ndata load - tax roll,05/20/2007 17:31:33,ndata load - tax roll,11/20/2007 12:19:30,manual,,,,,,,,,,,,,,,,,,5000011,MOBILE HOME 15270,,N,Tax Office,,,,,,,,Tax Office,,,,,,,,,,,,,0,,,,,ndata load - tax roll,15553,07/01/2015 00:00:00,L196WD5B,201,1995,02/01/1996 00:00:00,7.9,7.9,0,0,02/01/2016 00:00:00,.95,19.04,3307 Fee,4.18,32.07,03/01/2016 00:00:00,.95,19.12,3307 Fee,4.2,32.17,No,No,N,ndata load - tax roll
L196WD,000600009000000000000,4243873,Real,Tax Office,Y,2384756,CHANEY ROY GENE,,2223 Green Tee Dr,Pearland,TX,77581,5129,230,0,ndata load - tax roll,03/09/2012 14:09:11,ndata load - tax roll,,,MVBA,Y,3659829,CHANEY ROY GENE,,4055 Village Dr Apt 1903,Pearland,TX,77581,5934,786,0,dgraves,07/10/2015 08:05:57,dgraves,,,118001,UND INT- LT 5 BLK 4 CONNOR TIVOLI 0.20 AC,,N,Tax Office,,,,,,,,Tax Office,,,,,,.202,,4,5,CONNOR,,,0,,,,,dgraves,15553,07/01/2015 00:00:00,L196WD5B,201,2013,02/01/2014 00:00:00,138.34,138.34,0,0,02/01/2016 00:00:00,16.6,34.59,3307 Fee,28.43,217.96,03/01/2016 00:00:00,16.6,35.97,3307 Fee,28.64,219.55,No,No,N,ndata load - tax roll";
				var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
				fileSystemService.Writefile(tempFileName, content);
				var sorter = IoCUtility.GetInstance<ICsvFileMergeSorter>();
				var sortedFile = sorter.Sort(tempFileName, r => r["ACCOUNT_NUMBER"], true);
				fileSystemService.DeleteFile(tempFileName);
				var csvReader = new CsvReader(new DelimitedDataReader(new StreamTokenizer()));
				List<Record> sortedRecords;
				using (var str = fileSystemService.OpenRead(sortedFile))
				{
					sortedRecords = csvReader.ReadFrom(str, hasHeaderRow: true).ToList();
				}
				fileSystemService.DeleteFile(sortedFile);
				sortedRecords[0]["ACCOUNT_NUMBER"].ShouldBeLessThan(sortedRecords[1]["ACCOUNT_NUMBER"]);
			}

			[Test][Retry(2)]
			public void Given_a_file_with_2_records_and_sort_uses_2_merge_files__should_sort_the_records()
			{
				var tempFileName = IoCUtility.GetInstance<IMediator>().Send(new GetTempFileName.Request()).Result;
				const string content = @"JURISDICTION_CODE,ACCOUNT_NUMBER,ENTERPRISE_ID,PROPERTY_TYPE,TAX_ROLL_ADDRESS_TYPE,IS_CURRENT_TAX_ROLL_ADDRESS,TAX_ROLL_OWNER_ID,TAX_ROLL_NAME_1,TAX_ROLL_NAME_2,TAX_ROLL_STREET,TAX_ROLL_CITY,TAX_ROLL_STATE,TAX_ROLL_ZIPCODE,TAX_ROLL_ZIPPLUS,TAX_ROLL_DELIVERY_POINT,TAX_ROLL_ADDR_RESULT_CODE,TAX_ROLL_OWN_ALTER_LOGIN_NAME,TAX_ROLL_ADDR_ADD_DATE,TAX_ROLL_ACCT_OWN_LOGIN_NAME,TAX_ROLL_ADDR_RETURN_DATE,TAX_ROLL_ADDR_RETURN_TYPE,MVBA_ADDRESS_TYPE,MVBA_IS_CURRENT_ADDRESS,MVBA_OWNER_ID,MVBA_NAME_1,MVBA_NAME_2,MVBA_STREET,MVBA_CITY,MVBA_STATE,MVBA_ZIPCODE,MVBA_ZIPPLUS,MVBA_DELIVERY_POINT,MVBA_ADDR_RESULT_CODE,MVBA_OWNER_ALTERING_LOGIN_NAME,MVBA_ADDR_ADD_DATE,MVBA_ACCT_OWN_LOGIN_NAME,MVBA_ADDR_RETURN_DATE,MVBA_ADDR_RETURN_TYPE,GEO_NUMBER,TAX_ROLL_LEGAL_DESCRIPTION,MVBA_LEGAL_DESCRIPTION,FEE_3311_LETTER_SENT_FLAG,LEGAL_INFO_SOURCE,CAUSE_NUMBER,BANKRUPTCY_CASE_NUMBER,BANKRUPTCY_THRU_YEAR,JUDGMENT_DATE,JUDGMENT_FROM_YEAR,JUDGMENT_TO_YEAR,HOLDS,SITUS_ADDRESS_SOURCE,SITUS_STREET,SITUS_CITY,SITUS_STATE,SITUS_ZIPCODE,SITUS_ZIPPLUS,ACRES,TRACT,BLOCK,LOT,ADDITION,MINERAL_INTEREST,TYPE_INTEREST,DECIMAL_INTEREST,LEASE_TYPE,MINERAL_LEASE_NUMBER,LAST_WORKSHEET_DATE,LAST_WORKSHEET_USER_LOGIN_NAME,ALTERING_USER_LOGIN_NAME,DATA_LOAD_EVENT_ID,DATA_LOAD_FILE_DATE,DATA_LOAD_FILE_NAME,SUBJURISDICTION_CODE,TAX_YEAR,DELINQUENCY_DATE,ORIGINAL_TAX,BASE_TAX,MAINTENANCE_OPERATIONS_TAX,INTEREST_SINKING_TAX,CURRENT_DUE_DATE,CURRENT_PENALTY_DUE,CURRENT_INTEREST_DUE,CURRENT_FEE_SOURCE,CURRENT_FEE_DUE,CURRENT_TOTAL_DUE,NEXT_DUE_DATE,NEXT_PENALTY_DUE,NEXT_INTEREST_DUE,NEXT_FEE_SOURCE,NEXT_FEE_DUE,NEXT_TOTAL_DUE,CANCEL_INDICATOR,PAID_INDICATOR,ROLLBACK_INDICATOR,TAX_RECORD_ALTER_USER_LOGIN
L196WD,0003,5375490,Real,Tax Office,Y,484821,ALANIZ ALFONZO,,PO Box 331,Tivoli,TX,77990,0331,317,0,ndata load - tax roll,05/20/2007 17:31:33,ndata load - tax roll,11/20/2007 12:19:30,manual,,,,,,,,,,,,,,,,,,5000011,MOBILE HOME 15270,,N,Tax Office,,,,,,,,Tax Office,,,,,,,,,,,,,0,,,,,ndata load - tax roll,15553,07/01/2015 00:00:00,L196WD5B,201,1995,02/01/1996 00:00:00,7.9,7.9,0,0,02/01/2016 00:00:00,.95,19.04,3307 Fee,4.18,32.07,03/01/2016 00:00:00,.95,19.12,3307 Fee,4.2,32.17,No,No,N,ndata load - tax roll
L196WD,000600009000000000000,4243873,Real,Tax Office,Y,2384756,CHANEY ROY GENE,,2223 Green Tee Dr,Pearland,TX,77581,5129,230,0,ndata load - tax roll,03/09/2012 14:09:11,ndata load - tax roll,,,MVBA,Y,3659829,CHANEY ROY GENE,,4055 Village Dr Apt 1903,Pearland,TX,77581,5934,786,0,dgraves,07/10/2015 08:05:57,dgraves,,,118001,UND INT- LT 5 BLK 4 CONNOR TIVOLI 0.20 AC,,N,Tax Office,,,,,,,,Tax Office,,,,,,.202,,4,5,CONNOR,,,0,,,,,dgraves,15553,07/01/2015 00:00:00,L196WD5B,201,2013,02/01/2014 00:00:00,138.34,138.34,0,0,02/01/2016 00:00:00,16.6,34.59,3307 Fee,28.43,217.96,03/01/2016 00:00:00,16.6,35.97,3307 Fee,28.64,219.55,No,No,N,ndata load - tax roll";
				var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
				fileSystemService.Writefile(tempFileName, content);
				var sorter = IoCUtility.GetInstance<ICsvFileMergeSorter>();
				var sortedFile = sorter.Sort(tempFileName, r => r["ACCOUNT_NUMBER"], true, recordsPerFile: 1);
				fileSystemService.DeleteFile(tempFileName);
				var csvReader = new CsvReader(new DelimitedDataReader(new StreamTokenizer()));
				List<Record> sortedRecords;
				using (var str = fileSystemService.OpenRead(sortedFile))
				{
					sortedRecords = csvReader.ReadFrom(str, hasHeaderRow: true).ToList();
				}
				fileSystemService.DeleteFile(sortedFile);
				sortedRecords[0]["ACCOUNT_NUMBER"].ShouldBeLessThan(sortedRecords[1]["ACCOUNT_NUMBER"]);
			}

			[Test][Retry(2)]
			public void Given_a_file_with_0_records__should_return_a_sorted_file_name()
			{
				var tempFileName = IoCUtility.GetInstance<IMediator>().Send(new GetTempFileName.Request()).Result;
				const string content = @"PROPERTY_ACCOUNT_HOLD_ID,PROPERTY_ACCOUNT_ID,HOLD_DATE,ALTERING_USER_ID,HOLD_TYPE
";
				var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
				fileSystemService.Writefile(tempFileName, content);
				var sorter = IoCUtility.GetInstance<ICsvFileMergeSorter>();
				var sortedFile = sorter.Sort(tempFileName, r => r["ACCOUNT_NUMBER"], true);
				fileSystemService.DeleteFile(tempFileName);
				var csvReader = new CsvReader(new DelimitedDataReader(new StreamTokenizer()));
				List<Record> sortedRecords;
				using (var str = fileSystemService.OpenRead(sortedFile))
				{
					sortedRecords = csvReader.ReadFrom(str, hasHeaderRow: true).ToList();
				}
				fileSystemService.DeleteFile(sortedFile);
				sortedRecords.Count.ShouldBeEqualTo(0);
			}
		}
	}
}