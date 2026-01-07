using System.Collections.Generic;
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
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.RavenDataUpdaters;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Tests.Core.Common.Dataload;

using StringMatchType = SuitSystem.Core.Common.Dataload.StringMatchType;

namespace SuitSystem.Tests.Dataload.Dataload
{
	[UsedImplicitly]
	public class ConvertAct1ToMapoutFileTests
	{
		[TestFixture]
		public class Act1ToMapoutFileTests : DataloadTestBase
		{
			private string _dataDir;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "Act1");
				InjectCodesAndStringMatchesIntoRavenDb();
				FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
			}

			private static void InjectCodesAndStringMatchesIntoRavenDb()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0012_AddAct1Codes>().Update();
			}

			private void Convert(string jurisdictionCode, string ownerFileName, string taxRecordFileName, string dataloadFileDate, string maxTaxYearWanted = "2019", [CanBeNull] string fileSuffix=null)
			{
				var dataDir = Path.Combine(_dataDir, jurisdictionCode);
				var zipFile = jurisdictionCode+".7z";
				var dataloadDirectory = IoCUtility.GetInstance<IMediator>().Send(new GetDataloadDirectory.Request()).Result;
				var ownerFile = FileTestTools.LoadClientDataIntoMemory(dataDir, ownerFileName, zipFile, dataloadDirectory);
				var _ = FileTestTools.LoadClientDataIntoMemory(dataDir, taxRecordFileName, zipFile, dataloadDirectory);

				FileType.Act1.IsMatch(ownerFile).ShouldBeTrue();
				FileType.Act1TaxRecords.IsMatch(_).ShouldBeTrue();

				var convertedClientFileInfo = IoCUtility.GetInstance<IMediator>().Send(new ConvertAct1ToMapoutFile.Request(jurisdictionCode, dataloadFileDate, ownerFile, maxTaxYearWanted)).Result;

				DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

				var expectedFileName = "mapout_" + jurisdictionCode + ".expected"+ (fileSuffix is null ? "" : "." + fileSuffix) + ".txt";
				var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);

				DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
			}


			[Test][Retry(2)]
			public void Can_convert_L092S3()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				const string jurisdictionCode = "L092S3";
				var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                var codesToChange = new[] { "000", "908" }.ToHashSet();
				foreach (var subjurisdiction in jurisdiction.Subjurisdictions.Where(x => codesToChange.Contains(x.SubjurisdictionCode)))
				{
					subjurisdiction.Fee3311Enabled = false;
					mediator.SaveToSqlServer(subjurisdiction);
				}
				Convert(jurisdictionCode, "flat505.123000000.3155847", "flat506.123000000.3155847", "2/1/2019");
			}

			[Test][Retry(2)]
			public void Given_IgnoreClientBankruptcyCodes_is_true__should_ignore_client_bankruptcy_info()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				const string jurisdictionCode = "L092S3";
				var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = true;
				var codesToChange = new[] { "000", "908" }.ToHashSet();
				foreach (var subjurisdiction in jurisdiction.Subjurisdictions.Where(x => codesToChange.Contains(x.SubjurisdictionCode)))
				{
					subjurisdiction.Fee3311Enabled = false;
					mediator.SaveToSqlServer(subjurisdiction);
				}
				Convert(jurisdictionCode, "flat505.123000000.3155847", "flat506.123000000.3155847", "2/1/2019", fileSuffix:"ignore_bankruptcy_codes");
			}

			[Test][Retry(2)]
			public void Can_convert_L161C2()
			{
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L161C2";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L161C2", "flat505.89000000.3163266", "flat506.89000000.3163266", "2/8/2019");
			}

			[Test][Retry(2)]
			public void Can_convert_L233S1_having_some_short_records_due_to_missing_property_description()
            {
                var mappingCodes = GetL233S1DataloadMappingCodes();
                var saveService = IoCUtility.GetInstance<IRavenDbSaveService>();
                saveService.Save(mappingCodes);

                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L233S1";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                var codesToChange = new[] { "903", "CED", "JUN", "JED", "BPP" }.ToHashSet();
                
                foreach (var subjurisdiction in jurisdiction.Subjurisdictions.Where(x => codesToChange.Contains(x.SubjurisdictionCode)))
                {
                    subjurisdiction.Fee3311Enabled = false;
                    mediator.SaveToSqlServer(subjurisdiction);
                }


                Convert(jurisdictionCode, "flat505.161000000.4262985", "flat506.161000000.4262985", "4/22/2023");
			}

            [Test][Retry(2)]
            public void Given_a_short_record_where_a_property_description_field_is_missing__should_be_able_to_fix_it()
            {
                const string input = "54398                             M                                                                                                                                                                 00000000000N 0000073DRMHV                                                             XA912000000730                        MARTINEZ ALBINO                                                                 417 E DE LA ROSA                                                                DEL RIO                 TX78840       BA00000000010000000000000000000000                                                                                                                                                                                                         0000000000000000000000000000000000000000000000000000000                                             01000101010202000300                                        233                                  000000000000000000000000000000000000000000000000       .01                ";
                var result = ConvertAct1ToMapoutFile.TryFixLineThatIsShortDueToMissingPropertyDescriptionField(input);
                (result.Length - input.Length).ShouldBeEqualTo(40);
                var line = new DataloadFileLine(result, 1, Act1DataColumn.GetField);
                var validation = Act1DataColumn.VerifyColumns(line);
                validation.IsValid.ShouldBeTrue(validation.ToString());
            }

            private static JurisdictionDataloadMappingCodes GetL233S1DataloadMappingCodes()
            {
                return new JurisdictionDataloadMappingCodes
                {
                    SubjurisdictionMappingCodes = new[]
                    {
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "903",
                            TheirCode = "0301",
                            Ignore = false,
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = null,
                            TheirCode = "0101",
                            Ignore = false,
                            MatchType = StringMatchType.Is
                        }
                    },
                    HoldMappingCodes = new[]
                    {
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "P",
                            TheirCode = "BTPO",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Y",
                            TheirCode = "HOLD",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "O",
                            TheirCode = "TD5",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Y",
                            TheirCode = "WPI",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Y",
                            TheirCode = "WPIA",
                            MatchType = StringMatchType.Is
                        },
                    },
                    CommentMappingCodes = new List<DataloadMappingCode>(),
                    PropertyTypeMappingCodes = new[]
                    {
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "P",
                            TheirCode = "P",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "R",
                            TheirCode = "R",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "P",
                            TheirCode = "M",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "O",
                            TheirCode = "N",
                            MatchType = StringMatchType.Is
                        }
                    },
                    JurisdictionKey = "L233S1",
                    BankruptcyMappingCodes = new[]
                    {
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "B",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "BANK",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "BANK/DEF",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "BANK/SF",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "BANKR",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "BANKRUPTCY",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "BI",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "BK",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "BNK",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "BR",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "BR>P",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "JD/BA",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "JD/BANK",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "NBSB",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "NBSF",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "BANKRUPTCY",
                            TheirCode = "NBSF",
                            MatchType = StringMatchType.Is
                        }
                    },
                    PaidIndicatorCodes = new[]
                    {
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "H",
                            TheirCode = "HALFP",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "H",
                            TheirCode = "HP",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "H",
                            TheirCode = "2HU",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "H",
                            TheirCode = "HALF_S",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "H",
                            TheirCode = "HPWPIA",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Q",
                            TheirCode = "QP",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Q",
                            TheirCode = "01/QP",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Q",
                            TheirCode = "QT",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Q",
                            TheirCode = "QTR",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Q",
                            TheirCode = "QTR_S",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Q",
                            TheirCode = "TAX DEFF/Q",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Q",
                            TheirCode = "QUARTERLY",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Q",
                            TheirCode = "QB",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "Q",
                            TheirCode = "QTR-CV",
                            MatchType = StringMatchType.Is
                        }
                    },
                    CancelIndicatorCodes = new[]
                    {
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "I",
                            TheirCode = "UNC",
                            MatchType = StringMatchType.Is
                        },
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "I",
                            TheirCode = "STATUTE",
                            MatchType = StringMatchType.Is
                        }
                    },
                    CauseMappingCodes = new[]
                    {
                        new DataloadMappingCode
                        {
                            JurisdictionKey = "L233S1",
                            OurCode = "SUIT",
                            TheirCode = "SF15",
                            MatchType = StringMatchType.Is
                        }
                    }
                };
            }
        }
	}
}