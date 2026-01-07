using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Statistics
{
	[UsedImplicitly]
	[TestFixture]
	public class StatisticCreationTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Given_Citation_with_case_having_1_PropertyAccount_having_1_TractTaxRecord()
		{
			const decimal baseTax = 272.28m;
			const decimal totalDue = 418.21m;
			var taxCalculationMonth = 5; // "May"
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			DefendantAngularModel defendant = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendant = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.Citation)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.CitationsFor.Add(new KeyValue(defendant.Id, defendant.Name)))
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(1);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(baseTax);
			first.TotalDue.ShouldBeEqualTo(totalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Citation_with_case_having_1_PropertyAccount_having_2_TractTaxRecords_in_different_Subjurisdictions_for_same_year()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 1978.01m;
			const int taxYear = 2009;
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			DefendantAngularModel defendant = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(TestObjects.GetNewSubjurisdiction().Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendant = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.Citation)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.CitationsFor.Add(new KeyValue(defendant.Id, defendant.Name)))
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Citation_with_case_having_1_PropertyAccount_having_2_TractTaxRecords_in_the_same_Subjurisdiction_for_different_years()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 2163.46m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2008;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			DefendantAngularModel defendant = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendant = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.Citation)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.CitationsFor.Add(new KeyValue(defendant.Id, defendant.Name)))
				.Generate();

			var result = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();
			result.Count.ShouldBeEqualTo(1);
			var first = result.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Citation_with_case_having_2_PropertyAccounts_each_having_1_TractTaxRecord_in_different_Subjurisdictions_for_different_years()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 2163.46m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2008;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			DefendantAngularModel defendant = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.GotoTract()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendant = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.Citation)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.CitationsFor.Add(new KeyValue(defendant.Id, defendant.Name)))
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Citation_with_case_having_2_PropertyAccounts_each_having_1_TractTaxRecord_in_different_Subjurisdictions_for_same_year()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 1978.01m;
			const int taxYear = 2009;
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			DefendantAngularModel defendant = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.GotoTract()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendant = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.Citation)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.CitationsFor.Add(new KeyValue(defendant.Id, defendant.Name)))
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Citation_with_case_having_2_PropertyAccounts_each_having_1_TractTaxRecord_in_the_same_Subjurisdiction_for_different_years()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 2163.46m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2008;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			DefendantAngularModel defendant = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.GotoTract()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendant = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.Citation)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.CitationsFor.Add(new KeyValue(defendant.Id, defendant.Name)))
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Citation_with_case_having_2_PropertyAccounts_each_having_1_TractTaxRecord_in_the_same_Subjurisdiction_for_same_year()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 1978.01m;
			const int taxYear = 2009;
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			DefendantAngularModel defendant = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.GotoTract()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendant = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.Citation)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.CitationsFor.Add(new KeyValue(defendant.Id, defendant.Name)))
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Citation_with_case_having_2_PropertyAccounts_having_4_TractTaxRecords_in_2_different_Subjurisdictions_for_different_years()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 1978.01m;
			const decimal thirdBaseTax = 289.55m;
			const decimal thirdTotalDue = 376.27m;
			const decimal fourthBaseTax = 1242.78m;
			const decimal fourthTotalDue = 1614.99m;

			const decimal fifthBaseTax = 43.39m;
			const decimal fifthTotalDue = 66.65m;
			const decimal sixthBaseTax = 237.98m;
			const decimal sixthTotalDue = 365.54m;
			const decimal seventhBaseTax = 45.91m;
			const decimal seventhTotalDue = 59.66m;
			const decimal eighthBaseTax = 229.61m;
			const decimal eighthTotalDue = 298.37m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2010;

			var firstSubjurisdiction =TestObjects.GetNewSubjurisdiction();
			var secondSubjurisdiction =TestObjects.GetNewSubjurisdiction();

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;

			DefendantAngularModel defendant = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = firstSubjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear1, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2, thirdBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2, fourthBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.GotoTract()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear1, fifthBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear1, sixthBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(firstSubjurisdiction.Id, taxYear2, seventhBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(secondSubjurisdiction.Id, taxYear2, eighthBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendant = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.Citation)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.CitationsFor.Add(new KeyValue(defendant.Id, defendant.Name)))
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(4);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax + thirdBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue + thirdTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax + fourthBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue + fourthTotalDue);

			var third = statistics.Skip(2).First();
			third.BaseTax.ShouldBeEqualTo(fifthBaseTax + seventhBaseTax);
			third.TotalDue.ShouldBeEqualTo(fifthTotalDue + seventhTotalDue);
			var fourth = statistics.Skip(3).First();
			fourth.BaseTax.ShouldBeEqualTo(sixthBaseTax + eighthBaseTax);
			fourth.TotalDue.ShouldBeEqualTo(sixthTotalDue + eighthTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Judgment_with_case_having_1_PropertyAccount_having_1_JudgmentTaxRecord()
		{
			const decimal baseTax = 272.28m;
			const decimal totalDue = 418.21m;
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.Judgment)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(1);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(baseTax);
			first.TotalDue.ShouldBeEqualTo(totalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Judgment_with_case_having_1_PropertyAccount_having_2_JudgmentTaxRecords_in_different_Subjurisdictions_for_different_years()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 2163.46m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2008;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(TestObjects.GetNewSubjurisdiction().Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.Judgment)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Judgment_with_case_having_1_PropertyAccount_having_2_JudgmentTaxRecords_in_different_Subjurisdictions_for_same_year()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 1978.01m;
			const int taxYear = 2009;
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(TestObjects.GetNewSubjurisdiction().Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.Judgment)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Judgment_with_case_having_1_PropertyAccount_having_2_JudgmentTaxRecords_in_the_same_Subjurisdiction_for_different_years()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 2163.46m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2008;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.Judgment)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Generate();

			var result = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();
			result.Count.ShouldBeEqualTo(1);
			var first = result.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax + secondBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue + secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Judgment_with_case_having_2_PropertyAccounts_each_having_1_JudgmentTaxRecord_in_different_Subjurisdictions_for_different_years()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 2163.46m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2008;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.GotoTract()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.GetNewSubjurisdiction().Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.Judgment)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Judgment_with_case_having_2_PropertyAccounts_each_having_1_JudgmentTaxRecord_in_different_Subjurisdictions_for_same_year()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 1978.01m;
			const int taxYear = 2009;
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.GotoTract()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.GetNewSubjurisdiction().Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.Judgment)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Judgment_with_case_having_2_PropertyAccounts_each_having_1_JudgmentTaxRecord_in_the_same_Subjurisdiction_for_different_years()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 2163.46m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2008;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.GotoTract()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.Judgment)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_Judgment_with_case_having_2_PropertyAccounts_each_having_1_JudgmentTaxRecord_in_the_same_Subjurisdiction_for_same_year()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal firstTotalDue = 418.21m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 1978.01m;
			const int taxYear = 2009;
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.GotoTract()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.Judgment)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>()
				.OrderBy(x => x.PropertyAccount?.Id)
				.ThenBy(x => x.Subjurisdiction.Id)
				.ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(firstBaseTax);
			first.TotalDue.ShouldBeEqualTo(firstTotalDue);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(secondBaseTax);
			second.TotalDue.ShouldBeEqualTo(secondTotalDue);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_PartialDismissal_of_Defendant_having_1_PropertyAccount_having_1_TractTaxRecord_with_JudgmentTaxRecords_should_build_stats_from_that_Defendants_Tracts_JudgmentTaxRecords()
		{
			const decimal baseTax = 272.28m;
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 7, 1));
			var court =TestObjects.AnyCourt;
			DefendantAngularModel defendantModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.Edit()
				.Set(x => x.JudgmentDate = new DateTime(2011, 6, 1))
				.Set(x => x.FileDate = new DateTime(2011, 5, 15))
				.Set(x => x.CauseNumber = Guid.NewGuid().ToString())
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.DismissDefendantById(defendantModel.Id)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(3);
			statistics.Count(x => x.CaseEventType == SuitCaseEventType.SuitFiled).ShouldBeEqualTo(1);
			statistics.Count(x => x.CaseEventType == SuitCaseEventType.JudgmentTaken).ShouldBeEqualTo(1);

			var dismissalStatistics = statistics
                .Where(x => x.DocumentType == DocumentType.PartialDismissal)
				.ToList();

			var first = dismissalStatistics.First();
			first.BaseTax.ShouldBeEqualTo(0); // since we didn't dismiss the tracts associated with the defendant, 
			first.TotalDue.ShouldBeEqualTo(0); // Aeridy says these values don't have meaning.
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_PartialDismissal_of_Defendant_having_no_Tracts_and_no_other_Defendants_and_no_Plaintiffs_should_not_record_stats()
		{
			DefendantAngularModel defendantModel = null;
			var county =TestObjects.AnyCounty;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.UnselectAllTracts()
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocumentsButIgnoreInformationalMessage()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.DismissDefendantById(defendantModel.Id)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(0);
		}

		[Test][Retry(2)]
		public void Given_PartialDismissal_of_Defendant_having_no_Tracts_and_no_other_Defendants_and_non_mvba_Plaintiff_should_not_record_stats()
		{
			DefendantAngularModel defendantModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.AsNonMvbaClient()
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.UnselectAllTracts()
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocumentsButIgnoreInformationalMessage()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.DismissDefendantById(defendantModel.Id)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(0);
		}

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Given_PartialDismissal_of_Defendant_having_no_Tracts_and_no_other_Defendants_should_build_stats_from_default_Subjurisdictions_of_all_Plaintiffs_but_use_zero_values()
		{
			DefendantAngularModel defendantModel = null;
			SuitCasePartyModel plaintiff = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.AsMvbaClient()
				.Save()
				.GetModel(m => plaintiff = m)
				.ReturnToCase()
				.NewDefendant()
				.UnselectAllTracts()
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocumentsButIgnoreInformationalMessage()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.DismissDefendantById(defendantModel.Id)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(1);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(0);
			first.TotalDue.ShouldBeEqualTo(0);
			first.Subjurisdiction.Id.ToString().ShouldBeEqualTo(plaintiff.MvbaClient.SelectedValue?.Key);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_PartialDismissal_of_Defendant_having_no_Tracts_where_a_second_Defendant_has_1_PropertyAccount_having_1_TractTaxRecord_should_build_stats_from_all_Tract_Subjurisdictions_but_use_zero_values()
		{
			const decimal baseTax = 272.28m;
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 5, 1));

			DefendantAngularModel defendantModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, baseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.UnselectAllTracts()
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocumentsButIgnoreInformationalMessage()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.DismissDefendantById(defendantModel.Id)
				.Generate();

			defendantModel.DefendantTracts.Count.ShouldBeEqualTo(0);
			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(1);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(0);
			first.TotalDue.ShouldBeEqualTo(0);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_PartialDismissal_of_Defendant_having_no_Tracts_where_a_second_Defendant_has_2_PropertyAccounts_in_different_Subjurisdictions_each_having_1_TractTaxRecord_should_build_stats_from_all_Tract_Subjurisdictions_but_use_zero_values()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal secondBaseTax = 1287.77m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2008;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 5, 1));

			DefendantAngularModel defendantModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.NewPropertyTaxRecord(TestObjects.GetNewSubjurisdiction().Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.UnselectAllTracts()
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocumentsButIgnoreInformationalMessage()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.DismissDefendantById(defendantModel.Id)
				.Generate();
			defendantModel.DefendantTracts.Count.ShouldBeEqualTo(0);

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(2);
			var first = statistics.First();
			first.BaseTax.ShouldBeEqualTo(0);
			first.TotalDue.ShouldBeEqualTo(0);
			var second = statistics.Skip(1).First();
			second.BaseTax.ShouldBeEqualTo(0);
			second.TotalDue.ShouldBeEqualTo(0);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_PartialDismissal_of_Tract_having_1_PropertyAccount_having_1_TractTaxRecord_and_Case_having_2_Defendants_each_having_1_Tract_excluding_the_dismissed_Tract_should_build_stats_for_the_Subjurisdictions_of_the_dismissed_Tract_with_null_Defendant()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 2163.46m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2008;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			var court =TestObjects.AnyCourt;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 5, 20));

			var anySubjurisdiction =TestObjects.AnySubjurisdiction;
			var dismissedTractSubjurisdiction =TestObjects.GetNewSubjurisdiction();
			SuitCaseTractModel3 tractModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewTract()
				.Set(x => x.TractDefendants.Clear())
				.Save()
				.GetModel(m => tractModel = m)
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(dismissedTractSubjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.Edit()
				.Set(x => x.JudgmentDate = new DateTime(2011, 5, 10))
				.Set(x => x.FileDate = new DateTime(2011, 5, 15))
				.Set(x => x.CauseNumber = Guid.NewGuid().ToString())
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Update()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.DismissTractById(tractModel.Id)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(7);
			statistics.Count(x => x.CaseEventType == SuitCaseEventType.SuitFiled).ShouldBeEqualTo(3);
			statistics.Count(x => x.CaseEventType == SuitCaseEventType.JudgmentTaken).ShouldBeEqualTo(3);

			var dismissalStatistics = statistics
                .Where(x => x.DocumentType == DocumentType.PartialDismissal)
				.ToList();

			dismissalStatistics.Count.ShouldBeEqualTo(1);

			var first = dismissalStatistics.First();
			first.BaseTax.ShouldBeEqualTo(secondBaseTax);
			first.TotalDue.ShouldBeEqualTo(secondTotalDue);
			first.Defendant.ShouldBeNull();
			first.Subjurisdiction.ShouldBeEqualTo(dismissedTractSubjurisdiction);
			CheckRequiredFields(first);
		}		
		
		[Test][Retry(2)]
		public void Given_PartialDismissal_of_Tract_having_1_PropertyAccount_having_1_TractTaxRecord_and_Case_having_2_Defendants_each_having_2_Tracts_including_the_dismissed_Tract_should_build_stats_for_the_Subjurisdictions_of_the_dismissed_Tract_only()
		{
			const decimal firstBaseTax = 272.28m;
			const decimal secondBaseTax = 1287.77m;
			const decimal secondTotalDue = 2163.46m;
			const int taxYear1 = 2009;
			const int taxYear2 = 2008;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 5, 20));
			var anySubjurisdiction =TestObjects.AnySubjurisdiction;
			var dismissedTractSubjurisdiction =TestObjects.GetNewSubjurisdiction();
			var court =TestObjects.AnyCourt;

			SuitCaseTractModel3 tractModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(anySubjurisdiction.Id, taxYear1, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear1))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(m => tractModel = m)
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(dismissedTractSubjurisdiction.Id, taxYear2, secondBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear2))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.Edit()
				.Set(x => x.JudgmentDate = new DateTime(2011, 5, 15))
				.Set(x => x.FileDate = new DateTime(2011, 5, 10))
				.Set(x => x.CauseNumber = Guid.NewGuid().ToString())
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Update()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.DismissTractById(tractModel.Id)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(9);

			var dismissalStatistics = statistics
                .Where(x => x.DocumentType == DocumentType.PartialDismissal)
				.OrderBy(x => x.Subjurisdiction.Id)
				.ToList();

			dismissalStatistics.Count.ShouldBeEqualTo(1);

			var first = dismissalStatistics.First();
			first.BaseTax.ShouldBeEqualTo(secondBaseTax);
			first.TotalDue.ShouldBeEqualTo(secondTotalDue);
			first.Subjurisdiction.ShouldBeEqualTo(dismissedTractSubjurisdiction);
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_PartialDismissal_of_Tract_having_no_TractTaxRecords_and_no_associated_Defendants_should_build_stats_for_the_default_Subjurisdictions_of_all_Plaintiffs()
		{
			const decimal firstBaseTax = 272.28m;

			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 5, 20));

			var dismissedTractSubjurisdiction =TestObjects.AnySubjurisdiction;
			var court =TestObjects.AnyCourt;

			SuitCaseTractModel3 tractModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.MvbaClient = new DropDownListModel
				{
					SelectedValue = new KeyValue(dismissedTractSubjurisdiction.Id.ToString(), dismissedTractSubjurisdiction.ContractSortName)
				})
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(dismissedTractSubjurisdiction.Id, taxYear, firstBaseTax, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Update()
				.ReturnToCase()
				.NewTract()
				.Set(x => x.TractDefendants.Clear())
				.Save()
				.GetModel(m => tractModel = m)
				.NewPropertyAccount()
				.Save()
				.ReturnToCase()
				.Edit()
				.Set(x => x.JudgmentDate = new DateTime(2011, 5, 15))
				.Set(x => x.FileDate = new DateTime(2011, 5, 10))
				.Set(x => x.CauseNumber = Guid.NewGuid().ToString())
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Update()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.DismissTractById(tractModel.Id)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			statistics.Count.ShouldBeEqualTo(3);

			var dismissalStatistics = statistics
                .Where(x => x.DocumentType == DocumentType.PartialDismissal)
				.ToList();

			dismissalStatistics.Count.ShouldBeEqualTo(1);

			var first = dismissalStatistics.First();
			first.BaseTax.ShouldBeEqualTo(0);
			first.TotalDue.ShouldBeEqualTo(0);
			first.Subjurisdiction.ShouldBeEqualTo(dismissedTractSubjurisdiction);
			first.PropertyAccount.ShouldBeNull();
			CheckRequiredFields(first);
		}

		[Test][Retry(2)]
		public void Given_SuitNoticeOfTrialNoTaxAmountsLetter_with_case_having_1_PropertyAccount_having_1_TractTaxRecord_and_only_the_Attorney_is_selected_for_notification()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			DefendantAngularModel defendantModel = null;
			AnswerModel answerModel = null;
			var county =TestObjects.AnyCounty;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.50m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.AddAnswer()
				.Set(x => x.AnswerDefendants.Add(new KeyValue(defendantModel.Id, defendantModel.Name, true)))
				.Set(x => x.AnswerType = new SemanticDropDownListModel
				{
					SelectedValue = GetAnswerTypesDropDownList.GetItem(AnswerType.AdLitem)
                })
				.Set(x => x.Attorney.Name = "Bob")
				.Set(x => x.Attorney.BarNumber = "Bob123")
				.Save()
				.GetModel(m => answerModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNoticeOfTrial()
				.Select(DocumentType.SuitNoticeOfTrialNoTaxAmountsLetter)
				.GotoGenerationDetails()
				.Set(x => x.Attorneys.Add(new SelectedValueWithKeyAndSelected
                {
					Key = answerModel.GetAttorneyKey(),
					Selected = true
				}))
				.Set(x => x.TaxCalculationMonth= new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Generate();
		    Web.Tests.Subcutaneous.Wrappers.Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground, MessagePriority.SaveStatistic);

            var statistics = Repository.GetAll<Statistic>().ToList();
			statistics.Count.ShouldBeEqualTo(1);
            var defendant = statistics.First().Defendant;
            Debug.Assert(defendant != null, nameof(defendant) + " != null");
            defendant.Id.ShouldBeEqualTo(defendantModel.Id);
		}

		[Test][Retry(2)]
		public void Given_SuitNoticeOfTrialNoTaxAmountsLetter_with_case_having_1_PropertyAccount_having_1_TractTaxRecord_and_only_the_Defendant_is_selected_for_notification()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			DefendantAngularModel defendantModel = null;
			var county =TestObjects.AnyCounty;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.50m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
                .Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
                {
                    SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
                })
                .Set(x => x.MailingAddress.Street = "700 Jeffrey Way")
                .Set(x => x.MailingAddress.City = "Round Rock")
                .Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                {
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                })
                .Set(x => x.MailingAddress.ZipCode = "78665")
                .Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNoticeOfTrial()
				.Select(DocumentType.SuitNoticeOfTrialNoTaxAmountsLetter)
				.GotoGenerationDetails()
				.Set(x => x.Defendants.Add(new SelectedValueWithIdAndSelected
                {
					Id = defendantModel.Id,
					Selected = true
				}))
				.Set(x => x.TaxCalculationMonth= new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Generate();
		    Web.Tests.Subcutaneous.Wrappers.Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground, MessagePriority.SaveStatistic);

            var statistics = Repository.GetAll<Statistic>().ToList();
			statistics.Count.ShouldBeEqualTo(1);
            var defendant = statistics.First().Defendant;
            Debug.Assert(defendant != null, nameof(defendant) + " != null");
            defendant.Id.ShouldBeEqualTo(defendantModel.Id);
		}

		[Test][Retry(2)]
		public void Given_a_Pre_Suit_DemandLetter_and_a_non_null_letter_date_should_save_the_letter_date_as_the_event_date_in_the_Statistic()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			DefendantAngularModel defendantModel = null;
			var letterDate = new DateTime(2011, 8, 7);
			var county =TestObjects.AnyCounty;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Set(x => x.MailingAddress.Street = "123 Main st")
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.AddAnswer()
				.Set(x => x.AnswerDefendants.Add(new KeyValue(defendantModel.Id, defendantModel.Name, true)))
				.Set(x => x.AnswerType = new SemanticDropDownListModel
				{
					SelectedValue = GetAnswerTypesDropDownList.GetItem(AnswerType.AdLitem)
                })
				.Set(x => x.Attorney.Name = "Bob")
				.Set(x => x.Attorney.BarNumber = "Bob123")
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectPreSuitLetter()
				.Select(DocumentType.PreSuitDemandLetter)
				.GotoGenerationDetails()
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendantModel.Id,
					Selected = true
				}))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Set(x => x.LetterDate = letterDate)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			var last = statistics.Last();
			last.EventDate.ShouldBeEqualTo(letterDate);
			CheckRequiredFields(last);
		}

		[Test][Retry(2)]
		public void Given_a_Pre_Suit_Inquiry_and_a_non_null_letter_date_should_save_the_letter_date_as_the_event_date_in_the_Statistic()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var county =TestObjects.AnyCounty;
			DefendantAngularModel defendantModel = null;
			var letterDate = new DateTime(2011, 8, 7);
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Set(x => x.MailingAddress.Street = "123 Main st")
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.AddAnswer()
				.Set(x => x.AnswerDefendants.Add(new KeyValue(defendantModel.Id, defendantModel.Name, true)))
				.Set(x => x.AnswerType = new SemanticDropDownListModel
				{
					SelectedValue = GetAnswerTypesDropDownList.GetItem(AnswerType.AdLitem)
                })
				.Set(x => x.Attorney.Name = "Bob")
				.Set(x => x.Attorney.BarNumber = "Bob123")
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectPreSuitLetter()
				.Select(DocumentType.PreSuitInquiryLetter)
				.GotoGenerationDetails()
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendantModel.Id,
					Selected = true
				}))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Set(x => x.LetterDate = letterDate)
				.Generate();

			var statistics = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Statistic>().ToList();

			var last = statistics.Last();
			last.EventDate.ShouldBeEqualTo(letterDate);
			CheckRequiredFields(last);
		}

		[Test][Retry(2)]
		public void When_the_case_has_a_Cause_Number__should_populate_the_Cause_Number_field_on_any_new_Statistics_for_that_Case()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			const string causeNumber = "abc123";
			var court =TestObjects.AnyCourt;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.CauseNumber = causeNumber)
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 8, 5))
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.Petition)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Generate();

			var statistics = Repository.GetAll<Statistic>().ToList();
			statistics.Count.ShouldBeGreaterThan(0);
			statistics.All(x => x.CauseNumber == causeNumber).ShouldBeTrue();
			CheckRequiredFields(statistics.Last());
		}

		private static void CheckRequiredFields(Statistic first)
		{
			first.SubjurisdictionCode.ShouldNotBeNull();
			first.JurisdictionCode.ShouldNotBeNull();
		}
	}
}