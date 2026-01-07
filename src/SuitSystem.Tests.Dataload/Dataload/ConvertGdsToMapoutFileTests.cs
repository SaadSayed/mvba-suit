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
	public class ConvertGdsToMapoutFileTests
	{
		[TestFixture]
		public class GdsToMapoutFileTests : DataloadTestBase
		{
			private string _dataDir;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "Gds");
				Console.Error.WriteLine("dataload test data dir is "+_dataDir);
				InjectCodesAndStringMatchesIntoRavenDb();
				FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
			}

			private static void InjectCodesAndStringMatchesIntoRavenDb()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0006_AddGdsCodes>().Update();
			}

			private void Convert(string jurisdictionCode, string dataloadFileDate, string maxTaxYearWanted="2017", string clientDataFileName = "MVBFILE.TXT", [CanBeNull] string fileSuffix=null)
			{
				var dataDir = Path.Combine(_dataDir, jurisdictionCode);
				var dataFile = FileTestTools.LoadClientDataIntoMemory(dataDir, clientDataFileName);

				FileType.Gds.IsMatch(dataFile).ShouldBeTrue();

				var convertedClientFileInfo = IoCUtility.GetInstance<IMediator>().Send(new ConvertGdsToMapoutFile.Request(jurisdictionCode, dataloadFileDate, dataFile, maxTaxYearWanted)).Result;

				DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

				var expectedFileName = "mapout_" + jurisdictionCode + ".expected"+(fileSuffix is null ? "" : "." +fileSuffix)+".txt";
				var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);

				DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
			}


			[Test][Retry(2)]
			public void Can_convert_L047()
			{
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L047";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L047", "11/19/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L072()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L072";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                var codesWith3311 = new[] { "000", "101", "LRP", "SGO", "SPC", "SSA", "WD3" }.ToHashSet();
                foreach (var subjurisdiction in jurisdiction.Subjurisdictions)
                {
                    subjurisdiction.Fee3311Enabled = codesWith3311.Contains(subjurisdiction.SubjurisdictionCode);
                    mediator.SaveToSqlServer(subjurisdiction);
                }
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L072", "11/07/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L072_csv_file_is_unsorted()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L072";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                var codesWith3311 = new[] { "000", "101", "LRP", "SGO", "SPC", "SSA", "WD3" }.ToHashSet();
                foreach (var subjurisdiction in jurisdiction.Subjurisdictions)
                {
                    subjurisdiction.Fee3311Enabled = codesWith3311.Contains(subjurisdiction.SubjurisdictionCode);
                    mediator.SaveToSqlServer(subjurisdiction);
                }
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L072", "07/12/2021", clientDataFileName: "L072Jul_mvbafile.csv", fileSuffix: "unsorted");
			}

			[Test][Retry(2)]
			public void Can_convert_L092S1()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L092S1";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L092S1", "8/01/2018", clientDataFileName:"OTHFILE.TXT");
			}

			[Test][Retry(2)]
			public void Can_convert_L092S1_csv_file_format_20200116()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L092S1";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L092S1", "1/20/2020", clientDataFileName:"L092S1_OTHFILE.20200116.CSV", fileSuffix:"20200116");
			}

			[Test][Retry(2)]
			public void Can_convert_L092S2_flat_file_format()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L092S2";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L092S2", "11/15/2018", fileSuffix:"flat");
			}

			[Test][Retry(2)]
			public void Can_convert_L092S2_csv_file_format()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L092S2";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L092S2", "09/04/2019", maxTaxYearWanted:"2018", clientDataFileName:"MVBFILE.CSV");
			}

			[Test][Retry(2)]
			public void Can_convert_L092S2_csv_file_format_20200324()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L092S2";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L092S2", "03/24/2020", clientDataFileName:"MVBFILE.20200324.CSV", fileSuffix:"20200324");
			}

            [Test][Retry(2)]
            public void Given_IgnoreClientBankruptcyCodes_is_true__should_ignore_client_bankruptcy_info()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L092S2";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = true;
                mediator.SaveToSqlServer(jurisdiction);
                Convert("L092S2", "03/24/2020", clientDataFileName: "MVBFILE.20200324.CSV", fileSuffix: "ignore_bankruptcy_codes");
            }

        }
    }
}