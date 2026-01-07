using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Dataload;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core.Common;
using SuitSystem.Tests.Core.Common.Dataload;

using Tests.Fakes;

namespace SuitSystem.Tests.Dataload.Dataload
{
	[UsedImplicitly]
	public class SubstantialListQueryTests
	{
		public class SubstantialListCsvTestBase : DataloadTestBase
		{
			private const string MapoutFileDirectory = "MapoutFiles";
			private string _dataDir;
			protected SubstantialListRequestModel _substantialListRequestModel;
			private readonly HashSet<string> _loaded = new HashSet<string>();
			// private readonly HashSet<string> _hashesSeen = new HashSet<string>();
			// private readonly Dictionary<string,int> _failureCount = new Dictionary<string, int>();


			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				ClearRavenDb();
				_dataDir = SuitSystem.Core.Utilities.PathUtility.TryFindSubDir(SuitSystem.Core.Utilities.PathUtility.AppBase, "SubstantialListQueries");
				Console.Error.WriteLine("dataload test data dir is " + _dataDir);
				((FileSystemServiceFake)IoCUtility.GetInstance<IFileSystemService>()).FileSystem.Clear();
				((SystemServiceFake)IoCUtility.GetInstance<ISystemService>()).SetCurrentDateTime(new DateTime(2018, 08, 1));
				ApplicationConfigurationSettingProviderFake.SetSetting(Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled, false.ToString());
			}

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var cachingRepository = IoCUtility.GetInstance<ICachingRepository>();
				cachingRepository.EvictAll();
				_substantialListRequestModel = mediator.Send(new SetupSubstantialListAngular.Request()).Result;
				_substantialListRequestModel.SortBy = nameof(SubstantialListRequestModel.SortByAccountNumber);
				_substantialListRequestModel.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(8);
				_substantialListRequestModel.TaxCalculationYear = 2018;
			}

			protected bool Verify(string jurisdictionKey, string situation, bool assertOnMd5Mismatch = true)
			{
				Console.WriteLine("Testing " + jurisdictionKey + " - " + situation);

				var mediator = IoCUtility.GetInstance<IMediator>();
				var expectedFileName = "Account Export " + jurisdictionKey + "." + situation + ".expected.csv";
				var zipPath = Path.Combine(_dataDir, expectedFileName + ".7z");
				var expectedFileInTemp = Path.Combine(mediator.Send(new GetTempPath.Request()).Result, expectedFileName);
				var expectedMd5 = "";
				if (File.Exists(zipPath))
				{
					FileTestTools.ExtractFileFrom7Zip(expectedFileName, zipPath, mediator.Send(new GetTempPath.Request()).Result, false);
					expectedMd5 = expectedFileInTemp.GetFileHash(false);
                    // enable the following block when trying to find a jurisdiction that matches a particular situation
					// if (situation != "sort_by_account_number" && !_hashesSeen.Add(jurisdictionKey + expectedMd5))
					// {
					// 	if (!_failureCount.ContainsKey(jurisdictionKey))
					// 	{
					// 		_failureCount.Add(jurisdictionKey, 0);
					// 	}
					//
					// 	_failureCount[jurisdictionKey]++;
					// 	File.Delete(expectedFileInTemp);
					// 	Assert.Fail("duplicate md5 hash #" + _failureCount[jurisdictionKey]);
					// 	return false; // unreachable
					// }
				}

				Load(jurisdictionKey);
				var filePath = GenerateSubstantialList(jurisdictionKey);
				var md5 = filePath.GetFileHash();

				var outFileName = "Account Export " + jurisdictionKey + "." + situation + ".actual.csv";
				var directoryName = Path.GetDirectoryName(filePath);
				// ReSharper disable once AssignNullToNotNullAttribute
				var outFilePath = Path.Combine(directoryName, outFileName);
				FileTestTools.CopyFileFromMemoryToDisk(filePath, outFilePath);
				
				if (md5 != expectedMd5)
				{
					if (assertOnMd5Mismatch)
					{
						Assert.Fail("The export for " + jurisdictionKey + " did not match (" + md5 + " vs " + expectedMd5 + ") - see " + outFilePath);
						return false; // unreachable
					}
					else
					{
						File.Delete(outFilePath);
						File.Delete(expectedFileInTemp);
						return false;
					}
				}
				else
				{
					File.Delete(outFilePath);
					File.Delete(expectedFileInTemp);
					return true;
				}
			}

			private string GenerateSubstantialList(string jurisdictionKey)
			{
				RavenDbRepository.WaitForNonStaleIndexes(0, 60);
				var mediator = IoCUtility.GetInstance<IMediator>();
                var jurisdiction = mediator.GetJurisdiction(jurisdictionKey);
				_substantialListRequestModel.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false);

				var alert = mediator.Send(new ExportSubstantialListToExcelAngular.Request(_substantialListRequestModel)).Result;
				alert.IsError().ShouldBeFalse(alert.Text);
				var file = mediator.Send(new DownloadSubstantialListExportedExcelDocumentAngular.Request()).Result;
				var path = (QueuedDeleteFileResultData)file.File;
				return path.FileDownloadInfo.TempFileName;
			}

			private void Load(string jurisdictionKey)
			{
				if (_loaded.Contains(jurisdictionKey))
				{
					return;
				}

				var mapoutFileName = "mapout" + jurisdictionKey + ".txt";
				var mapoutArchiveName = "mapout" + jurisdictionKey + ".7z";
				var mapoutFilePath = PathUtility.FindFileInDirectory(mapoutArchiveName, MapoutFileDirectory);
				mapoutFilePath.ShouldNotBeNull("Could not find directory '" + MapoutFileDirectory + "' containing file " + mapoutFileName);

				var mediator = IoCUtility.GetInstance<IMediator>();
				var mapoutInputDirectory = mediator.Send(new SuitSystem.Core.Service.Mediator.GetDataloadDirectory.Request()).Result;
				var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
				fileSystemService.CreateDirectory(mapoutInputDirectory);
				using (var streamWriter = mediator.Send(new CreateFile.Request(mapoutFilePath)).Result)
				{
					mediator.Send(new ExtractFileFrom7ZipArchiveToStream.Request(mapoutFilePath, mapoutFileName, streamWriter.BaseStream)).Wait();
				}

				fileSystemService.Copy(mapoutFilePath, Path.Combine(mapoutInputDirectory, mapoutFileName));
				var jurisdiction = mediator.TryGetJurisdiction(jurisdictionKey);
				if (jurisdiction is null)
				{
					jurisdiction = new Jurisdiction
					{
						JurisdictionCode = jurisdictionKey
					};
					mediator.SaveToSqlServer(jurisdiction);
				}

				jurisdiction.ShouldNotBeNull("Did not find jurisdiction " + jurisdictionKey);

				var model = new CreateDataloadEventAngular.Request
                {
					JurisdictionId = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetSelectedValueWithIdOrKey(jurisdiction).Id.ToString(),
					FileName = mapoutFileName,
					DataloadFileName = jurisdictionKey + "8Z",
					DataloadFileDate = new DateTime(2018, 9, 3).ToString(),
					DateReceived = new DateTime(2018, 9, 5).ToString(),
					PrimaryOrSecondary = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetOrderTypesDropDownList.GetItem(OrderType.Primary) }
				};
				var result = mediator.Send(model).Result;
				var archiveDir = mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.Dataload.CsvArchiveDir);
				fileSystemService.CreateDirectory(archiveDir);

				result.Alert.IsError().ShouldBeFalse(result.Alert.Text);
				ProcessMessages(
					new[]
					{
                        MessagePriority.StartDataloadLoadAsync
					},
					new[]
					{
						typeof(StartDataloadLoadAsync.Request)
					});

				_loaded.Add(jurisdictionKey);
			}
		}

		/// <summary>
		/// one test per feature from whichever jurisdiction returns a non-empty result
		/// minimizing the number of jurisdictions to reduce the number of dataloads
		/// we have to load
		/// </summary>
		[TestFixture]
		public class When_asked_to_export_substantial_list_CSV_feature_tests : SubstantialListCsvTestBase
		{
            protected override void Before_First_Test()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var jurisdiction = mediator.GetJurisdiction("L019C2");
                jurisdiction.IgnoreClientSuitCauseNumber = false;
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                mediator.SaveToSqlServer(jurisdiction);

                jurisdiction = mediator.GetJurisdiction("L047");
                jurisdiction.IgnoreClientSuitCauseNumber = false;
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                mediator.SaveToSqlServer(jurisdiction);

                jurisdiction = mediator.GetJurisdiction("L099");
                jurisdiction.IgnoreClientSuitCauseNumber = false;
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                mediator.SaveToSqlServer(jurisdiction);

                jurisdiction = mediator.GetJurisdiction("L246");
                jurisdiction.IgnoreClientSuitCauseNumber = false;
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                mediator.SaveToSqlServer(jurisdiction);

                base.Before_First_Test();
            }

            [Test][Retry(2)]
			public void Given_L019C2_exclude_hold_contested_case__should_match()
            {
                const string jurisdictionKey = "L019C2";
                var mediator = IoCUtility.GetInstance<IMediator>();
                var jurisdiction = mediator.GetJurisdiction(jurisdictionKey);
                if (jurisdiction.Inactive)
                {
                    jurisdiction.Inactive = false;
                    mediator.SaveToSqlServer(jurisdiction);
                }

                _substantialListRequestModel.Holds.First(x => x.Key == "ContestedCase").Selected = true;
				Verify(jurisdictionKey, "exclude_hold_contested_case");
			}
			
			[Test][Retry(2)]
			public void Given_L019C2_exclude_TaxRecords_half_pay__should_match()
			{
				_substantialListRequestModel.TaxRecords.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.HalfPaysKey).Selected = true;
				Verify("L019C2", "exclude_hold_half_pay");
			}

			[Test][Retry(2)]
			public void Given_L019C2_exclude_hold_ad_litigation__should_match()
			{
				_substantialListRequestModel.Holds.First(x => x.Key == "ADLitigation").Selected = true;
				Verify("L019C2", "exclude_hold_ad_litigation");
			}

			[Test][Retry(2)]
			public void Given_L019C2_exclude_hold_other__should_match()
			{
				_substantialListRequestModel.Holds.First(x => x.Key == "Other").Selected = true;
				Verify("L019C2", "exclude_hold_other");
			}

			[Test][Retry(2)]
			public void Given_L019C2_exclude_property_type_other__should_match()
			{
				_substantialListRequestModel.PropertyTypes.First(x => x.Value == "Other").Selected = false;
				Verify("L019C2", "exclude_property_type_other");
			}

			[Test][Retry(2)]
			public void Given_L019C2_require_TaxRecords_half_pay__should_match()
			{
				_substantialListRequestModel.TaxRecords.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.HalfPaysKey).Selected = true;
				_substantialListRequestModel.TaxRecords.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.HalfPaysKey).Required = true;
				Verify("L019C2", "require_tax_records_half_pay");
			}

			[Test][Retry(2)]
			public void Given_L019C2_require_hold_homestead_payout__should_match()
			{
				_substantialListRequestModel.Holds.First(x => x.Key == "HomesteadPayout").Selected = true;
				_substantialListRequestModel.Holds.First(x => x.Key == "HomesteadPayout").Required = true;
				Verify("L019C2", "require_hold_homestead_payout");
			}
			
			[Test][Retry(2)]
			public void Given_L019C2_require_hold_other__should_match()
			{
				_substantialListRequestModel.Holds.First(x => x.Key == "Other").Selected = true;
				_substantialListRequestModel.Holds.First(x => x.Key == "Other").Required = true;
				Verify("L019C2", "require_hold_other");
			}
			
			[Test][Retry(2)]
			public void Given_L047_default_options__should_match()
			{
				Verify("L047", "default");
			}
			
			[Test][Retry(2)]
			public void Given_L047_require_CaseActivity_suit__should_match()
			{
				_substantialListRequestModel.CaseActivity.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.SuitsKey).Selected = true;
				_substantialListRequestModel.CaseActivity.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.SuitsKey).Required = true;
				Verify("L047", "require_case_activity_suit");
			}

			[Test][Retry(2)]
			public void Given_L047_require_CaseActivity_bankruptcy__should_match()
			{
				_substantialListRequestModel.CaseActivity.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.BankruptciesKey).Selected = true;
				_substantialListRequestModel.CaseActivity.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.BankruptciesKey).Required = true;
				Verify("L047", "require_case_activity_bankruptcy");
			}

			[Test][Retry(2)]
			public void Given_L047_require_TaxRecords_quarter_pay__should_match()
			{
				_substantialListRequestModel.TaxRecords.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.QuarterPaysKey).Selected = true;
				_substantialListRequestModel.TaxRecords.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.QuarterPaysKey).Required = true;
				Verify("L047", "require_tax_records_quarter_pay");
			}

			[Test][Retry(2)]
			public void Given_L047_require_hold_payout_agreement__should_match()
			{
				_substantialListRequestModel.Holds.First(x => x.Key == "PayoutAgreement").Selected = true;
				_substantialListRequestModel.Holds.First(x => x.Key == "PayoutAgreement").Required = true;
				Verify("L047", "require_hold_payout_agreement");
			}

			[Test][Retry(2)]
			public void Given_L047_require_hold_over_65__should_match()
			{
				_substantialListRequestModel.Holds.First(x => x.Key == "Over65Deferral").Selected = true;
				_substantialListRequestModel.Holds.First(x => x.Key == "Over65Deferral").Required = true;
				Verify("L047", "require_hold_over_65");
			}
			
			[Test][Retry(2)]
			public void Given_L047_exclude_CaseActivity_suit__should_match()
			{
				_substantialListRequestModel.CaseActivity.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.SuitsKey).Selected = true;
				Verify("L047", "exclude_case_activity_suit");
			}

			[Test][Retry(2)]
			public void Given_L047_exclude_CaseActivity_bankruptcy__should_match()
			{
				_substantialListRequestModel.CaseActivity.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.BankruptciesKey).Selected = true;
				Verify("L047", "exclude_case_activity_bankruptcy");
			}

			[Test][Retry(2)]
			public void Given_L047_exclude_TaxRecords_quarter_pay__should_match()
			{
				_substantialListRequestModel.TaxRecords.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.QuarterPaysKey).Selected = true;
				Verify("L047", "exclude_tax_records_quarter_pay");
			}

			[Test][Retry(2)]
			public void Given_L047_exclude_hold_payout_agreement__should_match()
			{
				_substantialListRequestModel.Holds.First(x => x.Key == "PayoutAgreement").Selected = true;
				Verify("L047", "exclude_hold_payout_agreement");
			}

			[Test][Retry(2)]
			public void Given_L047_exclude_hold_over_65__should_match()
			{
				_substantialListRequestModel.Holds.First(x => x.Key == "Over65Deferral").Selected = true;
				Verify("L047", "exclude_hold_over_65");
			}

			[Test][Retry(2)]
			public void Given_L047_exclude_property_type_real__should_match()
			{
				_substantialListRequestModel.PropertyTypes.First(x => x.Value == "Real").Selected = false;
				Verify("L047", "exclude_property_type_real");
			}

			[Test][Retry(2)]
			public void Given_L047_exclude_property_type_personal__should_match()
			{
				_substantialListRequestModel.PropertyTypes.First(x => x.Value == "Personal").Selected = false;
				Verify("L047", "exclude_property_type_personal");
			}

			[Test][Retry(2)]
			public void Given_L047_exclude_property_type_oil__should_match()
			{
				_substantialListRequestModel.PropertyTypes.First(x => x.Value == "Oil").Selected = false;
				Verify("L047", "exclude_property_type_oil");
			}

			[Test][Retry(2)]
			public void Given_L047_include_accounts_not_subject_to_attorney_fees__should_match()
			{
				_substantialListRequestModel.ExcludeAccountsNotSubjectToAttorneyFees = false;
				Verify("L047", "include_accounts_not_subject_to_attorney_fees");
			}

			[Test][Retry(2)]
			public void Given_L047_CannotOweAnyTaxesBefore_2015__should_match()
			{
				_substantialListRequestModel.CannotOweAnyTaxesBefore = 2015;
				Verify("L047", "exclude_taxes_before_2015");
			}

			[Test][Retry(2)]
			public void Given_L047_CannotOweAnyTaxesAfter_2015__should_match()
			{
				_substantialListRequestModel.CannotOweAnyTaxesAfter = 2015;
				Verify("L047", "exclude_taxes_after_2015");
			}

			[Test][Retry(2)]
			public void Given_L047_MostRecentTaxesMustBeAfter_2014__should_match()
			{
				_substantialListRequestModel.MostRecentTaxesMustBeAfter = 2014;
				Verify("L047", "most_recent_taxes_must_be_after_2014");
			}

			[Test][Retry(2)]
			public void Given_L047_RealPropertyTypeCannotOweAnyTaxesBefore_2015__should_match()
			{
				_substantialListRequestModel.RealPropertyTypeCannotOweAnyTaxesBefore = 2015;
				Verify("L047", "real_property_type_exclude_taxes_before_2015");
			}

			[Test][Retry(2)]
			public void Given_L047_RealPropertyTypeMostRecentTaxesMustBeAfter_2014__should_match()
			{
				_substantialListRequestModel.RealPropertyTypeMostRecentTaxesMustBeAfter = 2014;
				Verify("L047", "real_property_type_most_recent_taxes_must_be_after_2014");
			}

			[Test][Retry(2)]
			public void Given_L047_PersonalPropertyTypeCannotOweAnyTaxesBefore_2015__should_match()
			{
				_substantialListRequestModel.PersonalPropertyTypeCannotOweAnyTaxesBefore = 2015;
				Verify("L047", "personal_property_type_exclude_taxes_before_2015");
			}

			[Test][Retry(2)]
			public void Given_L047_PersonalPropertyTypeMostRecentTaxesMustBeAfter_2014__should_match()
			{
				_substantialListRequestModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter = 2014;
				Verify("L047", "personal_property_type_most_recent_taxes_must_be_after_2014");
			}

			[Test][Retry(2)]
			public void Given_L047_OilPropertyTypeCannotOweAnyTaxesBefore_2015__should_match()
			{
				_substantialListRequestModel.OilPropertyTypeCannotOweAnyTaxesBefore = 2015;
				Verify("L047", "oil_property_type_exclude_taxes_before_2015");
			}

			[Test][Retry(2)]
			public void Given_L047_OilPropertyTypeMostRecentTaxesMustBeAfter_2014__should_match()
			{
				_substantialListRequestModel.OilPropertyTypeMostRecentTaxesMustBeAfter = 2014;
				Verify("L047", "oil_property_type_most_recent_taxes_must_be_after_2014");
			}

			[Test][Retry(2)]
			public void Given_L047_exclude_taxes_before_2016__should_match()
			{
				_substantialListRequestModel.CannotOweAnyTaxesBefore = 2016;
				Verify("L047", "exclude_taxes_before_2016");
			}

			[Test][Retry(2)]
			public void Given_L047_must_have_tax_year_2017__should_match()
			{
				_substantialListRequestModel.MustOweIn.SelectedValue = new KeyValue("2017", "2017");
				Verify("L047", "must_have_tax_year_2017");
			}

			[Test][Retry(2)]
			public void Given_L047_must_have_tax_year_2016__should_match()
			{
				_substantialListRequestModel.MustOweIn.SelectedValue = new KeyValue("2016", "2016");
				Verify("L047", "must_have_tax_year_2016");
			}

			[Test][Retry(2)]
			public void Given_L047_tax_year_range_1939_to_2016__should_match()
			{
				_substantialListRequestModel.TaxYearFrom = SuitSystem.Core.Constants.Years.MinDateYear;
				_substantialListRequestModel.TaxYearTo = 2016;
				_substantialListRequestModel.IncludeZeroDueAccounts = false;
				Verify("L047", "tax_year_range_1939_2016");
			}

			[Test][Retry(2)]
			public void Given_L047_tax_year_range_2015_2017__should_match()
			{
				_substantialListRequestModel.TaxYearFrom = 2015;
				_substantialListRequestModel.TaxYearTo = 2017;
				Verify("L047", "tax_year_range_2015_2017");
			}

			[Test][Retry(2)]
			public void Given_L047_base_tax_amount_range_5_200__should_match()
			{
				_substantialListRequestModel.AmountType.SelectedValue = _substantialListRequestModel.AmountType.Values.First(x=>x.Value == "Base Tax");
				_substantialListRequestModel.RangeFrom = 5;
				_substantialListRequestModel.RangeTo = 200;
				Verify("L047", "base_tax_amount_range_5_200");
			}

			[Test][Retry(2)]
			public void Given_L047_base_tax_amount_range_100_500__should_match()
			{
				_substantialListRequestModel.AmountType.SelectedValue = _substantialListRequestModel.AmountType.Values.First(x=>x.Value == "Base Tax");
				_substantialListRequestModel.RangeFrom = 100;
				_substantialListRequestModel.RangeTo = 500;
				Verify("L047", "base_tax_amount_range_100_500");
			}

			[Test][Retry(2)]
			public void Given_L047_total_due_amount_range_5_200__should_match()
			{
				_substantialListRequestModel.AmountType.SelectedValue = _substantialListRequestModel.AmountType.Values.First(x=>x.Value == "Total Due");
				_substantialListRequestModel.RangeFrom = 5;
				_substantialListRequestModel.RangeTo = 200;
				Verify("L047", "total_due_amount_range_5_200");
			}

			[Test][Retry(2)]
			public void Given_L047_total_due_amount_range_100_500__should_match()
			{
				_substantialListRequestModel.AmountType.SelectedValue = _substantialListRequestModel.AmountType.Values.First(x=>x.Value == "Total Due");
				_substantialListRequestModel.RangeFrom = 100;
				_substantialListRequestModel.RangeTo = 500;
				Verify("L047", "total_due_amount_range_100_500");
			}

			[Test][Retry(2)]
			public void Given_L047_sort_by_name__should_match()
			{
				_substantialListRequestModel.SortBy = "SortByName";
				Verify("L047", "sort_by_name");
			}

			[Test][Retry(2)]
			public void Given_L047_sort_by_account_number__should_match()
			{
				_substantialListRequestModel.SortBy = nameof(SubstantialListRequestModel.SortByAccountNumber);
				Verify("L047", "sort_by_account_number");
			}

			[Test][Retry(2)]
			public void Given_L047_subjurisdiction_Comanche_County__should_match()
			{
				const string jurisdictionKey = "L047";
				_substantialListRequestModel.SelectSubjurisdictions = true;
				var subjurisdictions = IoCUtility.GetInstance<IMediator>().GetJurisdiction(jurisdictionKey).Subjurisdictions;
				_substantialListRequestModel.Subjurisdiction.SelectedValues = new []{subjurisdictions.First(x=>x.ContractSortName == "Comanche County")}.ToKeyValue().ToList();
				Verify(jurisdictionKey, "subjurisdiction_Comanche_County");
			}		

			[Test][Retry(2)]
			public void Given_L043C3_require_CaseActivity_judgment__should_match()
			{
				_substantialListRequestModel.CaseActivity.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.JudgmentsKey).Selected = true;
				_substantialListRequestModel.CaseActivity.First(x => x.Key == TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.JudgmentsKey).Required = true;
				Verify("L043C3", "require_case_activity_judgment");
			}

			[Test][Retry(2)]
			public void Given_L246_require_hold_exempt__should_match()
			{
				_substantialListRequestModel.Holds.First(x => x.Key == "Exempt").Selected = true;
				_substantialListRequestModel.Holds.First(x => x.Key == "Exempt").Required = true;
				Verify("L246", "require_hold_exempt");
			}
			
			[Test][Retry(2)]
			public void Given_L246_exclude_hold_exempt__should_match()
			{
				_substantialListRequestModel.Holds.First(x => x.Key == "Exempt").Selected = true;
				Verify("L246", "exclude_hold_exempt");
			}
		}
	}
}