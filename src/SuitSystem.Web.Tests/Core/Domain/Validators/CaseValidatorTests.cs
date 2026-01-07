using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Validators;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Core.Domain.Validators
{
	[UsedImplicitly]
	public class CaseValidatorTests
	{
		[TestFixture]
		public class When_asked_to_validate_a_case : SubcutaneousIntegrationTestBase
		{
			private Case _case;
			private SuitCaseValidator _caseValidator;
			private Notification _notification;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_notification = new Notification();
				var mediator = IoCUtility.GetInstance<IMediator>();
				_caseValidator = new SuitCaseValidator(mediator);

				_case = new Case
					{
						Id = 1
					};
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_non_null_cause_number_and_null_court_number()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_non_null_cause_number_and_null_court_number)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_non_null_cause_number_and_null_file_date()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_non_null_cause_number_and_null_file_date)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_non_null_cause_number_and_null_file_date_and_null_court_number()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_non_null_cause_number_and_null_file_date_and_null_court_number)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_non_null_file_date_and_null_cause_number()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_non_null_file_date_and_null_cause_number)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_non_null_file_date_and_null_cause_number_and_null_court_number()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_non_null_file_date_and_null_cause_number_and_null_court_number)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_non_null_file_date_and_null_court_number()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_non_null_file_date_and_null_court_number)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_non_null_judgment_date_and_null_file_date()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_non_null_judgment_date_and_null_file_date)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_sale_should_be_able_to_save_the_case_without_changing_county()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_a_sale)
					.With(Same_county)
					.Should(Return_empty_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_sale_should_not_be_able_to_change_county()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_a_sale)
					.With(New_county)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_file_date_year_less_than_1900()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_file_date_year_less_than_1900)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_judgment_date_year_less_than_1900()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_judgment_date_year_less_than_1900)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_last_petition_amended_date_year_less_than_1900()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_last_petition_amended_date_year_less_than_1900)
					.Should(Return_an_error_notification)
					.Verify();
			}
			[Test][Retry(2)]
			public void Given_a_case_with_last_intervention_amended_date_year_less_than_1900()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate)
					.With(Case_with_last_intervention_amended_date_year_less_than_1900)
					.Should(Return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_different_entity()
			{
				Test.Given(_caseValidator)
					.When(Asked_to_validate_non_case_entity)
					.With(Non_case_entity)
					.Should(Return_empty_notification)
					.Verify();
			}

			private void Asked_to_validate()
			{
				_caseValidator.Validate(_case, _notification);
			}

			private void Asked_to_validate_non_case_entity()
			{
				_caseValidator.Validate(new Defendant(), _notification);
			}

			private void Case_with_a_sale()
			{
				_case.CauseNumber = "C1234";
				var county = new County
					{
						Id = 1,
						Name = "Anderson"
					};
				_case.FilingCounty = county;
				_case.FileDate = new DateTime(2011, 5, 16);
				_case.FilingCourt = new StateCourt
					{
						Id = 3,
						CourtType = CourtType.CountyCourtAtLaw
					};
				_case.JudgmentDate = new DateTime(2011, 5, 16);
				var tract = new Tract
					{
						Id = 2,
						AccountNumber = "A1234"
					};
				_case.Tracts.Add(tract);
				var sale = new Sale
					{
						Id = 1,
						County = county,
						SaleType = SaleType.CatalogOnly
					};
				sale.AddCase(_case);

				var saleCase = sale.Cases.First();
				var field = typeof(Case).GetField("_saleCases", BindingFlags.NonPublic | BindingFlags.Instance);
                Debug.Assert(!(field is null));
                var list = (IList<SaleCase>)field.GetValue(saleCase.Case);
				if (list is null)
				{
					list = new List<SaleCase>();
					field.SetValue(saleCase.Case, list);
				}
				list.Add(saleCase);
			}

			private void Case_with_file_date_year_less_than_1900()
			{
				_case.FileDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(1898);
			}

			private void Case_with_judgment_date_year_less_than_1900()
			{
				_case.JudgmentDate = new DateTime(1899, 2, 1);
			}

			private void Case_with_last_petition_amended_date_year_less_than_1900()
			{
				_case.LatestPetitionAmendFileDate = new DateTime(1899, 2, 1);
			}
			private void Case_with_last_intervention_amended_date_year_less_than_1900()
			{
				_case.LatestInterventionAmendFileDate = new DateTime(1899, 2, 1);
			}

			private void Case_with_non_null_cause_number_and_null_court_number()
			{
				_case.CauseNumber = "C1234";
				_case.FileDate = new DateTime(2011, 5, 16);
			}

			private void Case_with_non_null_cause_number_and_null_file_date()
			{
				_case.CauseNumber = "C1234";
				_case.FilingCourt = new StateCourt();
			}

			private void Case_with_non_null_cause_number_and_null_file_date_and_null_court_number()
			{
				_case.CauseNumber = "C1234";
			}

			private void Case_with_non_null_file_date_and_null_cause_number()
			{
				_case.FileDate = new DateTime(2011, 5, 16);
				_case.FilingCourt = new StateCourt();
			}

			private void Case_with_non_null_file_date_and_null_cause_number_and_null_court_number()
			{
				_case.FileDate = new DateTime(2011, 5, 16);
			}

			private void Case_with_non_null_file_date_and_null_court_number()
			{
				_case.FileDate = new DateTime(2011, 5, 16);
				_case.CauseNumber = "C1234";
			}

			private void Case_with_non_null_judgment_date_and_null_file_date()
			{
				_case.JudgmentDate = new DateTime(2011, 5, 16);
			}

			private void New_county()
			{
				_case.FilingCounty = new County
					{
						Id = 2,
						Name = "Hays"
					};
			}

			private static void Non_case_entity()
			{
			}

			private void Return_an_error_notification()
			{
				_notification.IsValid.ShouldBeFalse();
			}

			private void Return_empty_notification()
			{
				_notification.IsValid.ShouldBeTrue();
			}

			private void Same_county()
			{
				_case.FilingCounty = new County
					{
						Id = 1,
						Name = "Anderson"
					};
			}
		}
	}
}