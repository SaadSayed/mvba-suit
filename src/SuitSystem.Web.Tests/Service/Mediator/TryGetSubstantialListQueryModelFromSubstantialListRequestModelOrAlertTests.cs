using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service.Mediator
{
	[UsedImplicitly]
	public class TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlertTests
	{
		[TestFixture]
		public class When_asked_for_the_search_model : SubcutaneousIntegrationTestBase
		{
			private IMediator _mediator;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_mediator = IoCUtility.GetInstance<IMediator>();
			}

			private static SubstantialListRequestModel CreateSubstantialListRequestModel()
			{
				var jurisdiction =TestObjects.AnyJurisdiction;
				var input = new SubstantialListRequestModel
				{
					Jurisdiction = new DropDownListModel
					{
						SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false)
					}
				};
				return input;
			}

            private SubstantialListQueryModel GetQueryModel(SubstantialListRequestModel input)
            {
                var (queryModel, queryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request(input)).Result;
                if (queryModel is null)
                {
                    Assert.Fail(queryModelAlert.Text);
                }

                return queryModel;
            }

            [Test][Retry(2)]
			public void Given_CalculationDate_is_NOT_set_to_the_current_month__should_set_CurrentCalculationMonth_to_false()
			{
				Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));
				var input = CreateSubstantialListRequestModel();
				var lastMonth = IoCUtility.GetInstance<ISystemService>().CurrentDateTime.AddMonths(-1);
				input.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(lastMonth.Month);
				input.TaxCalculationYear = lastMonth.Year;

				var result = GetQueryModel(input);
				result.CalculateTaxesForCurrentMonth.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_CalculationDate_is_selected__should_populate_CalculationDate()
			{
				var input = CreateSubstantialListRequestModel();
				input.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(8);
				input.TaxCalculationYear = 2020;

				var result = GetQueryModel(input);
				result.TaxCalculationMonth.ShouldBeEqualTo(8);
				result.TaxCalculationYear.ShouldBeEqualTo(2020);
			}

			[Test][Retry(2)]
			public void Given_CalculationDate_is_set_to_the_current_month__should_set_CurrentCalculationMonth_to_true()
			{
				Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));
				var input = CreateSubstantialListRequestModel();
				var currentDateTime = IoCUtility.GetInstance<ISystemService>().CurrentDateTime;
				input.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(currentDateTime.Month);
				input.TaxCalculationYear = currentDateTime.Year;

				var result = GetQueryModel(input);
				result.CalculateTaxesForCurrentMonth.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_Jurisdiction_has_a_selected_value__should_populate_Jurisdiction()
			{
				var input = CreateSubstantialListRequestModel();

				var result = GetQueryModel(input);
				result.Jurisdiction.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Given_no_PropertyTypes__are_selected__should_get_empty_PropertyTypes()
			{
				var input = CreateSubstantialListRequestModel();
				input.PropertyTypes.Add(GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Oil).ToKeyValue());

				var result = GetQueryModel(input);
				result.PropertyTypes.Contains(PropertyAccountType.Oil.Key).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_PageNumber__should_populate_PageNumber()
			{
				var input = CreateSubstantialListRequestModel();
				input.PageNumber = 121;

				var result = GetQueryModel(input);
				result.PageNumber.ShouldBeEqualTo(121);
			}

			[Test][Retry(2)]
			public void Given_PageSize__should_populate_PageSize()
			{
				var input = CreateSubstantialListRequestModel();
				input.PageSize = 121;

				var result = GetQueryModel(input);
				result.PageSize.ShouldBeEqualTo(121);
			}

			[Test][Retry(2)]
			public void Given_PropertyType__MobileHome__is_selected__should_add_it_to_PropertyTypes()
			{
				var input = CreateSubstantialListRequestModel();
				input.PropertyTypes.Add(GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.MobileHome).ToKeyValue(true));

				var result = GetQueryModel(input);
				result.PropertyTypes.Contains(PropertyAccountType.MobileHome.Key).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_PropertyType__Oil__is_selected__should_add_it_to_PropertyTypes()
			{
				var input = CreateSubstantialListRequestModel();
				input.PropertyTypes.Add(GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Oil).ToKeyValue(true));

				var result = GetQueryModel(input);
				result.PropertyTypes.Contains(PropertyAccountType.Oil.Key).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_PropertyType__Other__is_selected__should_add_it_to_PropertyTypes()
			{
				var input = CreateSubstantialListRequestModel();
				input.PropertyTypes.Add(GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Other).ToKeyValue(true));

				var result = GetQueryModel(input);
				result.PropertyTypes.Contains(PropertyAccountType.Other.Key).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_PropertyType__Personal__is_selected__should_add_it_to_PropertyTypes()
			{
				var input = CreateSubstantialListRequestModel();
				input.PropertyTypes.Add(GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Personal).ToKeyValue(true));

				var result = GetQueryModel(input);
				result.PropertyTypes.Contains(PropertyAccountType.Personal.Key).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_PropertyType__Real__is_selected__should_add_it_to_PropertyTypes()
			{
				var input = CreateSubstantialListRequestModel();
				input.PropertyTypes.Add(GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Real).ToKeyValue(true));

				var result = GetQueryModel(input);
				result.PropertyTypes.Contains(PropertyAccountType.Real.Key).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_PropertyType__Unknown__is_selected__should_add_it_to_PropertyTypes()
			{
				var input = CreateSubstantialListRequestModel();
				input.PropertyTypes.Add(GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Unknown).ToKeyValue(true));

				var result = GetQueryModel(input);
				result.PropertyTypes.Contains(PropertyAccountType.Unknown.Key).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_RangeFrom_is_0__should_set_AmountDueRangeFrom_to_0()
			{
				var input = CreateSubstantialListRequestModel();
				input.RangeFrom = 0;

				var result = GetQueryModel(input);
				result.AmountDueRangeFrom.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_RangeFrom_is_null__should_set_AmountDueRangeFrom_to_null()
			{
				var input = CreateSubstantialListRequestModel();
				input.RangeFrom = null;

				var result = GetQueryModel(input);
				result.AmountDueRangeFrom.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_RangeTo_is_0__should_set_AmountDueRangeTo_to_0()
			{
				var input = CreateSubstantialListRequestModel();
				input.RangeTo = 0;

				var result = GetQueryModel(input);
				result.AmountDueRangeTo.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_RangeTo_is_null__should_set_AmountDueRangeTo_to_null()
			{
				var input = CreateSubstantialListRequestModel();
				input.RangeTo = null;

				var result = GetQueryModel(input);
				result.AmountDueRangeTo.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_ReportBy_is__ReportByAccount__should_set_ReportByAccountNumber_to_true()
			{
				var input = CreateSubstantialListRequestModel();
				input.ReportBy = nameof(SubstantialListRequestModel.ReportByAccount);

				var result = GetQueryModel(input);
				result.ReportByAccountNumber.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_false_and_there_are_Subjurisdictions_selected__should_ignore_the_selected_subjurisdictions()
			{
				var subjurisdiction =TestObjects.AnySubjurisdiction;
				var input = CreateSubstantialListRequestModel();
				input.Subjurisdiction = new MultiSelectModel
				{
					SelectedValues = new List<KeyValue>
					{
						new KeyValue(subjurisdiction.Id, "")
					}
				};
				input.SelectSubjurisdictions = false;

				var result = GetQueryModel(input);
				result.SelectSubjurisdictions.ShouldBeFalse();
				result.SubjurisdictionKeys.ShouldBeEmpty();
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_true_and_there_are_Subjurisdictions_selected__should_populate_the_selected_subjurisdictions()
			{
				var subjurisdiction =TestObjects.AnySubjurisdiction;
				var input = CreateSubstantialListRequestModel();
				input.Subjurisdiction = new MultiSelectModel
				{
					SelectedValues = new List<KeyValue>
					{
						new KeyValue(subjurisdiction.Key, subjurisdiction.ContractSortName)
					}
				};
				input.SelectSubjurisdictions = true;

				var result = GetQueryModel(input);
				result.SelectSubjurisdictions.ShouldBeTrue();
				result.SubjurisdictionKeys.Count.ShouldBeEqualTo(1);
				result.SubjurisdictionKeys.First().ShouldBeEqualTo(subjurisdiction.Key);
			}

			[Test][Retry(2)]
			public void Given_SortBy_is__SortByAccountNumber__should_set_SortBy_to_AccountNumber()
			{
				var input = CreateSubstantialListRequestModel();
				input.SortBy = "SortByAccountNumber";

				var result = GetQueryModel(input);
				result.SortBy.ShouldBeEqualTo(Option_SortBy.AccountNumber);
			}

			[Test][Retry(2)]
			public void Given_SortBy_is__SortByName__should_set_SortBy_to_Name()
			{
				var input = CreateSubstantialListRequestModel();
				input.SortBy = "SortByName";

				var result = GetQueryModel(input);
				result.SortBy.ShouldBeEqualTo(Option_SortBy.Name);
			}

			[Test][Retry(2)]
			public void Given_SortBy_is__SortByTotalDueDesc__should_set_SortBy_to_TotalDueDescending()
			{
				var input = CreateSubstantialListRequestModel();
				input.SortBy = nameof(SubstantialListRequestModel.SortByTotalDueDesc);

				var result = GetQueryModel(input);
				result.SortBy.ShouldBeEqualTo(Option_SortBy.TotalDueDescending);
			}

			[Test][Retry(2)]
			public void Given_SortBy_is_empty__should_set_SortBy_to_AccountNumber()
			{
				var input = CreateSubstantialListRequestModel();
				input.SortBy = "";

				var result = GetQueryModel(input);
				result.SortBy.ShouldBeEqualTo(Option_SortBy.AccountNumber);
			}

			[Test][Retry(2)]
			public void Given_the_Bankruptcies_key_is_not_selected_in_CaseActivity_and_the_Bankruptcies_key_is_not_selected_in_FilterByHold__should_set_Bankruptcies_to_Include()
			{
				var input = CreateSubstantialListRequestModel();
				input.CaseActivity.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.BankruptciesKey, ""));

				var result = GetQueryModel(input);
				result.Bankruptcies.ShouldBeEqualTo(Option_IncludeExcludeOnly.Include);
			}

			[Test][Retry(2)]
			public void Given_the_Bankruptcies_key_is_not_selected_in_CaseActivity_and_the_Bankruptcies_key_is_selected_in_FilterByHold__should_set_Bankruptcies_to_Only()
			{
				var input = CreateSubstantialListRequestModel();
				input.CaseActivity.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.BankruptciesKey, ""));
				input.FilterByHold.SelectedValue = new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.BankruptciesKey, "");

				var result = GetQueryModel(input);
				result.Bankruptcies.ShouldBeEqualTo(Option_IncludeExcludeOnly.Only);
			}

			[Test][Retry(2)]
			public void Given_the_Bankruptcies_key_is_selected_in_CaseActivity__should_set_Bankruptcies_to_Exclude()
			{
				var input = CreateSubstantialListRequestModel();
				input.CaseActivity.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.BankruptciesKey, "", true));

				var result = GetQueryModel(input);
				result.Bankruptcies.ShouldBeEqualTo(Option_IncludeExcludeOnly.Exclude);
			}

			[Test][Retry(2)]
			public void Given_the_HalfPays_key_is_not_selected_in_TaxRecords_and_the_HalfPays_key_is_not_selected_in_FilterByHold__should_set_HalfPayAccounts_to_Include()
			{
				var input = CreateSubstantialListRequestModel();
				input.TaxRecords.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.HalfPaysKey, ""));

				var result = GetQueryModel(input);
				result.HalfPays.ShouldBeEqualTo(Option_IncludeExcludeOnly.Include);
			}

			[Test][Retry(2)]
			public void Given_the_HalfPays_key_is_not_selected_in_TaxRecords_and_the_HalfPays_key_is_selected_in_FilterByHold__should_set_HalfPayAccounts_to_Only()
			{
				var input = CreateSubstantialListRequestModel();
				input.TaxRecords.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.HalfPaysKey, ""));
				input.FilterByHold.SelectedValue = new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.HalfPaysKey, "");

				var result = GetQueryModel(input);
				result.HalfPays.ShouldBeEqualTo(Option_IncludeExcludeOnly.Only);
			}

			[Test][Retry(2)]
			public void Given_the_HalfPays_key_is_selected_in_TaxRecords__should_set_HalfPayAccounts_to_Exclude()
			{
				var input = CreateSubstantialListRequestModel();
				input.TaxRecords.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.HalfPaysKey, "", true));

				var result = GetQueryModel(input);
				result.HalfPays.ShouldBeEqualTo(Option_IncludeExcludeOnly.Exclude);
			}

			[Test][Retry(2)]
			public void Given_the_Judgments_key_is_not_selected_in_CaseActivity_and_the_Judgments_key_is_not_selected_in_FilterByHold__should_set_Judgments_to_Include()
			{
				var input = CreateSubstantialListRequestModel();
				input.CaseActivity.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.JudgmentsKey, ""));

				var result = GetQueryModel(input);
				result.Judgments.ShouldBeEqualTo(Option_IncludeExcludeOnly.Include);
			}

			[Test][Retry(2)]
			public void Given_the_Judgments_key_is_not_selected_in_CaseActivity_and_the_Judgments_key_is_selected_in_FilterByHold__should_set_Judgments_to_Only()
			{
				var input = CreateSubstantialListRequestModel();
				input.CaseActivity.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.JudgmentsKey, ""));
				input.FilterByHold.SelectedValue = new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.JudgmentsKey, "");

				var result = GetQueryModel(input);
				result.Judgments.ShouldBeEqualTo(Option_IncludeExcludeOnly.Only);
			}

			[Test][Retry(2)]
			public void Given_the_Judgments_key_is_selected_in_CaseActivity__should_set_Judgments_to_Exclude()
			{
				var input = CreateSubstantialListRequestModel();
				input.CaseActivity.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.JudgmentsKey, "", true));

				var result = GetQueryModel(input);
				result.Judgments.ShouldBeEqualTo(Option_IncludeExcludeOnly.Exclude);
			}

			[Test][Retry(2)]
			public void Given_the_QuarterPays_key_is_not_selected_in_TaxRecords_and_the_QuarterPays_key_is_not_selected_in_FilterByHold__should_set_QuarterPayCurrentYearAccounts_to_Include()
			{
				var input = CreateSubstantialListRequestModel();
				input.TaxRecords.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.QuarterPaysKey, ""));

				var result = GetQueryModel(input);
				result.QuarterPayCurrentYearAccounts.ShouldBeEqualTo(Option_IncludeExcludeOnly.Include);
			}

			[Test][Retry(2)]
			public void Given_the_QuarterPays_key_is_not_selected_in_TaxRecords_and_the_QuarterPays_key_is_selected_in_FilterByHold__should_set_QuarterPayCurrentYearAccounts_to_Only()
			{
				var input = CreateSubstantialListRequestModel();
				input.TaxRecords.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.QuarterPaysKey, ""));
				input.FilterByHold.SelectedValue = new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.QuarterPaysKey, "");

				var result = GetQueryModel(input);
				result.QuarterPayCurrentYearAccounts.ShouldBeEqualTo(Option_IncludeExcludeOnly.Only);
			}

			[Test][Retry(2)]
			public void Given_the_QuarterPays_key_is_selected_in_TaxRecords__should_set_QuarterPayCurrentYearAccounts_to_Exclude()
			{
				var input = CreateSubstantialListRequestModel();
				input.TaxRecords.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.QuarterPaysKey, "", true));

				var result = GetQueryModel(input);
				result.QuarterPayCurrentYearAccounts.ShouldBeEqualTo(Option_IncludeExcludeOnly.Exclude);
			}

			[Test][Retry(2)]
			public void Given_the_Suits_key_is_not_selected_inCaseActivity_and_the_Suits_key_is_not_selected_in_FilterByHold__should_set_Suits_to_Include()
			{
				var input = CreateSubstantialListRequestModel();
				input.CaseActivity.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.SuitsKey, ""));

				var result = GetQueryModel(input);
				result.Suits.ShouldBeEqualTo(Option_IncludeExcludeOnly.Include);
			}

			[Test][Retry(2)]
			public void Given_the_Suits_key_is_not_selected_in_CaseActivity_and_the_Suits_key_is_selected_in_FilterByHold__should_set_Suits_to_Only()
			{
				var input = CreateSubstantialListRequestModel();
				input.CaseActivity.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.SuitsKey, ""));
				input.FilterByHold.SelectedValue = new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.SuitsKey, "");

				var result = GetQueryModel(input);
				result.Suits.ShouldBeEqualTo(Option_IncludeExcludeOnly.Only);
			}

			[Test][Retry(2)]
			public void Given_the_Suits_key_is_selected_in_CaseActivity__should_set_Suits_to_Exclude()
			{
				var input = CreateSubstantialListRequestModel();
				input.CaseActivity.Add(new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.SuitsKey, "", true));

				var result = GetQueryModel(input);
				result.Suits.ShouldBeEqualTo(Option_IncludeExcludeOnly.Exclude);
			}

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_set_ZeroDueAccounts_to_Include()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;

                var result = GetQueryModel(input);
                result.ZeroDueAccounts.ShouldBeEqualTo(Option_IncludeExclude.Include);
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_CannotOweAnyTaxesBefore()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.CannotOweAnyTaxesBefore = 2017;

                var result = GetQueryModel(input);
                result.CannotOweAnyTaxesBefore.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_CannotOweAnyTaxesAfter()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.CannotOweAnyTaxesAfter = 2017;

                var result = GetQueryModel(input);
                result.CannotOweAnyTaxesAfter.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_MostRecentTaxesMustBeAfter()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.MostRecentTaxesMustBeAfter = 2017;

                var result = GetQueryModel(input);
                result.MostRecentTaxesMustBeAfter.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_MustOweIn()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.MustOweIn.SelectedValue = new KeyValue(2017, null);

                var result = GetQueryModel(input);
                result.MustOweIn.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_TaxYearFrom()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.TaxYearFrom = 2017;

                var result = GetQueryModel(input);
                result.TaxYearFrom.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_TaxYearTo()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.TaxYearTo = 2017;

                var result = GetQueryModel(input);
                result.TaxYearTo.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_RealPropertyTypeCannotOweAnyTaxesBefore()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.RealPropertyTypeCannotOweAnyTaxesBefore = 2017;

                var result = GetQueryModel(input);
                result.RealPropertyTypeCannotOweAnyTaxesBefore.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_RealPropertyTypeMostRecentTaxesMustBeAfter()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.RealPropertyTypeMostRecentTaxesMustBeAfter = 2017;

                var result = GetQueryModel(input);
                result.RealPropertyTypeMostRecentTaxesMustBeAfter.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_PersonalPropertyTypeCannotOweAnyTaxesBefore()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.PersonalPropertyTypeCannotOweAnyTaxesBefore = 2017;

                var result = GetQueryModel(input);
                result.PersonalPropertyTypeCannotOweAnyTaxesBefore.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_PersonalPropertyTypeMostRecentTaxesMustBeAfter()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.PersonalPropertyTypeMostRecentTaxesMustBeAfter = 2017;

                var result = GetQueryModel(input);
                result.PersonalPropertyTypeMostRecentTaxesMustBeAfter.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_OilPropertyTypeCannotOweAnyTaxesBefore()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.OilPropertyTypeCannotOweAnyTaxesBefore = 2017;

                var result = GetQueryModel(input);
                result.OilPropertyTypeCannotOweAnyTaxesBefore.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_OilPropertyTypeMostRecentTaxesMustBeAfter()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.OilPropertyTypeMostRecentTaxesMustBeAfter = 2017;

                var result = GetQueryModel(input);
                result.OilPropertyTypeMostRecentTaxesMustBeAfter.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_MobileHomePropertyTypeCannotOweAnyTaxesBefore()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.MobileHomePropertyTypeCannotOweAnyTaxesBefore = 2017;

                var result = GetQueryModel(input);
                result.MobileHomePropertyTypeCannotOweAnyTaxesBefore.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_MobileHomePropertyTypeMostRecentTaxesMustBeAfter()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = 2017;

                var result = GetQueryModel(input);
                result.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_OtherPropertyTypeCannotOweAnyTaxesBefore()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.OtherPropertyTypeCannotOweAnyTaxesBefore = 2017;

                var result = GetQueryModel(input);
                result.OtherPropertyTypeCannotOweAnyTaxesBefore.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_OtherPropertyTypeMostRecentTaxesMustBeAfter()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.OtherPropertyTypeMostRecentTaxesMustBeAfter = 2017;

                var result = GetQueryModel(input);
                result.OtherPropertyTypeMostRecentTaxesMustBeAfter.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_UnknownPropertyTypeCannotOweAnyTaxesBefore()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.UnknownPropertyTypeCannotOweAnyTaxesBefore = 2017;

                var result = GetQueryModel(input);
                result.UnknownPropertyTypeCannotOweAnyTaxesBefore.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_ignore_UnknownPropertyTypeMostRecentTaxesMustBeAfter()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.UnknownPropertyTypeMostRecentTaxesMustBeAfter = 2017;

                var result = GetQueryModel(input);
                result.UnknownPropertyTypeMostRecentTaxesMustBeAfter.ShouldBeNull();
            }
            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_set_AccountsWithNoAttorneyFees_to_Include()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.ExcludeAccountsNotSubjectToAttorneyFees = true;

                var result = GetQueryModel(input);
                result.AccountsWithNoAttorneyFees.ShouldBeEqualTo(Option_IncludeExclude.Include);
            }
            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_set_NonDelinquent_to_Include()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.ExcludeNonDelinquentAccounts = true;

                var result = GetQueryModel(input);
                result.NonDelinquent.ShouldBeEqualTo(Option_IncludeExclude.Include);
            }
            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_NOT_selected_and_ExcludeAccountsNotSubjectToAttorneyFees_is_selected__should_set_AccountsWithNoAttorneyFees_to_Exclude()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = false;
                input.ExcludeAccountsNotSubjectToAttorneyFees = true;

                var result = GetQueryModel(input);
                result.AccountsWithNoAttorneyFees.ShouldBeEqualTo(Option_IncludeExclude.Exclude);
            }
            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected_and_ExcludeAccountsNotSubjectToAttorneyFees_is_NOT_selected__should_set_AccountsWithNoAttorneyFees_to_Include()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.ExcludeAccountsNotSubjectToAttorneyFees = false;

                var result = GetQueryModel(input);
                result.AccountsWithNoAttorneyFees.ShouldBeEqualTo(Option_IncludeExclude.Include);
            }
            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_NOT_selected_and_ExcludeNonDelinquentAccounts_is_selected__should_set_NonDelinquent_to_Exclude()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = false;
                input.ExcludeNonDelinquentAccounts = true;

                var result = GetQueryModel(input);
                result.NonDelinquent.ShouldBeEqualTo(Option_IncludeExclude.Exclude);
            }
            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected_and_ExcludeNonDelinquentAccounts_is_NOT_selected__should_set_NonDelinquent_to_Include()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.ExcludeNonDelinquentAccounts = false;

                var result = GetQueryModel(input);
                result.NonDelinquent.ShouldBeEqualTo(Option_IncludeExclude.Include);
            }
            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_selected__should_set_AmountDueRangeFrom_to_0()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = true;
                input.RangeFrom = 39;

                var result = GetQueryModel(input);
                result.AmountDueRangeFrom.ShouldBeEqualTo(0);
            }
            [Test][Retry(2)]
            public void Given_IncludeZeroDueAccounts_is_NOT_selected_and_RangeFrom_has_a_value__should_set_AmountDueRangeFrom_to_the_value_the_user_entered()
            {
                var input = CreateSubstantialListRequestModel();
                input.IncludeZeroDueAccounts = false;
                input.RangeFrom = 39;

                var result = GetQueryModel(input);
                result.AmountDueRangeFrom.ShouldBeEqualTo(input.RangeFrom);
            }
        }
	}
}