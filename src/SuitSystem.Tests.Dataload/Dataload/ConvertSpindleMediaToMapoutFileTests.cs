using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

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
using SuitSystem.Tests.Core.Common.Dataload;

using Tests.Fakes;

namespace SuitSystem.Tests.Dataload.Dataload
{
	[UsedImplicitly]
	public class ConvertSpindleMediaToMapoutFileTests
	{
		[TestFixture]
		public class SpindleMediaToMapoutFileTests : DataloadTestBase
		{
			private string _dataDir;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "SpindleMedia");
				InjectCodesAndStringMatchesIntoRavenDb();
				FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
			}

			private static void InjectCodesAndStringMatchesIntoRavenDb()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0016_AddSpindleMediaCodes>().Update();
			}

			private ConvertedClientFileInfo Convert(string jurisdictionCode, string ownerFileName, string taxRecordFileName, string dataloadFileDate, string maxTaxYearWanted = "2019", [CanBeNull] string splitAccountsFileName = null, [CanBeNull] string fileSuffix = null)
			{
				var fileSystem = ((FileSystemServiceFake)IoCUtility.GetInstance<IFileSystemService>()).FileSystem;
				var toRemove = fileSystem.Where(x => x.Key.EndsWith(".DAT")).Select(x=>x.Key).ToArray();
				foreach (var item in toRemove)
				{
					fileSystem.Remove(item);
				}

				var dataDir = Path.Combine(_dataDir, jurisdictionCode);
				var zipFile = jurisdictionCode+".7z";
                var mediator = IoCUtility.GetInstance<IMediator>();
                var dataloadDirectory = mediator.Send(new GetDataloadDirectory.Request()).Result;
				var ownerFile = FileTestTools.LoadClientDataIntoMemory(dataDir, ownerFileName, zipFile, dataloadDirectory);
                FileType.SpindleMedia.IsMatch(ownerFile).ShouldBeTrue();
				var taxRecordFile = FileTestTools.LoadClientDataIntoMemory(dataDir, taxRecordFileName, zipFile, dataloadDirectory);
                FileType.SpindleMediaTaxRecords.IsMatch(taxRecordFile).ShouldBeTrue();
                string splitAccountsFilePath = null;
                if (!(splitAccountsFileName is null))
                {
                    splitAccountsFilePath = FileTestTools.LoadClientDataIntoMemory(dataDir, splitAccountsFileName, zipFile, dataloadDirectory);
                    FileType.SpindleMediaSplitAccountFile.IsMatch(splitAccountsFilePath).ShouldBeTrue();
                }

                var convertedClientFileInfo = mediator.Send(new ConvertSpindleMediaToMapoutFile.Request(jurisdictionCode, dataloadFileDate, ownerFile, maxTaxYearWanted, splitAccountsFilePath)).Result;

				DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

				var expectedFileName = "mapout_" + jurisdictionCode + ".expected"+ (fileSuffix is null ? "" : "." + fileSuffix) + ".txt";
				var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);

				DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
                return convertedClientFileInfo;

            }


			[Test][Retry(2)]
			public void Can_convert_L018()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L018";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L018", "AM050819.DAT", "AR050819.DAT", "5/8/2019");
			}

			[Test][Retry(2)]
			public void Can_convert_L043C3_with_mobile_home_data()
			{
				Convert("L043C3", "AM040822.DAT", "AR040822.DAT", "4/11/2022", fileSuffix:"mobilehome");
			}

			[Test][Retry(2)]
			public void Can_convert_L043C3()
			{
				Convert("L043C3", "AM040419.DAT", "AR040419.DAT", "4/11/2019");
			}

			[Test][Retry(2)]
			public void Can_convert_L043S3()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L043S3";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L043S3", "AM040419.DAT", "AR040419.DAT", "4/11/2019");
			}

			[Test][Retry(2)]
			public void Can_convert_L061()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var subjurisdictions = mediator.GetSubjurisdictionsInJurisdictionOrderedByContractSortName("L061");
				foreach (var subj in subjurisdictions)
				{
					if (!subj.Fee3311Enabled)
					{
						continue;
					}

					subj.Fee3311Enabled = false;
					mediator.SaveToSqlServer(subj);
                }
                const string jurisdictionCode = "L061";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L061", "AM052819.DAT", "AR052819.DAT", "5/28/2019");
			}

			[Test][Retry(2)]
			public void Can_convert_L061_where_an_account_is_in_revenue_file_but_not_in_owner_file()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var subjurisdictions = mediator.GetSubjurisdictionsInJurisdictionOrderedByContractSortName("L061");
				foreach (var subj in subjurisdictions)
				{
					if (!subj.Fee3311Enabled)
					{
						continue;
					}

					subj.Fee3311Enabled = false;
					mediator.SaveToSqlServer(subj);
                }
                const string jurisdictionCode = "L061";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L061", "L061_AM080222.DAT", "L061_AR080222.DAT", "5/28/2019", fileSuffix:"missing-owner");
			}
			[Test][Retry(2)]
			public void Can_convert_L061_where_account_file_contains_certain_invalid_characters()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var subjurisdictions = mediator.GetSubjurisdictionsInJurisdictionOrderedByContractSortName("L061");
				foreach (var subj in subjurisdictions)
				{
					if (!subj.Fee3311Enabled)
					{
						continue;
					}

					subj.Fee3311Enabled = false;
					mediator.SaveToSqlServer(subj);
                }
                const string jurisdictionCode = "L061";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L061", "L061_AM121322.DAT", "L061_AR121322.DAT", "12/13/2022", fileSuffix:"invalid-chars");
			}

			[Test][Retry(2)]
			public void Can_convert_L195AD_with_embedded_0x0a()
            {
                const string jurisdictionCode = "L195AD";

                var jurisdictionDataloadMappingCodes = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<JurisdictionDataloadMappingCodes>(L195ADJurisdictionDataloadMappingCodesJson);
                var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
                ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

                var mediator = IoCUtility.GetInstance<IMediator>();
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                var result = Convert("L195AD", "L195AD_AM100423.DAT", "L195AD_AR100423.DAT", "10/6/2023");
                result.Notification.IsValid.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Can_convert_L195AD_with_19000101_delinquency_dates()
            {
                const string jurisdictionCode = "L195AD";

                var jurisdictionDataloadMappingCodes = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<JurisdictionDataloadMappingCodes>(L195ADJurisdictionDataloadMappingCodesJson);
                var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
                ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

                var mediator = IoCUtility.GetInstance<IMediator>();
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                var result = Convert("L195AD", "L195AD_AM100923.DAT", "L195AD_AR100923.DAT", "10/6/2023", fileSuffix:"delinquency");
                result.Notification.IsValid.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Can_convert_L195AD_without_punctuation_collisions()
            {
                // if punctuation is ignored there are 3 account collisions, bugz: 166569
                const string jurisdictionCode = "L195AD";

                var jurisdictionDataloadMappingCodes = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<JurisdictionDataloadMappingCodes>(L195ADJurisdictionDataloadMappingCodesJson);
                var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
                ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

                var mediator = IoCUtility.GetInstance<IMediator>();
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                var result = Convert("L195AD", "L195_AM021024.DAT", "L195_AR021024.DAT", "2/10/2024", fileSuffix:"collision");
                result.Notification.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Can_convert_L195AD_with_split_accounts_file()
            {
                const string jurisdictionCode = "L195AD";

                var jurisdictionDataloadMappingCodes = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<JurisdictionDataloadMappingCodes>(L195ADJurisdictionDataloadMappingCodesJson);
                var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
                ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

                var mediator = IoCUtility.GetInstance<IMediator>();
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                var result = Convert("L195AD", "L195_AM040624.DAT", "L195_AR040624.DAT", "3/16/2024", splitAccountsFileName:"Split Account Export L195AD_20240415_165113.csv", fileSuffix:"splits");
                result.Notification.IsValid.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Can_convert_L220C2_Overlap_SubType()
			{
				var jurisdictionDataloadMappingCodes = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = false }.WithNamedConstantSupport().DeserializeFromString<JurisdictionDataloadMappingCodes>(L220C2JurisdictionDataloadMappingCodesJson);
				var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
				ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L220C2";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L220C2", "MVBMAS04.DAT", "MVBREC04.DAT", "4/25/2022", maxTaxYearWanted:"2022");
			}

			[Test][Retry(2)]
			public void Can_convert_L241()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L241";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L241", "AM051619.DAT", "AR051619.DAT", "5/16/2019");
            }

			[Test][Retry(2)]
			public void Can_convert_L241_with_UTF8_é_that_should_be_replaced_with_SPACE()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L241";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L241", "AM012724.DAT", "AR012724.DAT", "2/7/2024", fileSuffix:"replace_é");
            }

            [Test][Retry(2)]
            public void Given_IgnoreClientBankruptcyCodes_is_true__should_ignore_client_bankruptcy_info()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L241";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = true;
                mediator.SaveToSqlServer(jurisdiction);

                Convert("L241", "AM051619.DAT", "AR051619.DAT", "5/16/2019", fileSuffix:"ignore_bankruptcy_codes");
            }

            const string L195ADJurisdictionDataloadMappingCodesJson = @"{
    ""SubjurisdictionMappingCodes"": [
        {
            ""Comment"": ""Reeves County"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""000"",
            ""TheirCode"": ""001"",
            ""OurOtherCode"": ""01P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Pecos"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""102"",
            ""TheirCode"": ""003"",
            ""OurOtherCode"": ""10P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Toyah"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""103"",
            ""TheirCode"": ""004"",
            ""OurOtherCode"": ""11P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""City of Balmorhea"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""101"",
            ""TheirCode"": ""005"",
            ""OurOtherCode"": ""12P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Reeves County GWCD (new for 2016)"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""WD2"",
            ""TheirCode"": ""006"",
            ""OurOtherCode"": ""15P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Pecos-Barstow-Toyah ISD"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""901"",
            ""TheirCode"": ""009"",
            ""OurOtherCode"": ""30P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Balmorhea ISD"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""902"",
            ""TheirCode"": ""010"",
            ""OurOtherCode"": ""31P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Reeves County WCID #2"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""WD2"",
            ""TheirCode"": ""011"",
            ""OurOtherCode"": ""60P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Reeves County Hospital"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""RHD"",
            ""TheirCode"": ""012"",
            ""OurOtherCode"": ""15P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Corresponds to old coding for rollback accounts in transition.  Previously combined with County codes, so continued that practice after move to Spindlemedia."",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": null,
            ""OurCode"": ""000"",
            ""TheirCode"": ""002"",
            ""OurOtherCode"": ""01P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""ED1"",
            ""TheirCode"": ""007"",
            ""OurOtherCode"": ""20P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""ED2"",
            ""TheirCode"": ""008"",
            ""OurOtherCode"": ""25P"",
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""HoldMappingCodes"": [],
    ""CommentMappingCodes"": [],
    ""PropertyTypeMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""R"",
            ""TheirCode"": ""001"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""P"",
            ""TheirCode"": ""002"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""O"",
            ""TheirCode"": ""000"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Commercial"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-09-15T00:00:00.0000000"",
            ""OurCode"": ""P"",
            ""TheirCode"": ""008"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""O"",
            ""TheirCode"": ""003"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""This is VIT, if it becomes necessary to separate out."",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-09-15T00:00:00.0000000"",
            ""OurCode"": ""P"",
            ""TheirCode"": ""004"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": null,
            ""OurCode"": ""O"",
            ""TheirCode"": ""007"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": null,
            ""OurCode"": ""U"",
            ""TheirCode"": ""005"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": null,
            ""OurCode"": ""U"",
            ""TheirCode"": ""006"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Mobile homes"",
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": ""P"",
            ""TheirCode"": ""009"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""JurisdictionKey"": ""L195AD"",
    ""BankruptcyMappingCodes"": [],
    ""PaidIndicatorCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": ""2023-10-04T00:00:00.0000000"",
            ""OurCode"": null,
            ""TheirCode"": ""00"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""01"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L195AD"",
            ""LastUsed"": null,
            ""OurCode"": ""H"",
            ""TheirCode"": ""02"",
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
            const string L220C2JurisdictionDataloadMappingCodesJson = @"{
	""SubjurisdictionMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""136"",
            ""TheirCode"": ""032"",
            ""OurOtherCode"": ""BPP"",
            ""Ignore"": false,
            ""MatchType"": ""is""

		}
    ],
    ""HoldMappingCodes"": [],
    ""CommentMappingCodes"": [],
    ""PropertyTypeMappingCodes"": [
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""R"",
            ""TheirCode"": ""001"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""

		},
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""P"",
            ""TheirCode"": ""002"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""O"",
            ""TheirCode"": ""003"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""This is VIT if it becomes necessary to isolate."",
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""P"",
            ""TheirCode"": ""004"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": ""Commercial"",
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""P"",
            ""TheirCode"": ""008"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""H"",
            ""TheirCode"": ""009"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""U"",
            ""TheirCode"": ""005"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""U"",
            ""TheirCode"": ""006"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""U"",
            ""TheirCode"": ""007"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""JurisdictionKey"": ""L220C2"",
    ""BankruptcyMappingCodes"": [],
    ""PaidIndicatorCodes"": [
        {
            ""Comment"": ""Normal Levy"",
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": null,
            ""TheirCode"": ""00"",
            ""OurOtherCode"": null,
            ""Ignore"": true,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""Q"",
            ""TheirCode"": ""01"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        },
        {
            ""Comment"": null,
            ""JurisdictionKey"": ""L220C2"",
            ""LastUsed"": null,
            ""OurCode"": ""H"",
            ""TheirCode"": ""02"",
            ""OurOtherCode"": null,
            ""Ignore"": false,
            ""MatchType"": ""is""
        }
    ],
    ""CancelIndicatorCodes"": [],
    ""CauseMappingCodes"": [],
    ""CommentCodePreCheckReplaceRegex"": null,
    ""HoldCodePrePreCheckReplaceRegex"": null
    }
";

		}

        [TestFixture]
        public class When_asked_if_HasMultipleOwners
        {
            [Test][Retry(2)]
            [Ignore("manual")]
            public void Generate_scenarios()
            {
                var seen = new HashSet<string>();
                foreach (var hasPunct in new[] { true, false })
                {
                    foreach (var inRavenWithPunct in new[] { true, false })
                    {
                        foreach (var inRavenWithoutPunct in new[] { true, false })
                        {
                            foreach (var matchesRavenWithPunct in new[] { true, false })
                            {
                                foreach (var matchesRavenWithoutPunct in new[] { true, false })
                                {
                                    foreach (var seenInFile in new[] { true, false })
                                    {
                                        foreach (var matchesFile in new[] { true, false })
                                        {
                                            var label = "Given_file_account_number";
                                            if (hasPunct)
                                            {
                                                label += "_has_punctuation";
                                                if (seenInFile)
                                                {
                                                    label += "_and_seen_in_file";
                                                    if (matchesFile)
                                                    {
                                                        label += "_and_owner_matches";
                                                    }
                                                    else
                                                    {
                                                        // label += "and_owner_does_not_match_and";
                                                        continue; // can't happen b/c their file should be internally consistent
                                                    }
                                                }
                                                else
                                                {
                                                    label += "_and_not_seen_in_file";
                                                }
                                                if (inRavenWithPunct)
                                                {
                                                    label += "_and_exists_in_raven_with_punctuation";
                                                    if (matchesRavenWithPunct)
                                                    {
                                                        label += "_and_raven_owner_matches";
                                                        if (inRavenWithoutPunct)
                                                        {
                                                            label += "_and_exists_in_raven_without_punctuation";
                                                            if (matchesRavenWithoutPunct)
                                                            {
                                                                // have both in raven, picking one should get rid of the other
                                                                label += "_and_raven_owner_matches";
                                                                label += "__should_use_account_number_with_punctuation";
                                                            }
                                                            else
                                                            {
                                                                label += "_but_raven_owner_does_not_match";
                                                                label += "__should_use_account_number_with_punctuation";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            label += "_and_does_not_exist_in_raven_without_punctuation";
                                                            label += "__should_use_account_number_with_punctuation";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        label += "_but_raven_owner_does_not_match_match";
                                                        if (inRavenWithoutPunct)
                                                        {
                                                            label += "_and_exists_in_raven_without_punctuation";
                                                            if (matchesRavenWithoutPunct)
                                                            {
                                                                label += "_and_raven_owner_matches";
                                                                label += "__should_use_account_number_without_punctuation";
                                                            }
                                                            else
                                                            {
                                                                label += "_but_raven_owner_does_not_match__should_set_error";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            label += "_and_does_not_exist_in_raven_without_punctuation";
                                                            label += "__should_use_account_number_without_punctuation";
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    // has punct but not in raven with punct
                                                    label += "_and_does_not_exist_in_raven_with_punctuation";
                                                    if (inRavenWithoutPunct)
                                                    {
                                                        label += "_BUT_exists_in_raven_without_punctuation";
                                                        if (matchesRavenWithoutPunct)
                                                        {
                                                            label += "_and_raven_owner_matches__should_use_account_number_without_punctuation";
                                                        }
                                                        else
                                                        {
                                                            label += "_but_raven_owner_does_not_match__should_use_account_number_WITH_punctuation";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        // not in raven period
                                                        label += "_and_does_not_exist_in_raven_without_punctuation";
                                                        label += "__should_use_account_number_with_punctuation";
                                                    }
                                                }
                                            }
                                            else // does not have punct
                                            {
                                                label += "_does_not_have_punctuation";
                                                if (seenInFile)
                                                {
                                                    label += "_and_seen_in_file";
                                                    if (matchesFile)
                                                    {
                                                        label += "_and_owner_matches";
                                                    }
                                                    else
                                                    {
                                                        label += "_BUT_owner_does_not_match__should_set_error";
                                                        label += "(){}";
                                                        if (seen.Add(label))
                                                        {
                                                            Console.WriteLine(label);
                                                        }

                                                        continue;
                                                    }
                                                }
                                                else
                                                {
                                                    label += "_and_not_seen_in_file";
                                                }

                                                if (inRavenWithPunct)
                                                {
                                                    continue; // won't try to match these
                                                }

                                                // not in raven with punct that we know of
                                                if (inRavenWithoutPunct)
                                                {
                                                    label += "_and_exists_in_raven_without_punctuation";
                                                    if (matchesRavenWithoutPunct)
                                                    {
                                                        label += "_and_raven_owner_matches__should_use_account_number_without_punctuation";
                                                    }
                                                    else
                                                    {
                                                        label += "_but_raven_owner_does_not_match__should_set_error";
                                                    }
                                                }
                                                else
                                                {
                                                    // not in raven period
                                                    label += "_and_does_not_exist_in_raven_without_punctuation";
                                                    label += "__should_use_account_number_without_punctuation";
                                                }
                                            }

                                            label += "(){}";
                                            if (seen.Add(label))
                                            {
                                                Console.WriteLine(label);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            [Test][Retry(2)]
            public void Given_file_account_number_does_not_have_punctuation_and_not_seen_in_file_and_does_not_exist_in_raven_without_punctuation__should_use_account_number_without_punctuation()
            {
                const string fileAccountNumber = "ab";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = null;
                const string ravenAccountWithPunctuationOwnerKey = null;
                const string ravenAccountWithoutPunctuationOwnerKey = null;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_does_not_have_punctuation_and_not_seen_in_file_and_exists_in_raven_without_punctuation_and_raven_owner_matches__should_use_account_number_without_punctuation()
            {
                const string fileAccountNumber = "ab";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = null;
                const string ravenAccountWithPunctuationOwnerKey = null;
                const string ravenAccountWithoutPunctuationOwnerKey = fileOwnerKey;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_does_not_have_punctuation_and_seen_in_file_and_owner_matches_and_does_not_exist_in_raven_without_punctuation__should_use_account_number_without_punctuation()
            {
                const string fileAccountNumber = "ab";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = fileOwnerKey;
                const string ravenAccountWithPunctuationOwnerKey = null;
                const string ravenAccountWithoutPunctuationOwnerKey = null;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_does_not_have_punctuation_and_seen_in_file_and_owner_matches_and_exists_in_raven_without_punctuation_and_raven_owner_matches__should_use_account_number_without_punctuation()
            {
                const string fileAccountNumber = "ab";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = fileOwnerKey;
                const string ravenAccountWithPunctuationOwnerKey = null;
                const string ravenAccountWithoutPunctuationOwnerKey = fileOwnerKey;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_not_seen_in_file_and_does_not_exist_in_raven_with_punctuation_BUT_exists_in_raven_without_punctuation_and_raven_owner_matches__should_use_account_number_without_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = null;
                const string ravenAccountWithPunctuationOwnerKey = null;
                const string ravenAccountWithoutPunctuationOwnerKey = fileOwnerKey;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = "ab";

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_not_seen_in_file_and_does_not_exist_in_raven_with_punctuation_BUT_exists_in_raven_without_punctuation_but_raven_owner_does_not_match__should_use_account_number_WITH_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = null;
                const string ravenAccountWithPunctuationOwnerKey = null;
                const string ravenAccountWithoutPunctuationOwnerKey = fileOwnerKey + "X";

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_not_seen_in_file_and_does_not_exist_in_raven_with_punctuation_and_does_not_exist_in_raven_without_punctuation__should_use_account_number_with_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = null;
                const string ravenAccountWithPunctuationOwnerKey = null;
                const string ravenAccountWithoutPunctuationOwnerKey = null;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_not_seen_in_file_and_exists_in_raven_with_punctuation_and_raven_owner_matches_and_does_not_exist_in_raven_without_punctuation__should_use_account_number_with_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = null;
                const string ravenAccountWithPunctuationOwnerKey = fileOwnerKey;
                const string ravenAccountWithoutPunctuationOwnerKey = null;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_not_seen_in_file_and_exists_in_raven_with_punctuation_and_raven_owner_matches_and_exists_in_raven_without_punctuation_but_raven_owner_does_not_match__should_use_account_number_with_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = null;
                const string ravenAccountWithPunctuationOwnerKey = fileOwnerKey;
                const string ravenAccountWithoutPunctuationOwnerKey = fileOwnerKey + "X";

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_not_seen_in_file_and_exists_in_raven_with_punctuation_but_raven_owner_does_not_match_match_and_does_not_exist_in_raven_without_punctuation__should_use_account_number_WITHOUT_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = null;
                const string ravenAccountWithPunctuationOwnerKey = fileOwnerKey + "X";
                const string ravenAccountWithoutPunctuationOwnerKey = null;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = "ab";

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_not_seen_in_file_and_exists_in_raven_with_punctuation_but_raven_owner_does_not_match_match_and_exists_in_raven_without_punctuation_and_raven_owner_matches__should_use_account_number_without_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = null;
                const string ravenAccountWithPunctuationOwnerKey = fileOwnerKey + "X";
                const string ravenAccountWithoutPunctuationOwnerKey = fileOwnerKey;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = "ab";

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_seen_in_file_and_owner_matches_and_does_not_exist_in_raven_with_punctuation_BUT_exists_in_raven_without_punctuation_and_raven_owner_matches__should_use_account_number_without_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = fileOwnerKey;
                const string ravenAccountWithPunctuationOwnerKey = null;
                const string ravenAccountWithoutPunctuationOwnerKey = fileOwnerKey;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = "ab";

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_seen_in_file_and_owner_matches_and_does_not_exist_in_raven_with_punctuation_BUT_exists_in_raven_without_punctuation_but_raven_owner_does_not_match__should_use_account_number_WITH_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = fileOwnerKey;
                const string ravenAccountWithPunctuationOwnerKey = null;
                const string ravenAccountWithoutPunctuationOwnerKey = fileOwnerKey + "X";

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_seen_in_file_and_owner_matches_and_does_not_exist_in_raven_with_punctuation_and_does_not_exist_in_raven_without_punctuation__should_use_account_number_with_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = fileOwnerKey;
                const string ravenAccountWithPunctuationOwnerKey = null;
                const string ravenAccountWithoutPunctuationOwnerKey = null;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_seen_in_file_and_owner_matches_and_exists_in_raven_with_punctuation_and_raven_owner_matches_and_does_not_exist_in_raven_without_punctuation__should_use_account_number_with_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = fileOwnerKey;
                const string ravenAccountWithPunctuationOwnerKey = fileOwnerKey;
                const string ravenAccountWithoutPunctuationOwnerKey = null;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_seen_in_file_and_owner_matches_and_exists_in_raven_with_punctuation_and_raven_owner_matches_and_exists_in_raven_without_punctuation_but_raven_owner_does_not_match__should_use_account_number_with_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = fileOwnerKey;
                const string ravenAccountWithPunctuationOwnerKey = fileOwnerKey;
                const string ravenAccountWithoutPunctuationOwnerKey = fileOwnerKey + "X";

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = fileAccountNumber;

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_seen_in_file_and_owner_matches_and_exists_in_raven_with_punctuation_but_raven_owner_does_not_match_match_and_does_not_exist_in_raven_without_punctuation__should_use_account_number_without_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = fileOwnerKey;
                const string ravenAccountWithPunctuationOwnerKey = fileOwnerKey + "X";
                const string ravenAccountWithoutPunctuationOwnerKey = null;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = "ab";

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }

            [Test][Retry(2)]
            public void Given_file_account_number_has_punctuation_and_seen_in_file_and_owner_matches_and_exists_in_raven_with_punctuation_but_raven_owner_does_not_match_match_and_exists_in_raven_without_punctuation_and_raven_owner_matches__should_use_account_number_without_punctuation()
            {
                const string fileAccountNumber = "a-b";
                const string fileOwnerKey = "bob jones";

                const string seenOwnerKey = fileOwnerKey;
                const string ravenAccountWithPunctuationOwnerKey = fileOwnerKey + "X";
                const string ravenAccountWithoutPunctuationOwnerKey = fileOwnerKey;

                const bool expectHasMultipleOwners = false;
                const string expectedAccountNumber = "ab";

                Check(ravenAccountWithPunctuationOwnerKey, ravenAccountWithoutPunctuationOwnerKey, seenOwnerKey, fileAccountNumber, fileOwnerKey, expectHasMultipleOwners, expectedAccountNumber);
            }


            private static void Check([CanBeNull] string ravenAccountWithPunctuationOwnerKey, [CanBeNull] string ravenAccountWithoutPunctuationOwnerKey, [CanBeNull] string seenOwnerKey, string fileAccountNumber, string ownerKey, bool expectHasMultipleOwners, string expectedAccountNumber)
            {
                var rec = new MapoutFileRecord
                {
                    AccountNumber = fileAccountNumber
                };
                var accountNumberWithoutPunctuation = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(rec.AccountNumber);
                var ravenAccountNumberToOwnerLookup = new Dictionary<string, string>();
                if (!(ravenAccountWithPunctuationOwnerKey is null))
                {
                    ravenAccountNumberToOwnerLookup[fileAccountNumber] = ravenAccountWithPunctuationOwnerKey;
                }

                if (!(ravenAccountWithoutPunctuationOwnerKey is null))
                {
                    ravenAccountNumberToOwnerLookup[accountNumberWithoutPunctuation] = ravenAccountWithoutPunctuationOwnerKey;
                }
                var fileAccountNumberToOwnerLookup = new Dictionary<string, string>();
                if (!(seenOwnerKey is null))
                {
                    fileAccountNumberToOwnerLookup.Add(fileAccountNumber.ToUpper(), seenOwnerKey);
                }
                var errors = new List<DataloadErrorMessage>();
                var convertedClientFileInfo = new ConvertedClientFileInfo();
                var result = ConvertSpindleMediaToMapoutFile.HasMultipleOwners(rec, ravenAccountNumberToOwnerLookup, ownerKey, fileAccountNumberToOwnerLookup, errors, fileAccountNumber, convertedClientFileInfo, accountNumberWithoutPunctuation);
                result.ShouldBeEqualTo(expectHasMultipleOwners);
                if (expectHasMultipleOwners)
                {
                    convertedClientFileInfo.Notification.HasErrors.ShouldBeTrue();
                }
                else
                {
                    rec.AccountNumber.ShouldBeEqualTo(expectedAccountNumber);
                }
            }
        }

    }
}