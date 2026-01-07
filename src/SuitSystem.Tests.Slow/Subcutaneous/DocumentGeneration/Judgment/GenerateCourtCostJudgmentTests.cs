using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Judgment
{
	[TestFixture]
	public class GenerateCourtCostJudgmentTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_and_plaintiffs()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
			        .NewSuit()
			        .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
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
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
			        .Update()
			        .ReturnToCase()
			        .NewDefendant()
			        .Save()
			        .ReturnToCase()
			        .GotoGenerateDocuments()
			        .SelectJudgment()
			        .Select(DocumentType.CourtCostsJudgment)
			        .GotoGenerationDetails()
                    // ReSharper disable once PossibleNullReferenceException
                    .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
			        .Set(x => x.TaxCalculationYear = taxCalculationYear)
			        .Set(x => x.SignYear = 2011)
			        .Generate();

			var cases = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().ToList();
			cases.Count.ShouldBeEqualTo(1);
			cases.First().JudgmentType.ShouldBeEqualTo(JudgmentType.CourtCostsJudgment);
			VerifyCreatedMessages();
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_the_case_has_been_dismissed()
		{
			const int taxYear = 2009;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.ControlNumber = "MONDAY")
				.Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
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
					.Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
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
					.Select(DocumentType.CourtCostsJudgment)
					.GotoGenerationDetails()
                    // ReSharper disable once PossibleNullReferenceException
                    .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate(VerifyThatCaseHasActiveDefendants.CourtCostsJudgmentMessage, false);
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
					.Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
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
					.Select(DocumentType.CourtCostsJudgment)
					.GotoGenerationDetails()
                    // ReSharper disable once PossibleNullReferenceException
                    .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate(VerifyThatCaseHasActiveDefendants.CourtCostsJudgmentMessage, false);
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_no_defendants_with_personal_liability()
		{
			const int taxCalculationMonth = 5;
            const int taxCalculationYear = 2011;
            const int taxYear = 2009;
            var county =TestObjects.AnyCounty;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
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
					.Select(DocumentType.CourtCostsJudgment)
					.GotoGenerationDetails()
                    // ReSharper disable once PossibleNullReferenceException
                    .Set(x => x.TaxCalculationMonth.SelectedValue = x.TaxCalculationMonth.Values.Single(y=>y.Key == GetMonthsDropDownList.GetItem(taxCalculationMonth).Key))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate(VerifyThatCaseHasActiveDefendants.CourtCostsJudgmentMessage, false);
		}

		private static void VerifyCreatedMessages()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<JudgmentTemplateData>("Subcutaneous/DocumentGeneration/TestData/court_costs_judgment.json");
		}
	}
}