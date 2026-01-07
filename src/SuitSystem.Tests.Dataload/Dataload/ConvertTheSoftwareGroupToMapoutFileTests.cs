using System;
using System.IO;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.RavenDataUpdaters;
using SuitSystem.Core.Utilities;
using SuitSystem.Tests.Core.Common.Dataload;

namespace SuitSystem.Tests.Dataload.Dataload
{
	[UsedImplicitly]
	public class ConvertTheSoftwareGroupToMapoutFileTests
	{
		[TestFixture]
		public class TheSoftwareGroupToMapoutFileTests : DataloadTestBase
		{
			private string _dataDir;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "TheSoftwareGroup");
				Console.Error.WriteLine("dataload test data dir is "+_dataDir);
				InjectCodesAndStringMatchesIntoRavenDb();
				FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
			}

			private static void InjectCodesAndStringMatchesIntoRavenDb()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0009_AddTheSoftwareGroupCodes>().Update();
			}

			private void Convert(string jurisdictionCode, string dataloadFileDate, string clientDataFileName = null, string maxTaxYearWanted = "2019", [CanBeNull] string splitAccountsContent=null, [CanBeNull] string fileSuffix=null)
			{
				var dataDir = Path.Combine(_dataDir, jurisdictionCode);
				var dataFile = FileTestTools.LoadClientDataIntoMemory(dataDir, clientDataFileName);
				var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();

				string splitAccountsFilePath = null;
				if (!(splitAccountsContent is null))
				{
					splitAccountsFilePath = Path.Combine(_dataDir, "splits.csv");
					fileSystemService.Writefile(splitAccountsFilePath,splitAccountsContent);
				}

				FileType.TheSoftwareGroup.IsMatch(dataFile).ShouldBeTrue();

				var convertedClientFileInfo = IoCUtility.GetInstance<IMediator>().Send(new ConvertTheSoftwareGroupToMapoutFile.Request(jurisdictionCode, dataloadFileDate, dataFile, maxTaxYearWanted, splitAccountsFilePath)).Result;

				DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

				var expectedFileName = "mapout_" + jurisdictionCode + ".expected"+ (fileSuffix is null ? "" : "." + fileSuffix) + ".txt";
				var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);

				DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
			}

			[Test][Retry(2)]
			public void Can_convert_L001()
			{
				Convert("L001", "1/11/2019", "DataExport122482.txt", "2017");
			}

			[Test][Retry(2)]
			public void Can_convert_L001_with_extra_C3_characters()
			{
				Convert("L001", "10/15/2019", "DataExport130932.txt", "2018", fileSuffix:"c3");
			}

			[Test][Retry(2)]
			public void Can_convert_L011()
			{
				Convert("L011", "1/10/2019", clientDataFileName:"DataExport110161.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L093AD_Default_sub_type()
			{
				Convert("L093AD", "1/8/2019", "DataExport452340.txt", "2017");
			}

			[Test][Retry(2)]
			public void Can_convert_L093AD_AddSitus_sub_type()
			{
				Convert("L093AD", "1/8/2019", "DataExport470338.txt", fileSuffix: "addsitus");
			}

			[Test][Retry(2)]
			public void Can_convert_L094()
			{
				Convert("L094", "1/8/2019", clientDataFileName:"DataExport209490.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_Can_convert_L094_with_pipe_sets_in_property_descriptions()
			{
				Convert("L094", "6/15/2020", "DataExport256237.txt", fileSuffix: "desc_pipe_sets");
			}

			[Test][Retry(2)]
			public void Can_convert_L105()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L105";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L105", "1/10/2019", clientDataFileName:"DataExport170692.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L121()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L121";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L121", "1/8/2019", "DataExport71750.txt", "2017");
			}

			[Test][Retry(2)]
			public void Can_convert_L121_utf8_chars()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L121";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L121", "10/25/2019", "L121.DataExport76379.txt", "2017", fileSuffix: "utf8");
			}

			[Test][Retry(2)]
			public void Can_convert_L147AD()
			{
				Convert("L147AD", "12/5/2018", clientDataFileName:"DataExport77048.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L147C2()
			{
				Convert("L147C2", "12/5/2018", clientDataFileName:"DataExport77048.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L147S1()
			{
				Convert("L147S1", "12/5/2018", clientDataFileName:"DataExport77048.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L147S1_with_account_splits_file()
			{
				const string splitAccountsContent = @"Source,Jurisdiction Code,Their Account Number,Our Suffix,Their Geo Number,Name,Street,City,State,ZipCode,ZipPlus
45109,L147S1,N408019,C,198-1-51-262609-000-R-000,UNKNOWN,,,,,
48749,L147S1,N408019,D,0400506-004639-RI,LAWLEY WILLIAM OLIVER,JOHN AYERS LAWLEY-TTEE,ARLINGTON,TX,76013,3910
RAVEN,L147S1,N422500,A,0400448050734RI,MOUNTAIN LAUREL MANAGEMENT LLC,438 Northridge Dr,San Antonio,TX,78209,2947
RAVEN,L147S1,N422500,B,198151217633000R035,COOK LADONA HONEA,6506 Tucker Dr,Weatherford,TX,76085,8119
RAVEN,L147S1,N422515,A,0139184050636RI,MORRISON BARBARA,797 Lcr 800,Groesbeck,TX,76642,2268
RAVEN,L147S1,N422515,B,198151209926000R037,BEAN RICHARD ALAN,12615 Breckenridge Dr,Dallas,TX,75230,2001
RAVEN,L147S1,N422517,A,198151209926000R038,FLOWERS DEBRA NELL,2009 W Wheeler Ave Lot 114,Aransas Pass,TX,78336,4751
RAVEN,L147S1,N422517,B,0139160050636RI,MORRISON BARBARA,797 Lcr 800,Groesbeck,TX,76642,2268
RAVEN,L147S1,N422675,A,198151222630000R038,FLOWERS DEBRA NELL,2009 W Wheeler Ave Lot 114,Aransas Pass,TX,78336,4751
RAVEN,L147S1,N422675,B,0400459001293RI,MILLS PAUL,3620 S Olathe Way,Aurora,CO,80013,2849";
				Convert("L147S1", "12/5/2018", clientDataFileName:"DataExport77048.txt", splitAccountsContent: splitAccountsContent, fileSuffix: "split");
			}

			[Test][Retry(2)]
			public void Can_convert_L163()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var subjurisdictions = mediator.GetSubjurisdictionsInJurisdictionOrderedByContractSortName("L163");
				foreach (var subj in subjurisdictions)
				{
					if (!subj.Fee3311Enabled)
					{
						continue;
					}

					subj.Fee3311Enabled = false;
					mediator.SaveToSqlServer(subj);
                }
                const string jurisdictionCode = "L163";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L163", "12/11/2018", clientDataFileName:"DataExport454398.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L246()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L246";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L246", "1/15/2019", clientDataFileName:"DataExport390782.txt");
			}

            [Test][Retry(2)]
            public void Given_IgnoreClientBankruptcyCodes_is_true__should_ignore_client_bankruptcy_info()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L246";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = true;
                mediator.SaveToSqlServer(jurisdiction);

                Convert("L246", "1/15/2019", clientDataFileName: "DataExport390782.txt", fileSuffix: "ignore_bankruptcy_codes");
            }
        }
	}
}