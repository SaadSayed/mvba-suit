using System;
using System.IO;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.RavenDataUpdaters;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Tests.Core.Common.Dataload;

namespace SuitSystem.Tests.Dataload.Dataload
{
	[UsedImplicitly]
	public class ConvertSouthwestDataToMapoutFileTests
	{
		[TestFixture]
		public class SouthwestDataToMapoutFileTests : DataloadTestBase
		{
			private string _dataDir;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "SouthwestData");
				Console.Error.WriteLine("dataload test data dir is "+_dataDir);
				InjectCodesAndStringMatchesIntoRavenDb();
				FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
			}

			private static void InjectCodesAndStringMatchesIntoRavenDb()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0007_AddSouthwestDataCodes>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0024_AddBppCodeToSouthwestDataSubjurisdictionConfigurations>().Update();
			}

			private void Convert(string jurisdictionCode, string dataloadFileDate, string clientDataFileName = null, string maxTaxYearWanted = "2017", int mapYear9999To = 2017, [CanBeNull] string fileSuffix=null)
			{
				clientDataFileName.ShouldNotBeNull("add client data file name");

				var dataDir = Path.Combine(_dataDir, jurisdictionCode);
				var dataFile = FileTestTools.LoadClientDataIntoMemory(dataDir, clientDataFileName);

				FileType.SouthwestData.IsMatch(dataFile).ShouldBeTrue();

				var convertedClientFileInfo = IoCUtility.GetInstance<IMediator>().Send(new ConvertSouthwestDataToMapoutFile.Request(jurisdictionCode, dataloadFileDate, dataFile, maxTaxYearWanted, mapYear9999To)).Result;

				DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

				var expectedFileName = "mapout_" + jurisdictionCode + ".expected"+ (fileSuffix is null ? "" : "." + fileSuffix) + ".txt";
				var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);

				DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
			}


			[Test][Retry(2)]
			public void Can_convert_L030()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				const string jurisdictionCode = "L030";
				var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
				var codesToChange = new[] { "000", "101", "102", "103", "104", "901", "902", "903", "BPP", "RD" }.ToHashSet();
				foreach (var subjurisdiction in jurisdiction.Subjurisdictions.Where(x => codesToChange.Contains(x.SubjurisdictionCode)))
				{
					subjurisdiction.Fee3311Enabled = false;
					mediator.SaveToSqlServer(subjurisdiction);
				}
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert(jurisdictionCode, "12/11/2018", clientDataFileName:"CALLAHAN CO DELQ ATTY FILE 12.10.18.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L030_csv()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				const string jurisdictionCode = "L030";
				var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
				var codesToChange = new[] { "000", "101", "102", "103", "104", "901", "902", "903", "BPP", "RD" }.ToHashSet();
				foreach (var subjurisdiction in jurisdiction.Subjurisdictions.Where(x => codesToChange.Contains(x.SubjurisdictionCode)))
				{
					subjurisdiction.Fee3311Enabled = false;
					mediator.SaveToSqlServer(subjurisdiction);
                }
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L030", "4/2/2020", clientDataFileName:"CALLAHAN CO DELQ ATTY FLE 4.2.20.csv", fileSuffix:"csv");
			}

			[Test][Retry(2)]
			public void Can_convert_L077AD()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L077AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L077AD", "12/18/2018", clientDataFileName:"FLOYD CAD DELQ ATTY FILE 12.10.18.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L102()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L102";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L102", "12/18/2018", clientDataFileName:"HARRISON CO DELQ ATTY FILE 12.10.18.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L102AD()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L102AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L102AD", "11/8/2018", "HARRISON CAD DELQ ATTY FILE 11.5.18.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L165AD()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L165AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L165AD", "1/15/2019", clientDataFileName:"115191028.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L165AD_with_half_pays_file_date_Jan_15()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L165AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L165AD", "1/15/2020", clientDataFileName:"03022020.0348.txt", fileSuffix:"03022020.0115");
			}

			[Test][Retry(2)]
			public void Can_convert_L165AD_with_half_pays_file_date_Jul_1()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L165AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L165AD", "7/1/2020", clientDataFileName: "03022020.0348.txt", fileSuffix: "03022020.0701");
			}

            [Test][Retry(2)]
			public void Can_convert_L165AD_with_half_pays_file_date_Aug_1()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L165AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L165AD", "8/1/2020", clientDataFileName: "03022020.0348.txt", fileSuffix: "03022020.0801");
			}

			[Test][Retry(2)]
			public void Can_convert_L195AD()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L195AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L195AD", "11/8/2018", clientDataFileName:"REEVES CAD DELQ ATTY FILE 11.5.18.txt");
			}


            [Test][Retry(2)]
            public void Can_convert_L195AD_csv_with_newlines_in_fields()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L195AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L195AD", "3/1/2021", clientDataFileName: "REEVES DELQ FILE 3.1.21.csv", fileSuffix: "newlines.csv");
            }

            [Test][Retry(2)]
            public void Can_convert_L195AD_pipe_delimited_with_newlines_in_fields()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L195AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L195AD", "6/16/2021", clientDataFileName: "REEVES CO DELQ ATTY FILE 6.16.21.txt", fileSuffix: "newlines");
            }

            [Test][Retry(2)]
			public void Can_convert_L200()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L200";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L200", "11/2/2018", clientDataFileName:"RUNNELS CO.txt");
			}

			[Test][Retry(2)]
			public void Can_convert_L215()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L215";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L215", "12/18/2018", clientDataFileName:"STEPHENS TAX DELQ ATTY FILE 12.10.18.txt");
            }

            [Test][Retry(2)]
            public void Given_IgnoreClientBankruptcyCodes_is_true__should_ignore_client_bankruptcy_info()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L215";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = true;
                mediator.SaveToSqlServer(jurisdiction);

                Convert("L215", "12/18/2018", clientDataFileName: "STEPHENS TAX DELQ ATTY FILE 12.10.18.txt", fileSuffix: "ignore_bankruptcy_codes");
            }
        }
	}
}