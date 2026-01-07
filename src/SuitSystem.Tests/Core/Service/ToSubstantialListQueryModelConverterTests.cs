using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

using Hold = SuitSystem.Core.Domain.Hold;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class ToSubstantialListQueryModelConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_MassMailReportOptions : IntegrationTestBase
		{
			private ConvertToSubstantialListQueryModel _converter;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_converter = IoCUtility.GetInstance<ConvertToSubstantialListQueryModel>();
			}

			private static MassMailReportOptions CreateMassMailReportOptions()
			{
				return new MassMailReportOptions
				{
					AccountsWithNoAttorneyFees = IncludeExcludeOptions.Include.Key,
					AmountType = AmountType.BaseTax.Key,
					Bankruptcies = IncludeExcludeOnly.Only.Key,
					CanceledTaxRecords = IncludeExcludeOptions.Include.Key,
					CurrentYearRequirement = MustMustNotMay.May.Key,
					HalfPays = IncludeExcludeOnly.Only.Key,
					InsolventTaxRecords = IncludeExcludeOnly.Only.Key,
					InvalidNames = IncludeExcludeOptions.Include.Key,
					Judgments = IncludeExcludeOnly.Only.Key,
					NonDelinquent = IncludeExcludeOptions.Include.Key,
					PaidTaxRecords = IncludeExcludeOptions.Include.Key,
					PriorYearRequirement = MustMustNotMay.May.Key,
					QuarterPays = IncludeExcludeOptions.Include.Key,
					Returns = IncludeExcludeOnly.Only.Key,
					Suits = IncludeExcludeOnly.Only.Key,
					TaxRecordFilterType = TaxYearFilterType.PriorToCurrentYear.Key,
					ZeroDueAccounts = IncludeExcludeOptions.Include.Key
				};
			}

			[Test][Retry(2)]
			public void Given_a_currentYear_set_to_2017__should_transfer_to_the_query_model()
			{
				const int currentYear = 2017;
				var options = CreateMassMailReportOptions();
				options.CurrentYear = currentYear;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.CurrentYear.ShouldBeEqualTo(currentYear);
			}

			[Test][Retry(2)]
			public void Given_a_jurisdiction__should_transfer_it_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();

				var jurisdiction = new Jurisdiction
				{
					Id = 1231
				};
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.Jurisdiction.ShouldBeSameInstanceAs(jurisdiction);
			}

			[Test][Retry(2)]
			public void Given_AccountsWithNoAttorneyFees_set_to__exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Exclude;
				var options = CreateMassMailReportOptions();
				options.AccountsWithNoAttorneyFees = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.AccountsWithNoAttorneyFees.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_AccountsWithNoAttorneyFees_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Include;
				var options = CreateMassMailReportOptions();
				options.AccountsWithNoAttorneyFees = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.AccountsWithNoAttorneyFees.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_AmountDueRangeFrom_set_to__0__should_transfer_to_the_query_model()
			{
				const decimal expected = 0;
				var options = CreateMassMailReportOptions();
				options.AmountDueRangeFrom = expected;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.AmountDueRangeFrom.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_AmountDueRangeFrom_set_to__5__should_transfer_to_the_query_model()
			{
				const decimal expected = 5;
				var options = CreateMassMailReportOptions();
				options.AmountDueRangeFrom = expected;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.AmountDueRangeFrom.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_AmountDueRangeTo_set_to__0__should_transfer_to_the_query_model()
			{
				const decimal expected = 0;
				var options = CreateMassMailReportOptions();
				options.AmountDueRangeTo = expected;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.AmountDueRangeTo.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_AmountDueRangeTo_set_to__5__should_transfer_to_the_query_model()
			{
				const decimal expected = 5;
				var options = CreateMassMailReportOptions();
				options.AmountDueRangeTo = expected;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.AmountDueRangeTo.ShouldBeEqualTo(expected);
			}

			[Test][Retry(2)]
			public void Given_AmountType_set_to__baseTax__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.AmountType = AmountType.BaseTax.Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.AmountType.ShouldBeEqualTo(AmountType.BaseTax);
			}

			[Test][Retry(2)]
			public void Given_AmountType_set_to__totalDue__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.AmountType = AmountType.TotalDue.Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.AmountType.ShouldBeEqualTo(AmountType.TotalDue);
			}

			[Test][Retry(2)]
			public void Given_Bankruptcies_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Exclude;
				var options = CreateMassMailReportOptions();
				options.Bankruptcies = IncludeExcludeOptions.GetFor(input).Key;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.Bankruptcies.ShouldBeEqualTo(Option_IncludeExcludeOnly.Exclude);
			}

			[Test][Retry(2)]
			public void Given_Bankruptcies_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Include;
				var options = CreateMassMailReportOptions();
				options.Bankruptcies = IncludeExcludeOptions.GetFor(input).Key;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.Bankruptcies.ShouldBeEqualTo(Option_IncludeExcludeOnly.Include);
			}

			[Test][Retry(2)]
			public void Given_calculation_month_and_year__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.CalculationMonth = 11;
				options.CalculationYear = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.TaxCalculationMonth.ShouldBeEqualTo(11);
				queryModel.TaxCalculationYear.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_CanceledTaxRecords_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Exclude;
				var options = CreateMassMailReportOptions();
				options.CanceledTaxRecords = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.CanceledTaxRecords.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_CanceledTaxRecords_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Include;
				var options = CreateMassMailReportOptions();
				options.CanceledTaxRecords = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.CanceledTaxRecords.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_CurrentYearRequirement_set_to__May__and_CurrentYear_is__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.CurrentYearRequirement = MustMustNotMay.May.Key;
				options.CurrentYear = 2017;
				options.SpecificYearSelection = true;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.MustOweIn.ShouldBeNull();
				queryModel.CannotOweIn.ShouldBeNull();
				queryModel.CannotOweAnyTaxesBefore.ShouldBeNull();
				queryModel.MustOweTaxesBefore.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_CurrentYearRequirement_set_to__Must__and_CurrentYear_is__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.CurrentYearRequirement = MustMustNotMay.Must.Key;
				options.CurrentYear = 2017;
				options.SpecificYearSelection = true;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.MustOweIn.ShouldBeEqualTo(2017);
				queryModel.CannotOweIn.ShouldBeNull();
				queryModel.CannotOweAnyTaxesBefore.ShouldBeNull();
				queryModel.MustOweTaxesBefore.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_CurrentYearRequirement_set_to__MustNot__and_CurrentYear_is__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.CurrentYearRequirement = MustMustNotMay.MustNot.Key;
				options.CurrentYear = 2017;
				options.SpecificYearSelection = true;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.CannotOweIn.ShouldBeEqualTo(2017);
				queryModel.MustOweIn.ShouldBeNull();
				queryModel.MustOweTaxesBefore.ShouldBeNull();
				queryModel.CannotOweAnyTaxesBefore.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_HalfPayType_set_to__Accounts__should_transfer_to_the_query_model()
            {
                var input = AccountsOrTaxRecords.Accounts.Key;
                var options = CreateMassMailReportOptions();
                options.HalfPayType = AccountsOrTaxRecords.GetFor(input).Key;

                var jurisdiction = new Jurisdiction();
                var holds = new List<Hold>();
                var queryModel = _converter.Convert(options, jurisdiction, holds);
                queryModel.HalfPayType.ShouldBeEqualTo(AccountsOrTaxRecords.Accounts);
            }

            [Test][Retry(2)]
            public void Given_HalfPayType_set_to__TaxRecords__should_transfer_to_the_query_model()
            {
                var input = AccountsOrTaxRecords.TaxRecords.Key;
                var options = CreateMassMailReportOptions();
                options.HalfPayType = AccountsOrTaxRecords.GetFor(input).Key;

                var jurisdiction = new Jurisdiction();
                var holds = new List<Hold>();
                var queryModel = _converter.Convert(options, jurisdiction, holds);
                queryModel.HalfPayType.ShouldBeEqualTo(AccountsOrTaxRecords.TaxRecords);
            }

            [Test][Retry(2)]
			public void Given_HalfPays_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Exclude;
				var options = CreateMassMailReportOptions();
				options.HalfPays = IncludeExcludeOnly.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.HalfPays.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_HalfPays_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Include;
				var options = CreateMassMailReportOptions();
				options.HalfPays = IncludeExcludeOnly.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.HalfPays.ShouldBeEqualTo(input);
            }

            [Test][Retry(2)]
            public void Given_HalfPays_set_to__Only__should_transfer_to_the_query_model()
            {
                const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Only;
                var options = CreateMassMailReportOptions();
                options.HalfPays = IncludeExcludeOnly.GetFor(input).Key;

                var jurisdiction = new Jurisdiction();
                var holds = new List<Hold>();
                var queryModel = _converter.Convert(options, jurisdiction, holds);
                queryModel.HalfPays.ShouldBeEqualTo(input);
            }

            [Test][Retry(2)]
			public void Given_HoldKeys__should_transfer_all_holds_other_than_those_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.HoldKeys = new List<string>
				{
					"a",
					"b"
				};

				var jurisdiction = new Jurisdiction();
				var holds = new[] { "a", "b", "c", "d", "e" }
					.Select(x => new Hold
					{
						Name = x,
                        Key = Hold.CreateKey(x)
					})
					.ToList();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.ExcludedHoldKeys.Contains("a").ShouldBeFalse();
				queryModel.ExcludedHoldKeys.Contains("b").ShouldBeFalse();
				queryModel.ExcludedHoldKeys.Contains("c").ShouldBeTrue();
				queryModel.ExcludedHoldKeys.Contains("d").ShouldBeTrue();
				queryModel.ExcludedHoldKeys.Contains("e").ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_InsolventTaxRecords_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Exclude;
				var options = CreateMassMailReportOptions();
				options.InsolventTaxRecords = IncludeExcludeOnly.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.InsolventTaxRecords.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_InsolventTaxRecords_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Include;
				var options = CreateMassMailReportOptions();
				options.InsolventTaxRecords = IncludeExcludeOnly.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.InsolventTaxRecords.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_InvalidNames_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Exclude;
				var options = CreateMassMailReportOptions();
				options.InvalidNames = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.InvalidNames.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_InvalidNames_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Include;
				var options = CreateMassMailReportOptions();
				options.InvalidNames = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.InvalidNames.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_Judgments_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Exclude;
				var options = CreateMassMailReportOptions();
				options.Judgments = IncludeExcludeOnly.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.Judgments.ShouldBeEqualTo(Option_IncludeExcludeOnly.Exclude);
			}

			[Test][Retry(2)]
			public void Given_Judgments_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Include;
				var options = CreateMassMailReportOptions();
				options.Judgments = IncludeExcludeOnly.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.Judgments.ShouldBeEqualTo(Option_IncludeExcludeOnly.Include);
			}

			[Test][Retry(2)]
			public void Given_no_PropertyTypes__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.PropertyTypes = new List<string>();

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.PropertyTypes.ShouldBeEmpty();
			}

			[Test][Retry(2)]
			public void Given_no_SubjurisdictionKeys__Should_set_SelectSubjurisdictions_to_false()
			{
				var options = CreateMassMailReportOptions();
				options.SubjurisdictionKeys = new List<string>();

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.SelectSubjurisdictions.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Exclude;
				var options = CreateMassMailReportOptions();
				options.NonDelinquent = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.NonDelinquent.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_NonDelinquent_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Include;
				var options = CreateMassMailReportOptions();
				options.NonDelinquent = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.NonDelinquent.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_null_PropertyTypes__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.PropertyTypes = null;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.PropertyTypes.ShouldBeEmpty();
			}

			[Test][Retry(2)]
			public void Given_null_SubjurisdictionKeys__Should_set_SelectSubjurisdictions_to_false()
			{
				var options = CreateMassMailReportOptions();
				options.SubjurisdictionKeys = null;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.SelectSubjurisdictions.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_PaidTaxRecords_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Exclude;
				var options = CreateMassMailReportOptions();
				options.PaidTaxRecords = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.PaidTaxRecords.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_PaidTaxRecords_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Include;
				var options = CreateMassMailReportOptions();
				options.PaidTaxRecords = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.PaidTaxRecords.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_PriorYearRequirement_set_to__May__and_CurrentYear_is__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.PriorYearRequirement = MustMustNotMay.May.Key;
				options.CurrentYear = 2017;
				options.SpecificYearSelection = true;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.MustOweTaxesBefore.ShouldBeNull();
				queryModel.MustOweIn.ShouldBeNull();
				queryModel.CannotOweIn.ShouldBeNull();
				queryModel.CannotOweAnyTaxesBefore.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_PriorYearRequirement_set_to__Must__and_CurrentYear_is__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.PriorYearRequirement = MustMustNotMay.Must.Key;
				options.CurrentYear = 2017;
				options.SpecificYearSelection = true;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.MustOweTaxesBefore.ShouldBeEqualTo(2017);
				queryModel.MustOweIn.ShouldBeNull();
				queryModel.CannotOweIn.ShouldBeNull();
				queryModel.CannotOweAnyTaxesBefore.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_PriorYearRequirement_set_to__MustNot__and_CurrentYear_is__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.PriorYearRequirement = MustMustNotMay.MustNot.Key;
				options.CurrentYear = 2017;
				options.SpecificYearSelection = true;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.CannotOweAnyTaxesBefore.ShouldBeEqualTo(2017);
				queryModel.MustOweIn.ShouldBeNull();
				queryModel.CannotOweIn.ShouldBeNull();
				queryModel.MustOweTaxesBefore.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesBefore_set_to__2018_and_PriorYearRequirement_set_to__MustNot__and_CurrentYear_is__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.PriorYearRequirement = MustMustNotMay.MustNot.Key;
				options.CurrentYear = 2017;
				options.SpecificYearSelection = true;
				options.CannotOweAnyTaxesBefore = 2018;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.CannotOweAnyTaxesBefore.ShouldBeEqualTo(2018);
				queryModel.MustOweIn.ShouldBeNull();
				queryModel.CannotOweIn.ShouldBeNull();
				queryModel.MustOweTaxesBefore.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesBefore_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.CannotOweAnyTaxesBefore = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.CannotOweAnyTaxesBefore.ShouldBeEqualTo(2017);
				queryModel.MustOweIn.ShouldBeNull();
				queryModel.CannotOweIn.ShouldBeNull();
				queryModel.MustOweTaxesBefore.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesAfter_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.CannotOweAnyTaxesAfter = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.CannotOweAnyTaxesAfter.ShouldBeEqualTo(2017);
				queryModel.MustOweIn.ShouldBeNull();
				queryModel.CannotOweIn.ShouldBeNull();
				queryModel.MustOweTaxesBefore.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_MostRecentTaxesMustBeAfter_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.MostRecentTaxesMustBeAfter = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.MostRecentTaxesMustBeAfter.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_RealPropertyTypeCannotOweAnyTaxesBefore_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.RealPropertyTypeCannotOweAnyTaxesBefore = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.RealPropertyTypeCannotOweAnyTaxesBefore.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_RealPropertyTypeMostRecentTaxesMustBeAfter_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.RealPropertyTypeMostRecentTaxesMustBeAfter = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_PersonalPropertyTypeCannotOweAnyTaxesBefore_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.PersonalPropertyTypeCannotOweAnyTaxesBefore = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_PersonalPropertyTypeMostRecentTaxesMustBeAfter_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.PersonalPropertyTypeMostRecentTaxesMustBeAfter = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_OilPropertyTypeCannotOweAnyTaxesBefore_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.OilPropertyTypeCannotOweAnyTaxesBefore = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.OilPropertyTypeCannotOweAnyTaxesBefore.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_OilPropertyTypeMostRecentTaxesMustBeAfter_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.OilPropertyTypeMostRecentTaxesMustBeAfter = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_OtherPropertyTypeCannotOweAnyTaxesBefore_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.OtherPropertyTypeCannotOweAnyTaxesBefore = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_OtherPropertyTypeMostRecentTaxesMustBeAfter_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.OtherPropertyTypeMostRecentTaxesMustBeAfter = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter.ShouldBeEqualTo(2017);
			}
			[Test][Retry(2)]
			public void Given_UnknownPropertyTypeCannotOweAnyTaxesBefore_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.UnknownPropertyTypeCannotOweAnyTaxesBefore = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_UnknownPropertyTypeMostRecentTaxesMustBeAfter_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.UnknownPropertyTypeMostRecentTaxesMustBeAfter = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_MobileHomePropertyTypeCannotOweAnyTaxesBefore_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.MobileHomePropertyTypeCannotOweAnyTaxesBefore = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_MobileHomePropertyTypeMostRecentTaxesMustBeAfter_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = 2017;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_PropertyTypes__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.PropertyTypes = new List<string>
				{
					PropertyAccountType.Real.Key
				};

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.PropertyTypes.Count.ShouldBeEqualTo(1);
				queryModel.PropertyTypes[0].ShouldBeEqualTo(PropertyAccountType.Real.Key);
			}

            [Test][Retry(2)]
            public void Given_QuarterPayType_set_to__Accounts__should_transfer_to_the_query_model()
            {
                var input = AccountsOrTaxRecords.Accounts.Key;
                var options = CreateMassMailReportOptions();
                options.QuarterPayType = AccountsOrTaxRecords.GetFor(input).Key;

                var jurisdiction = new Jurisdiction();
                var holds = new List<Hold>();
                var queryModel = _converter.Convert(options, jurisdiction, holds);
                queryModel.QuarterPayType.ShouldBeEqualTo(AccountsOrTaxRecords.Accounts);
            }

            [Test][Retry(2)]
            public void Given_QuarterPayType_set_to__TaxRecords__should_transfer_to_the_query_model()
            {
                var input = AccountsOrTaxRecords.TaxRecords.Key;
                var options = CreateMassMailReportOptions();
                options.QuarterPayType = AccountsOrTaxRecords.GetFor(input).Key;

                var jurisdiction = new Jurisdiction();
                var holds = new List<Hold>();
                var queryModel = _converter.Convert(options, jurisdiction, holds);
                queryModel.QuarterPayType.ShouldBeEqualTo(AccountsOrTaxRecords.TaxRecords);
            }

            [Test][Retry(2)]
			public void Given_QuarterPays_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Include;
				var options = CreateMassMailReportOptions();
				options.QuarterPays = IncludeExcludeOnly.GetFor(input).Key;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.QuarterPays.ShouldBeEqualTo(input);
            }

            [Test][Retry(2)]
            public void Given_QuarterPays_set_to__Exclude__should_transfer_to_the_query_model()
            {
                const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Exclude;
                var options = CreateMassMailReportOptions();
                options.QuarterPays = IncludeExcludeOnly.GetFor(input).Key;
                var jurisdiction = new Jurisdiction();
                var holds = new List<Hold>();
                var queryModel = _converter.Convert(options, jurisdiction, holds);
                queryModel.QuarterPays.ShouldBeEqualTo(input);
            }

            [Test][Retry(2)]
            public void Given_QuarterPays_set_to__Only__should_transfer_to_the_query_model()
            {
                const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Only;
                var options = CreateMassMailReportOptions();
                options.QuarterPays = IncludeExcludeOnly.GetFor(input).Key;
                var jurisdiction = new Jurisdiction();
                var holds = new List<Hold>();
                var queryModel = _converter.Convert(options, jurisdiction, holds);
                queryModel.QuarterPays.ShouldBeEqualTo(input);
            }

            [Test][Retry(2)]
			public void Given_Returns_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Exclude;
				var options = CreateMassMailReportOptions();
				options.Returns = IncludeExcludeOnly.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.Returns.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_Returns_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Include;
				var options = CreateMassMailReportOptions();
				options.Returns = IncludeExcludeOnly.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.Returns.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_false__Should_set_SelectSubjurisdictions_to_false()
			{
				var options = CreateMassMailReportOptions();
				options.SelectSubjurisdictions = false;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.SelectSubjurisdictions.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_SelectSubjurisdictions_is_true__Should_set_SelectSubjurisdictions_to_true()
			{
				var options = CreateMassMailReportOptions();
				options.SelectSubjurisdictions = true;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.SelectSubjurisdictions.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_SpecificYearSelection_set_to__false__should_not_transfer_specific_year_selections_to_the_query_model__Must_version()
			{
				var options = CreateMassMailReportOptions();
				options.CurrentYearRequirement = MustMustNotMay.Must.Key;
				options.PriorYearRequirement = MustMustNotMay.Must.Key;
				options.CurrentYear = 2017;
				options.SpecificYearSelection = false;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.MustOweIn.ShouldBeNull();
				queryModel.MustOweTaxesBefore.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_SpecificYearSelection_set_to__false__should_not_transfer_specific_year_selections_to_the_query_model__MustNot_version()
			{
				var options = CreateMassMailReportOptions();
				options.CurrentYearRequirement = MustMustNotMay.MustNot.Key;
				options.PriorYearRequirement = MustMustNotMay.MustNot.Key;
				options.CurrentYear = 2017;
				options.SpecificYearSelection = false;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.CannotOweIn.ShouldBeNull();
				queryModel.CannotOweAnyTaxesBefore.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Suits_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Exclude;
				var options = CreateMassMailReportOptions();
				options.Suits = IncludeExcludeOnly.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.Suits.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_Suits_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Include;
				var options = CreateMassMailReportOptions();
				options.Suits = IncludeExcludeOnly.GetFor(input).Key;
				var jurisdiction = new Jurisdiction();

				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.Suits.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_TaxRecordFilterType_set_to__all__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.TaxRecordFilterType = TaxYearFilterType.All.Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.TaxRecordFilterType.ShouldBeEqualTo(TaxYearFilterType.All);
			}

			[Test][Retry(2)]
			public void Given_TaxRecordFilterType_set_to__forCurrentYear__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.TaxRecordFilterType = TaxYearFilterType.ForCurrentYear.Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.TaxRecordFilterType.ShouldBeEqualTo(TaxYearFilterType.ForCurrentYear);
			}

			[Test][Retry(2)]
			public void Given_YearRangeFrom_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.YearRangeFrom = 2017;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.YearRangeFrom.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_YearRangeFrom_set_to__null__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.YearRangeFrom = null;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.YearRangeFrom.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_YearRangeTo_set_to__2017__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.YearRangeTo = 2017;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.YearRangeTo.ShouldBeEqualTo(2017);
			}

			[Test][Retry(2)]
			public void Given_YearRangeTo_set_to__null__should_transfer_to_the_query_model()
			{
				var options = CreateMassMailReportOptions();
				options.YearRangeTo = null;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.YearRangeTo.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Exclude;
				var options = CreateMassMailReportOptions();
				options.ZeroDueAccounts = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.ZeroDueAccounts.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_ZeroDueAccounts_set_to__Include__should_transfer_to_the_query_model()
			{
				const Option_IncludeExclude input = Option_IncludeExclude.Include;
				var options = CreateMassMailReportOptions();
				options.ZeroDueAccounts = IncludeExcludeOptions.GetFor(input).Key;

				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.ZeroDueAccounts.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void GivenQuarterPayAccounts_set_to__Exclude__should_transfer_to_the_query_model()
			{
				const Option_IncludeExcludeOnly input = Option_IncludeExcludeOnly.Exclude;
				var options = CreateMassMailReportOptions();
				options.QuarterPays = IncludeExcludeOnly.GetFor(input).Key;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.QuarterPays.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_CalculationYear_is_current_year_and_CalculationMonth_is_current_month__Should_set_CurrentCalculationMonth_to_true()
			{
				var options = CreateMassMailReportOptions();
				var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDate();
				options.CalculationYear = currentDate.Year;
				options.CalculationMonth = currentDate.Month;
				var jurisdiction = new Jurisdiction();
				var holds = new List<Hold>();
				var queryModel = _converter.Convert(options, jurisdiction, holds);
				queryModel.CalculateTaxesForCurrentMonth.ShouldBeTrue();
			}
		}
	}
}