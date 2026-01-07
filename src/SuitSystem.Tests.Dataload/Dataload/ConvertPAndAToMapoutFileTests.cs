using System.Collections.Generic;
using System.IO;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.RavenDataUpdaters;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Tests.Core.Common.Dataload;

namespace SuitSystem.Tests.Dataload.Dataload
{
	[UsedImplicitly]
	public class ConvertPAndAToMapoutFileTests
	{
		[TestFixture]
		[UsedImplicitly]
		public class PAndAToMapoutFileTests : DataloadTestBase
		{
			private string _dataDir;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "PAndA");
				InjectCodesAndStringMatchesIntoRavenDb();
				FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
			}

			private static void InjectCodesAndStringMatchesIntoRavenDb()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0014_AddPAndACodes>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0018_Add_Wilbarger_PAndACodes>().Update();
			}

			private void Convert(string jurisdictionCode, string ownerFileName, string taxRecordFileName, string codeFileName, string dataloadFileDate, string maxTaxYearWanted = "2019", [CanBeNull] string fileSuffix=null)
			{
				var dataDir = Path.Combine(_dataDir, jurisdictionCode);
				var zipFile = jurisdictionCode+".7z";
				var dataloadDirectory = IoCUtility.GetInstance<IMediator>().Send(new GetDataloadDirectory.Request()).Result;
				var ownerFile = FileTestTools.LoadClientDataIntoMemory(dataDir, ownerFileName, zipFile, dataloadDirectory);
				var taxRecordFile = FileTestTools.LoadClientDataIntoMemory(dataDir, taxRecordFileName, zipFile, dataloadDirectory);
				var codeFile = FileTestTools.LoadClientDataIntoMemory(dataDir, codeFileName, zipFile, dataloadDirectory);

				FileType.PAndAParcelOwnership.IsMatch(ownerFile).ShouldBeTrue();
				FileType.PAndATaxRecords.IsMatch(taxRecordFile).ShouldBeTrue();
				FileType.PAndAOwnershipCollectionCodes.IsMatch(codeFile).ShouldBeTrue();

				var convertedClientFileInfo = IoCUtility.GetInstance<IMediator>().Send(new ConvertPAndAToMapoutFile.Request(jurisdictionCode, dataloadFileDate, ownerFile, maxTaxYearWanted)).Result;

				DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

				var expectedFileName = "mapout_" + jurisdictionCode + ".expected"+ (fileSuffix is null ? "" : "." + fileSuffix) + ".txt";
				var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);

				DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
			}


			[Test][Retry(2)]
			public void Can_convert_L067AD()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L067AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L067AD", "EASTLAND CO APPRAISAL DISTRICT_AttorneyExport_ParcelOwnership_11.47__03.04.2019", "EASTLAND CO APPRAISAL DISTRICT_AttorneyExport_Tax_11.47__03.04.2019", "EASTLAND CO APPRAISAL DISTRICT_AttorneyExport_OwnershipCollectionCodes_11.47__03.04.2019", "3/4/2019");
			}

			[Test][Retry(2)]
			public void Can_convert_L067S3()
			{
				var config = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<JurisdictionDataloadMappingCodes>(L067S3JsonConfiguration);
				var saveService = IoCUtility.GetInstance<IRavenDbSaveService>();
				saveService.Save(config);

				Convert("L067S3", "Gorman I.S.D_AttorneyExport_ParcelOwnership_10.58__04.16.2021", "Gorman I.S.D_AttorneyExport_Tax_10.58__04.16.2021", "Gorman I.S.D_AttorneyExport_OwnershipCollectionCodes_10.58__04.16.2021", "4/16/2021");
			}

			[Test][Retry(2)]
			public void Can_convert_L118()
			{
				Convert("L118", "IRION COUNTY TAX OFFICE_AttorneyExport_ParcelOwnership_08.54__05.10.2019", "IRION COUNTY TAX OFFICE_AttorneyExport_Tax_08.54__05.10.2019", "IRION COUNTY TAX OFFICE_AttorneyExport_OwnershipCollectionCodes_08.54__05.10.2019", "5/10/2019");
			}

			[Test][Retry(2)]
			public void Can_convert_L141AD_AddDelinquentStatementSentDate_subtype()
			{
				var config = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<JurisdictionDataloadMappingCodes>(L141ADJsonConfiguration);
				var saveService = IoCUtility.GetInstance<IRavenDbSaveService>();
				saveService.Save(config);

				Convert("L141AD", "Lampasas Central Appr District_AttorneyExport_ParcelOwnership_08.37__07.11.2022", "Lampasas Central Appr District_AttorneyExport_Tax_08.37__07.11.2022", "Lampasas Central Appr District_AttorneyExport_OwnershipCollectionCodes_08.37__07.11.2022", "7/11/2022");
			}

			[Test][Retry(2)]
			public void Can_convert_L145()
			{
				var config = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<JurisdictionDataloadMappingCodes>(L145JsonConfiguration);
				var saveService = IoCUtility.GetInstance<IRavenDbSaveService>();
				saveService.Save(config);
                const string jurisdictionCode = "L145";
                var mediator = IoCUtility.GetInstance<IMediator>();
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                foreach (var subjurisdiction in jurisdiction.Subjurisdictions)
                {
                    subjurisdiction.Fee3311Enabled = false;
                    mediator.SaveToSqlServer(subjurisdiction);
                }
                Convert(jurisdictionCode, "Leon County Tax Office_AttorneyExport_ParcelOwnership_08.37__03.09.2020", "Leon County Tax Office_AttorneyExport_Tax_08.37__03.09.2020", "Leon County Tax Office_AttorneyExport_OwnershipCollectionCodes_08.37__03.09.2020", "3/9/2020");
			}

            [Test][Retry(2)]
            [Ignore("due to some jurisdiction/subjurisdiction setting")]
            public void Can_convert_L145C4()
			{
				var config = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<JurisdictionDataloadMappingCodes>(L145C4JsonConfiguration);
				var saveService = IoCUtility.GetInstance<IRavenDbSaveService>();
				saveService.Save(config);
				Convert("L145C4", "CITY OF CENTERVILLE_AttorneyExport_ParcelOwnership_09.03__03.13.2020", "CITY OF CENTERVILLE_AttorneyExport_Tax_09.03__03.13.2020", "CITY OF CENTERVILLE_AttorneyExport_OwnershipCollectionCodes_09.03__03.13.2020", "3/13/2020");
            }
            [Test][Retry(2)]
            public void Can_convert_L153AD_IncreaseUserCodeLengthTo10()
            {
                var config = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<JurisdictionDataloadMappingCodes>(L153ADJsonConfiguration);
                var saveService = IoCUtility.GetInstance<IRavenDbSaveService>();
                saveService.Save(config);

                Convert("L153AD", "LYNN COUNTY APPRAISAL DIST_AttorneyExport_ParcelOwnership_07.49__11.10.2022", "LYNN COUNTY APPRAISAL DIST_AttorneyExport_Tax_07.49__11.10.2022", "LYNN COUNTY APPRAISAL DIST_AttorneyExport_OwnershipCollectionCodes_07.49__11.10.2022", "11/10/2022");
            }

            [Test][Retry(2)]
			public void Can_convert_L157AD()
			{
				Convert("L157AD", "MASON CENTRAL APPRAISAL DIST_AttorneyExport_ParcelOwnership_08.23__04.08.2019", "MASON CENTRAL APPRAISAL DIST_AttorneyExport_Tax_08.23__04.08.2019", "MASON CENTRAL APPRAISAL DIST_AttorneyExport_OwnershipCollectionCodes_08.23__04.08.2019", "4/8/2019");
			}

			[Test][Retry(2)]
			public void Can_convert_L244()
			{
				Convert("L244", "WILBARGER COUNTY_AttorneyExport_ParcelOwnership_08.44__06.17.2019", "WILBARGER COUNTY_AttorneyExport_Tax_08.44__06.17.2019", "WILBARGER COUNTY_AttorneyExport_OwnershipCollectionCodes_08.44__06.17.2019", "6/17/2019");
			}

			[Test][Retry(2)]
			public void Can_convert_L244_split()
			{
				Convert("L244", "WILBARGER COUNTY_AttorneyExport_ParcelOwnership_13.13__07.16.2019", "WILBARGER COUNTY_AttorneyExport_Tax_13.13__07.16.2019", "WILBARGER COUNTY_AttorneyExport_OwnershipCollectionCodes_13.13__07.16.2019", "7/16/2019", fileSuffix:"split");
			}

            [Test][Retry(2)]
            public void Given_IgnoreClientBankruptcyCodes_is_true__should_ignore_client_bankruptcy_info()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L244";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = true;
                mediator.SaveToSqlServer(jurisdiction);

                Convert("L244", "WILBARGER COUNTY_AttorneyExport_ParcelOwnership_13.13__07.16.2019", "WILBARGER COUNTY_AttorneyExport_Tax_13.13__07.16.2019", "WILBARGER COUNTY_AttorneyExport_OwnershipCollectionCodes_13.13__07.16.2019", "7/16/2019", fileSuffix: "ignore_bankruptcy_codes");
            }

        }

        private const string L153ADJsonConfiguration = @"{
    ""SubjurisdictionMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""000"",
            ""TheirCode"": ""01"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""RD"",
            ""TheirCode"": ""01R"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""101"",
            ""TheirCode"": ""10"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""102"",
            ""TheirCode"": ""11"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": null,
            ""OurCode"": ""102"",
            ""TheirCode"": ""11D"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""103"",
            ""TheirCode"": ""12"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""104"",
            ""TheirCode"": ""13"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""905"",
            ""TheirCode"": ""30"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""NIS"",
            ""TheirCode"": ""30IS"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""903"",
            ""TheirCode"": ""31"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""OIS"",
            ""TheirCode"": ""31IS"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""904"",
            ""TheirCode"": ""32"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""TIS"",
            ""TheirCode"": ""32IS"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""907"",
            ""TheirCode"": ""33"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""WIS"",
            ""TheirCode"": ""33IS"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": null,
            ""OurCode"": ""CED"",
            ""TheirCode"": ""49"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": null,
            ""OurCode"": ""CED"",
            ""TheirCode"": ""50"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": null,
            ""OurCode"": ""CED"",
            ""TheirCode"": ""51"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""HPW"",
            ""TheirCode"": ""60"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""201"",
            ""TheirCode"": ""65"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""PPP"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""HoldMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-07-02T00:00:00.0000000"",
            ""OurCode"": null,
            ""TheirCode"": ""B"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""SPH"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""SPN"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        }
    ],
    ""CommentMappingCodes"": [],
    ""PropertyTypeMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""O"",
            ""TheirCode"": ""M"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""P"",
            ""TheirCode"": ""P"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": ""2022-11-10T12:52:05.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""R"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""JurisdictionKey"": ""L153AD"",
    ""BankruptcyMappingCodes"": [],
    ""PaidIndicatorCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""B"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": null,
            ""OurCode"": ""H"",
            ""TheirCode"": ""H"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""O"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""SPH"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L153AD"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""SPN"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        }
    ],
    ""CancelIndicatorCodes"": [],
    ""CauseMappingCodes"": [],
    ""CommentCodePreCheckReplaceRegex"": null,
    ""HoldCodePrePreCheckReplaceRegex"": null,
    ""@metadata"": {
        ""@collection"": ""JurisdictionDataloadMappingCodes"",
        ""Raven-Clr-Type"": ""SuitSystem.Core.Common.Dataload.JurisdictionDataloadMappingCodes, SuitSystem.Core""
    }
}";

		private const string L141ADJsonConfiguration = @"{
    ""SubjurisdictionMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-02-11T00:00:00.0000000"",
            ""OurCode"": ""CED"",
            ""TheirCode"": ""CED"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""103"",
            ""TheirCode"": ""CKE"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""101"",
            ""TheirCode"": ""CLA"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""102"",
            ""TheirCode"": ""CLO"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""000"",
            ""TheirCode"": ""LAM"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2021-03-15T00:00:00.0000000"",
            ""OurCode"": ""LTR"",
            ""TheirCode"": ""LTR"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""PPP"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""R&B"",
            ""TheirCode"": ""R&B"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""901"",
            ""TheirCode"": ""SLA"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""901"",
            ""TheirCode"": ""SLAIS"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""902"",
            ""TheirCode"": ""SLO"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""902"",
            ""TheirCode"": ""SLOIS"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""HoldMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2020-08-14T00:00:00.0000000"",
            ""OurCode"": null,
            ""TheirCode"": ""AR"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2020-07-16T00:00:00.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""SPH"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2020-09-15T00:00:00.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""SPN"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        }
    ],
    ""CommentMappingCodes"": [],
    ""PropertyTypeMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""O"",
            ""TheirCode"": ""M"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""P"",
            ""TheirCode"": ""P"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": ""2022-06-13T00:00:00.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""R"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""JurisdictionKey"": ""L141AD"",
    ""BankruptcyMappingCodes"": [],
    ""PaidIndicatorCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""B"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""D"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": null,
            ""OurCode"": ""H"",
            ""TheirCode"": ""H"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""O"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""V2"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""V3"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""V4"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L141AD"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""V1"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""CancelIndicatorCodes"": [],
    ""CauseMappingCodes"": [],
    ""CommentCodePreCheckReplaceRegex"": null,
    ""HoldCodePrePreCheckReplaceRegex"": null,
    ""@metadata"": {
        ""@collection"": ""JurisdictionDataloadMappingCodes"",
        ""Raven-Clr-Type"": ""SuitSystem.Core.Common.Dataload.JurisdictionDataloadMappingCodes, SuitSystem.Core""
    }
}";

		private const string L145C4JsonConfiguration = @"{
    ""SubjurisdictionMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": ""2020-03-13T00:00:00.0000000"",
            ""OurCode"": ""102"",
            ""TheirCode"": ""11"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": ""2020-03-13T00:00:00.0000000"",
            ""OurCode"": ""FEE"",
            ""TheirCode"": ""CERT"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": ""2020-03-13T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""PPP"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""HoldMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": null,
            ""OurCode"": ""R"",
            ""TheirCode"": ""SPH"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": null,
            ""OurCode"": ""R"",
            ""TheirCode"": ""SPN"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        }
    ],
    ""CommentMappingCodes"": [],
    ""PropertyTypeMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": null,
            ""OurCode"": ""O"",
            ""TheirCode"": ""M"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": ""2020-03-13T00:00:00.0000000"",
            ""OurCode"": ""P"",
            ""TheirCode"": ""P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": ""2020-03-13T00:00:00.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""R"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""JurisdictionKey"": ""L145C4"",
    ""BankruptcyMappingCodes"": [],
    ""PaidIndicatorCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""SPH"",
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""SPN"",
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": null,
            ""OurCode"": ""H"",
            ""TheirCode"": ""H"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""B"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""D"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145C4"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""O"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        }
    ],
    ""CancelIndicatorCodes"": [],
    ""CauseMappingCodes"": [],
    ""CommentCodePreCheckReplaceRegex"": null,
    ""HoldCodePrePreCheckReplaceRegex"": null
}";
		private const string L067S3JsonConfiguration = @"{
    ""SubjurisdictionMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": ""2021-04-16T00:00:00.0000000"",
            ""OurCode"": ""904"",
            ""TheirCode"": ""33"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": ""2021-04-16T00:00:00.0000000"",
            ""OurCode"": ""GIS"",
            ""TheirCode"": ""33IS"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": ""2021-04-16T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""PPP"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": ""904"",
            ""TheirCode"": ""CMNCH"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""HoldMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""B1"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""B2"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""B3"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""B4"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": ""2021-04-16T00:00:00.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""SPH"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": ""R"",
            ""TheirCode"": ""SPN"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""D1"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""D2"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""D3"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""D4"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""O1"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""O2"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": ""2021-04-16T00:00:00.0000000"",
            ""OurCode"": null,
            ""TheirCode"": ""O3"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": ""2021-04-16T00:00:00.0000000"",
            ""OurCode"": null,
            ""TheirCode"": ""O4"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        }
    ],
    ""CommentMappingCodes"": [],
    ""PropertyTypeMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": ""2021-04-16T00:00:00.0000000"",
            ""OurCode"": ""O"",
            ""TheirCode"": ""M"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": ""2021-04-16T00:00:00.0000000"",
            ""OurCode"": ""P"",
            ""TheirCode"": ""P"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": ""2021-04-16T00:00:00.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""R"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""JurisdictionKey"": ""L067S3"",
    ""BankruptcyMappingCodes"": [],
    ""PaidIndicatorCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""B"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""D"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""O"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": ""H"",
            ""TheirCode"": ""H"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""SPH"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""SPN"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L067S3"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""V"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        }
    ],
    ""CancelIndicatorCodes"": [],
    ""CauseMappingCodes"": [],
    ""CommentCodePreCheckReplaceRegex"": null,
    ""HoldCodePrePreCheckReplaceRegex"": null
}
";

		private const string L145JsonConfiguration = @"{
    ""SubjurisdictionMappingCodes"": [
        {
            ""Comment"": ""County"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""000"",
            ""TheirCode"": ""01"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Late Rendition Penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""01P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Buffalo"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""101"",
            ""TheirCode"": ""10"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Buffalo, I&S"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""101"",
            ""TheirCode"": ""10IS"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Buffalo I&S late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""10ISP"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Buffalo late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""10P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Jewett"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""104"",
            ""TheirCode"": ""12"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Jewett I&S"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""104"",
            ""TheirCode"": ""12IS"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Jewett I&S late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""12ISP"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Jewett late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""12P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Normangee"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""103"",
            ""TheirCode"": ""13"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Normangee late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""13P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Marquez/do not represent"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""106"",
            ""TheirCode"": ""14"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Marquez late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BP2"",
            ""TheirCode"": ""14P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Oakwood"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""107"",
            ""TheirCode"": ""15"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Oakwood late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""15P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Buffalo ISD"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""901"",
            ""TheirCode"": ""30"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Buffalo ISD I&S"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""901"",
            ""TheirCode"": ""30IS"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Buffalo ISD I&S late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""30ISP"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Buffalo ISD late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""30P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Centerville ISD"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""902"",
            ""TheirCode"": ""31"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Centerville ISD I & S"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""902"",
            ""TheirCode"": ""31IS"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Centerville ISD I&S late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""31ISP"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Centerville ISD late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""31P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Normangee ISD/do not represent"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""906"",
            ""TheirCode"": ""33"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Normangee ISD I&S - do not represent"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""906"",
            ""TheirCode"": ""33IS"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Normangee I&S late rendition penalty (do not represent)"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BP2"",
            ""TheirCode"": ""33ISP"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Normangee ISD late rendition penalty (do not represent)"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BP2"",
            ""TheirCode"": ""33P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Oakwood ISD"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""907"",
            ""TheirCode"": ""34"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""CED (Oakwood ISD)"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": ""CED"",
            ""TheirCode"": ""34CED"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Oakwood ISD I&S"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""907"",
            ""TheirCode"": ""34IS"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Oakwood ISD I&S late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""34ISP"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Oakwood ISD late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""34P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Buffalo/Lone Star ISD"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""9LS"",
            ""TheirCode"": ""36"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Buffalo/Lone Star ISD I&S"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""9LS"",
            ""TheirCode"": ""36IS"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Buffalo/Lone Star ISD I&S late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""36ISP"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Buffalo/Lone Star ISD late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""36P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""CED (Centerville ISD)"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": ""CE2"",
            ""TheirCode"": ""49"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""SE Leon County ESD#1"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""ED1"",
            ""TheirCode"": ""60"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""SE Leon CO ESD1 late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""60P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Emergency District #2"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""ED2"",
            ""TheirCode"": ""62"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Emergency District #3 late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""64P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Emergency District #2 late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""62P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Emergency District #3"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""ED3"",
            ""TheirCode"": ""64"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Emergency District #4"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""ED4"",
            ""TheirCode"": ""66"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Emergency District #4 late rendition penalty"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""66P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""CED (Normangee ISD - do not represent)"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": ""CEN"",
            ""TheirCode"": ""70"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Abstract Fees"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""ABS"",
            ""TheirCode"": ""ABST"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""FEE"",
            ""TheirCode"": ""ADFEE"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""FEE"",
            ""TheirCode"": ""BEER"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""FEE"",
            ""TheirCode"": ""CERT"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Linebarger Fees - drop"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""LIN"",
            ""TheirCode"": ""LINEB"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""FEE"",
            ""TheirCode"": ""MHES"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""FEE"",
            ""TheirCode"": ""NSF"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""unidentified late rendition penalty (old years)"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""BPP"",
            ""TheirCode"": ""PPP"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""FEE"",
            ""TheirCode"": ""PUB"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Road District"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": ""RD"",
            ""TheirCode"": ""ROAD DT"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Unidentified school (old years)"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": ""ISD"",
            ""TheirCode"": ""SCHOOL"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""State of Texas"",
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": ""SOT"",
            ""TheirCode"": ""STATE"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""HoldMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""SPH"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""SPN"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": null,
            ""TheirCode"": ""B"",
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": null,
            ""TheirCode"": ""D"",
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": null,
            ""TheirCode"": ""O"",
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        }
    ],
    ""CommentMappingCodes"": [],
    ""PropertyTypeMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""O"",
            ""TheirCode"": ""M"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""P"",
            ""TheirCode"": ""P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": ""2020-03-09T00:00:00.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""R"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""JurisdictionKey"": ""L145"",
    ""BankruptcyMappingCodes"": [],
    ""PaidIndicatorCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""B"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""D"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": ""H"",
            ""TheirCode"": ""H"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""O"",
            ""Ignore"": false,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""SPH"",
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L145"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""SPN"",
            ""Ignore"": true,
            ""MatchType"": ""starts.with""
        }
    ],
    ""CancelIndicatorCodes"": [],
    ""CauseMappingCodes"": [],
    ""CommentCodePreCheckReplaceRegex"": null,
    ""HoldCodePrePreCheckReplaceRegex"": null
}";

		[TestFixture]
		public class When_asked_to_MatchAccountNumberToRavenDbDefaultToNoSuffix
		{
			[Test][Retry(2)]
			public void Given_account_number_without_sequence_id_in_ravendb_and_owner_matches_but_owner_name_2_does_not_match__Should_return_account_number()
			{
				const string recAccountNumber = "1545";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = "LANGE JOYCE ET AL",
							OwnerName2 = "JOYCE LANGE",
							OwnerAddress = new Address { Street = "PO BOX 294632" },
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);
					
				var accumailedAddressLookup = new Dictionary<string, Address>();
				
				const string sequenceId = "2";
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceId, "LANGE JOYCE ET AL", "BRENDA BROWN", new Address{Street = "PO BOX 294632"}, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_without_sequence_id_in_ravendb_and_raven_names_are_empty_and_care_of_and_file_names_are__BLANK_NAME_FIELD_and_care_of__Should_return_account_number()
			{
				const string recAccountNumber = "9000246";
				const string sequenceId = "2";
				const string ownerName = "BLANK NAME FIELD";
				const string ownerName2 = "% DOW CHEMICAL";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = "",
							OwnerName2 = ownerName2,
							OwnerAddress = new Address{Street = "123 Main St"}
						}
					}
					.SelectMany(x=>new[]{new {Key = recAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address{Street = "123 Main St"}, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_without_sequence_id_in_ravendb_and_raven_names_are_part1_and_part2_and_file_name_is__part1_part2_and_empty__Should_return_account_number()
			{
				const string recAccountNumber = "9000246";
				const string sequenceId = "2";
				const string ownerName = "BALDWIN RICHARD P & PAMELA J";
				const string ownerName2 = null;
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = "BALDWIN RICHARD P",
							OwnerName2 = "& PAMELA J",
							OwnerAddress = new Address{Street = "123 Main St"}
						}
					}
					.SelectMany(x=>new[]{new {Key = recAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address{Street = "123 Main St"}, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_in_ravendb_and_owner_matches__Should_return_account_number_plus_sequence_id()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);
				var ravenStyleRecAccountNumberWithSequenceId = ravenStyleRecAccountNumber + sequenceId;

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber + sequenceId,
							OwnerName = ownerName,
							OwnerName2 = ownerName2,
							OwnerAddress = new Address{Street = "123 Main St"}
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumberWithSequenceId,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address{Street = "Po Box 6"}, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber + sequenceId);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumberWithSequenceId).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_in_ravendb_and_owner_does_NOT_match__Should_return_account_number_plus_sequence_id()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);
				var ravenStyleRecAccountNumberWithSequenceId = ravenStyleRecAccountNumber + sequenceId;

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber + sequenceId,
							OwnerName = ownerName,
							OwnerName2 = ownerName2,
							OwnerAddress = new Address
							{
								Street = "700 Jeffrey Way",
								City = "Round Rock",
								State = "TX",
								ZipCode = "78664",
							},
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumberWithSequenceId,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address(), ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber + sequenceId);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumberWithSequenceId).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_NOT_in_ravendb_and_account_number_without_sequence_id_NOT_in_ravendb__Should_return_account_number()
			{
				const string recAccountNumber = "A";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenAccountLookup = new Dictionary<string, ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner>();
				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address(), ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(result).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_NOT_in_ravendb_but_account_number_without_sequence_id_in_ravendb_and_owner_does_NOT_match__Should_return_account_number_plus_sequence_id()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);
				var ravenStyleRecAccountNumberWithSequenceId = ravenStyleRecAccountNumber + sequenceId;

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = "Mary",
							OwnerName2 = ownerName2,
							OwnerAddress = new Address
							{
								Street = "700 Jeffrey Way",
								City = "Round Rock",
								State = "TX",
								ZipCode = "78664",
							},
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address(), ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber+sequenceId);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumberWithSequenceId).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_NOT_in_ravendb_but_account_number_without_sequence_id_in_ravendb_and_owner_matches_and_addresses_are_empty__Should_return_account_number()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike *";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = "Mike",
							OwnerName2 = ownerName2,
							OwnerAddress = new Address()
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address(), ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_NOT_in_ravendb_but_account_number_without_sequence_id_in_ravendb_and_owner_matches_and_address_matches__Should_return_account_number()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = ownerName,
							OwnerName2 = ownerName2,
							OwnerAddress = new Address{Street = "123 Main St"}
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address{Street = "123 Main St"}, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_NOT_in_ravendb_but_account_number_without_sequence_id_in_ravendb_and_owner_matches_and_addresses_do_not_match__Should_return_account_number()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = ownerName,
							OwnerName2 = ownerName2,
							OwnerAddress = new Address{Street = "Po Box 6"}
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address{Street = "123 Main St"}, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}
		}


		[TestFixture]
		public class When_asked_to_MatchAccountNumberToRavenDbDefaultToAddSuffix
		{
			[Test][Retry(2)]
			public void Given_account_number_without_sequence_id_in_ravendb_and_owner_matches_but_owner_name_2_does_not_match__Should_return_account_number()
			{
				const string recAccountNumber = "1545";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = "LANGE JOYCE ET AL",
							OwnerName2 = "JOYCE LANGE",
							OwnerAddress = new Address { Street = "PO BOX 294632" },
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);
					
				var accumailedAddressLookup = new Dictionary<string, Address>();
				
				const string sequenceId = "2";
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToAddSuffix(recAccountNumber, sequenceId, "LANGE JOYCE ET AL", "BRENDA BROWN", new Address{Street = "PO BOX 294632"}, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_without_sequence_id_in_ravendb_and_raven_names_are_empty_and_care_of_and_file_names_are__BLANK_NAME_FIELD_and_care_of__Should_return_account_number()
			{
				const string recAccountNumber = "9000246";
				const string sequenceId = "2";
				const string ownerName = "BLANK NAME FIELD";
				const string ownerName2 = "% DOW CHEMICAL";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = "",
							OwnerName2 = ownerName2,
							OwnerAddress = new Address{Street = "123 Main St"}
						}
					}
					.SelectMany(x=>new[]{new {Key = recAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToAddSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address{Street = "123 Main St"}, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_without_sequence_id_in_ravendb_and_raven_names_are_part1_and_part2_and_file_name_is__part1_part2_and_empty__Should_return_account_number()
			{
				const string recAccountNumber = "9000246";
				const string sequenceId = "2";
				const string ownerName = "BALDWIN RICHARD P & PAMELA J";
				const string ownerName2 = null;
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = "BALDWIN RICHARD P",
							OwnerName2 = "& PAMELA J",
							OwnerAddress = new Address{Street = "123 Main St"}
						}
					}
					.SelectMany(x=>new[]{new {Key = recAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToAddSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address{Street = "123 Main St"}, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_in_ravendb_and_owner_matches__Should_return_account_number_plus_sequence_id()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);
				var ravenStyleRecAccountNumberWithSequenceId = ravenStyleRecAccountNumber + sequenceId;

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber + sequenceId,
							OwnerName = ownerName,
							OwnerName2 = ownerName2,
							OwnerAddress = new Address{Street = "123 Main St"}
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumberWithSequenceId,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToAddSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address{Street = "Po Box 6"}, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber + sequenceId);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumberWithSequenceId).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_in_ravendb_and_owner_does_NOT_match__Should_return_account_number_plus_sequence_id()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);
				var ravenStyleRecAccountNumberWithSequenceId = ravenStyleRecAccountNumber + sequenceId;

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber + sequenceId,
							OwnerName = ownerName,
							OwnerName2 = ownerName2,
							OwnerAddress = new Address
							{
								Street = "700 Jeffrey Way",
								City = "Round Rock",
								State = "TX",
								ZipCode = "78664",
							},
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumberWithSequenceId,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToAddSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address(), ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber + sequenceId);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumberWithSequenceId).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_NOT_in_ravendb_and_account_number_without_sequence_id_NOT_in_ravendb__Should_return_account_number_plus_sequence_id()
			{
				const string recAccountNumber = "A";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);
				var ravenStyleRecAccountNumberWithSequenceId = ravenStyleRecAccountNumber + sequenceId;

				var ravenAccountLookup = new Dictionary<string, ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner>();
				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToAddSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address(), ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(ravenStyleRecAccountNumberWithSequenceId);
				ravenAccountLookup.ContainsKey(result).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_NOT_in_ravendb_but_account_number_without_sequence_id_in_ravendb_and_owner_does_NOT_match__Should_return_account_number_plus_sequence_id()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);
				var ravenStyleRecAccountNumberWithSequenceId = ravenStyleRecAccountNumber + sequenceId;

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = "Mary",
							OwnerName2 = ownerName2,
							OwnerAddress = new Address
							{
								Street = "700 Jeffrey Way",
								City = "Round Rock",
								State = "TX",
								ZipCode = "78664",
							},
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToAddSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address(), ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber+sequenceId);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumberWithSequenceId).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_NOT_in_ravendb_but_account_number_without_sequence_id_in_ravendb_and_owner_matches_and_addresses_are_empty__Should_return_account_number()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike *";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);

				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = "Mike",
							OwnerName2 = ownerName2,
							OwnerAddress = new Address()
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToAddSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, new Address(), ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_account_number_with_sequence_id_NOT_in_ravendb_but_account_number_without_sequence_id_in_ravendb_and_owner_matches_and_addresses_match__Should_return_account_number()
			{
				const string recAccountNumber = "A-1";
				const string sequenceId = "2";
				const string ownerName = "Mike";
				const string ownerName2 = "";
				var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);
				
				var ravenAccountLookup = new[]
					{
						new ConvertPAndAToMapoutFile.EnterprisePropertyAccountAndOwner
						{
							AccountNumber = recAccountNumber,
							OwnerName = ownerName,
							OwnerName2 = ownerName2,
							OwnerAddress = new Address
							{
								Street = "700 Jeffrey Way",
								City = "Round Rock",
								State = "TX",
								ZipCode = "78664",
							}
						}
					}
					.SelectMany(x=>new[]{new {Key = ravenStyleRecAccountNumber,Item = x}, new {x.Key, Item = x}})
					.ToDictionary(x => x.Key, x => x.Item);

				var ownerAddress = new Address
				{
					Street = "700 Jeffrey Way",
					City = "Round Rock",
					State = "TX",
					ZipCode = "78664",
				};

				var accumailedAddressLookup = new Dictionary<string, Address>();
				var result = ConvertPAndAToMapoutFile.MatchAccountNumberToRavenDbDefaultToAddSuffix(recAccountNumber, sequenceId, ownerName, ownerName2, ownerAddress, ravenAccountLookup, accumailedAddressLookup, new Notification());
				result.ShouldBeEqualTo(recAccountNumber);
				ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumber).ShouldBeTrue();
			}
		}
	}
}