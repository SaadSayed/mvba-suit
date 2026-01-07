using System;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Validators;

namespace SuitSystem.Tests.Core.Domain.Validators
{
	[UsedImplicitly]
	public class SaleValidatorTests
	{
		[TestFixture]
		public class When_asked_to_validate_a_Sale : IntegrationTestBase
		{
			private County _anderson;
			private County _bastrop;
			private Notification _notification = new Notification();
			private Sale _sale;
			private SaleValidator _saleValidator;

			[Test][Retry(2)]
			public void Given_a_Anderson_county_case_with_Anderson_county_sale_working_set()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .Should(Return_empty_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Bastrop_county_case_with_Anderson_county_sale_working_set()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Bastrop_county_Case)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_Issue_date_day_greater_than_the_maximum_date_day__should_Issue_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Issue_date_day_greater_than_the_maximum_date_day)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_Issue_date_day_less_than_the_minimum_date_day__should_Issue_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Issue_date_day_less_than_the_minimum_date_day)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_Issue_date_month_greater_than_the_maximum_date_month__should_Issue_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Issue_date_month_greater_than_the_maximum_date_month)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_Issue_date_month_less_than_the_minimum_date_month__should_Issue_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Issue_date_month_less_than_the_minimum_date_month)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_invalid_issue_date_day_month_year_combination__should_return_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Invalid_issue_date_day_month_year_combination)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_invalid_return_date_day_month_year_combination__should_return_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Invalid_return_date_day_month_year_combination)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_issue_date_year_greater_than_the_maximum_date_year__should_return_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Issue_date_year_greater_than_the_maximum_date_year)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_issue_date_year_less_than_the_minimum_date_year__should_return_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Issue_date_year_less_than_the_minimum_date_year)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_return_date_day_greater_than_the_maximum_date_day__should_return_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Return_date_day_greater_than_the_maximum_date_day)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_return_date_day_less_than_the_minimum_date_day__should_return_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Return_date_day_less_than_the_minimum_date_day)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_return_date_month_greater_than_the_maximum_date_month__should_return_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Return_date_month_greater_than_the_maximum_date_month)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_return_date_month_less_than_the_minimum_date_month__should_return_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Return_date_month_less_than_the_minimum_date_month)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_return_date_year_greater_than_the_maximum_date_year__should_return_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Return_date_year_greater_than_the_maximum_date_year)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_return_date_year_less_than_the_minimum_date_year__should_return_an_Error()
			{
				Test.Given(_saleValidator)
				    .When(Asked_to_validate)
				    .With(Anderson_county_Sale_working_set)
				    .With(Anderson_county_Case)
				    .With(Return_date_year_less_than_the_minimum_date_year)
				    .Should(Return_an_error_notification)
				    .Verify();
			}

			private void AddCaseToSale(County filingCounty)
			{
				_sale.Cases.Add(new SaleCase
					                {
						                Case = new Case
							                       {
								                       FilingCounty = filingCounty
							                       }
					                });
			}

			private void Anderson_county_Case()
			{
				AddCaseToSale(_anderson);
			}

			private void Anderson_county_Sale_working_set()
			{
				_sale = new Sale
					        {
						        County = _anderson,
								SaleDate = DateTime.Now,
						        SaleType = SaleType.CatalogOnly
					        };
			}

			private void Asked_to_validate()
			{
				_saleValidator.Validate(_sale, _notification);
			}

			private void Bastrop_county_Case()
			{
				AddCaseToSale(_bastrop);
			}

			protected override void Before_Each_Test()
			{
				_saleValidator = IoCUtility.GetInstance<SaleValidator>();

				_sale = new Sale();

				_anderson = new County
					            {
						            Name = "Anderson"
					            };
				_bastrop = new County
					           {
						           Name = "Bastrop"
					           };
			}

			private void Invalid_issue_date_day_month_year_combination()
			{
				_sale.IssueDay = 35;
				_sale.IssueMonth = 1;
				_sale.IssueYear = SuitSystem.Core.Constants.Years.MaxDateYear - 1;
			}

			private void Invalid_return_date_day_month_year_combination()
			{
				_sale.ReturnDay = 35;
				_sale.ReturnMonth = 1;
				_sale.ReturnYear = SuitSystem.Core.Constants.Years.MaxDateYear - 1;
			}

			private void Issue_date_day_greater_than_the_maximum_date_day()
			{
				_sale.IssueDay = 35;
			}

			private void Issue_date_day_less_than_the_minimum_date_day()
			{
				_sale.IssueDay = 0;
			}

			private void Issue_date_month_greater_than_the_maximum_date_month()
			{
				_sale.IssueMonth = 13;
			}

			private void Issue_date_month_less_than_the_minimum_date_month()
			{
				_sale.IssueMonth = 0;
			}

			private void Issue_date_year_greater_than_the_maximum_date_year()
			{
				_sale.IssueYear = SuitSystem.Core.Constants.Years.MaxDateYear + 1;
			}

			private void Issue_date_year_less_than_the_minimum_date_year()
			{
				_sale.IssueYear = SuitSystem.Core.Constants.Years.MinDateYear - 1;
			}

			private void Return_an_error_notification()
			{
				_notification.IsValid.ShouldBeFalse();
			}

			private void Return_date_day_greater_than_the_maximum_date_day()
			{
				_sale.ReturnDay = 35;
			}

			private void Return_date_day_less_than_the_minimum_date_day()
			{
				_sale.ReturnDay = 0;
			}

			private void Return_date_month_greater_than_the_maximum_date_month()
			{
				_sale.ReturnMonth = 13;
			}

			private void Return_date_month_less_than_the_minimum_date_month()
			{
				_sale.ReturnMonth = 0;
			}

			private void Return_date_year_greater_than_the_maximum_date_year()
			{
				_sale.ReturnYear = SuitSystem.Core.Constants.Years.MaxDateYear + 1;
			}

			private void Return_date_year_less_than_the_minimum_date_year()
			{
				_sale.ReturnYear = SuitSystem.Core.Constants.Years.MinDateYear - 1;
			}

			private void Return_empty_notification()
			{
				_notification.IsValid.ShouldBeTrue();
			}
		}
	}
}