using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Judgment
{
	[TestFixture]
	public class GenerateCertifiedTaxAffidavitTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_tracts_active_defendants_and_plaintiffs_and_tracts_are_selected()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			SuitCaseTractModel3 tractModel = null;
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
				.GetModel(m => tractModel = m)
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.CertifiedTaxAffidavit)
				.GotoGenerationDetails()
                // ReSharper disable once PossibleNullReferenceException
                .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Set(x => x.CTAScheduleFor.Add(new KeyValue(tractModel.Id, tractModel.AccountNumber)))
				.Set(x => x.GenerateTaxSchedule = true)
				.Set(x => x.SignYear = 2011)
				.Generate();

			var cases = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().ToList();
			cases.Count.ShouldBeEqualTo(1);

			VerifyCreatedMessages("certified_tax_affidavit");
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_no_tracts_are_selected()
		{
			const int taxCalculationMonth = 5;
            const int taxCalculationYear = 2011;
            const int taxYear = 2009;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectJudgment()
					.Select(DocumentType.CertifiedTaxAffidavit)
					.GotoGenerationDetails()
                    // ReSharper disable once PossibleNullReferenceException
                    .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Set(x => x.CTAScheduleFor.Clear())
					.Set(x => x.GenerateTaxSchedule = true)
					.Generate(VerifyThatTractsWereSelected.Message, expectedStatusCode:400); // warning: "Tracts were not selected."
        }

		[Test][Retry(2)]
		public void Can_not_generate_if_the_case_has_been_dismissed()
		{
			const int taxYear = 2009;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.ControlNumber = "MONDAY")
				.Save()
                .ReturnToCase()
                .NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.Nonsuit)
				.GotoGenerationDetails()
				.Generate()
				.ReturnToCase()
				.GotoGenerateDocuments(VerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens.Message, false);
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_defendants_but_none_are_active()
		{
			const int taxCalculationMonth = 5;
            const int taxCalculationYear = 2011;
            const int taxYear = 2009;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.Dismiss()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectJudgment()
					.Select(DocumentType.CertifiedTaxAffidavit)
					.GotoGenerationDetails()
                    // ReSharper disable once PossibleNullReferenceException
                    .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate(VerifyThatCaseHasActiveDefendants.Message, false);
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_no_defendants()
		{
			const int taxCalculationMonth = 5;
            const int taxCalculationYear = 2011;
            const int taxYear = 2009;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectJudgment()
					.Select(DocumentType.CertifiedTaxAffidavit)
					.GotoGenerationDetails()
                    // ReSharper disable once PossibleNullReferenceException
                    .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate(VerifyThatCaseHasActiveDefendants.Message, false);
		}

		[Test][Retry(2)]
		public void Can_generate_if_there_are_no_defendants_with_personal_liability()
		{
			const int taxCalculationMonth = 5;
            const int taxCalculationYear = 2011;
            const int taxYear = 2009;
            var county =TestObjects.AnyCounty;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Save()
                    .ReturnToCase()
                    .NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Set(x => x.Capacity = new SemanticDropDownListModel
					{
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
                    })
					.Set(x => x.ServiceType = new SemanticDropDownListModel
					{
						SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPublication)
					})
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectJudgment()
					.Select(DocumentType.CertifiedTaxAffidavit)
					.GotoGenerationDetails()
                    // ReSharper disable once PossibleNullReferenceException
                    .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate();
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_tracts_but_none_are_active()
		{
			const int taxCalculationMonth = 5;
            const int taxCalculationYear = 2011;
            var court =TestObjects.AnyCourt;

            SuitCaseTractModel3 tractModel = null;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Set(x => x.FileDate = new DateTime(2011, 8, 3))
					.Set(x => x.CauseNumber = "avad")
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.GetModel(m => tractModel = m)
					.Dismiss()
					.NewDefendant()
					.Save()
					.ReturnToCase()
					.GotoGenerateDocumentsButIgnoreInformationalMessage()
					.SelectJudgment()
					.Select(DocumentType.CertifiedTaxAffidavit)
					.GotoGenerationDetails()
                    // ReSharper disable once PossibleNullReferenceException
                    .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Set(x => x.CTAScheduleFor.Add(new KeyValue(tractModel.Id, tractModel.AccountNumber)))
					.Set(x => x.GenerateTaxSchedule = true)
					.Generate(VerifyThatCaseHasActiveTracts.Message, false);
		}

		[Test][Retry(2)]
		public void Should_not_include_Title_Research_Fees_that_have_been_paid()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			SuitCaseTractModel3 tractModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.SuitName)
				.AsMvbaClient()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(m => tractModel = m)
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.NewCaseFee()
				.Set(x => x.CaseFeeType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitCaseFeeTypesDropDownList.GetItem(SuitCaseFeeType.TitleResearchFee)
				})
				.Set(x => x.Description = SuitCaseFeesCost.TitleResearchFee.Description)
				.Set(x => x.Amount = 100)
				.Set(x => x.Paid = true)
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.CertifiedTaxAffidavit)
				.GotoGenerationDetails()
                // ReSharper disable once PossibleNullReferenceException
                .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Set(x => x.CTAScheduleFor.Add(new KeyValue(tractModel.Id, tractModel.AccountNumber)))
				.Set(x => x.GenerateTaxSchedule = true)
				.Set(x => x.SignYear = 2011)
				.Generate();

			var cases = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().ToList();
			cases.Count.ShouldBeEqualTo(1);

			VerifyCreatedMessages("certified_tax_affidavit_with_paid_title_research_fee");
		}

		private static void VerifyCreatedMessages(string fileName)
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<JudgmentTemplateData>("Subcutaneous/DocumentGeneration/TestData/" + fileName + ".json");
		}
	}
}