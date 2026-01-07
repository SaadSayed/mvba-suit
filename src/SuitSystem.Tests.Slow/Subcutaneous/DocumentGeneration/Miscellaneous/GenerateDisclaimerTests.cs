using System;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Miscellaneous
{
	[TestFixture]
	public class GenerateDisclaimerTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_and_defendants_are_selected()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 11, 1));

			const int taxYear = 2009;
			var county =TestObjects.AnyCounty;
			DefendantAngularModel defendantModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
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
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectSuitMiscellaneous()
				.Select(DocumentType.Disclaimer)
				.GotoGenerationDetails()
				.Set(x => x.DefendantsWithoutAttorneys.Add(new SelectedValueWithIdAndSelected
                {
					Id = defendantModel.Id,
					Selected = true
				}))
				.Set(x=>x.HasSelectedDefendantsWithoutAttorney = true)
				.Generate();

			VerifyCreatedMessages_ForDefendants();
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_defendants_but_none_are_active()
		{
			Exception expectedException = null;
			try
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
					.SelectSuitMiscellaneous()
					.Select(DocumentType.Disclaimer)
					.GotoGenerationDetails(expectedStatusCode:422)
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsOrAttorneysWereSelected.Message));
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_no_defendants()
		{
			Exception expectedException = null;
			try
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
					.SelectSuitMiscellaneous()
					.Select(DocumentType.Disclaimer)
					.GotoGenerationDetails(expectedStatusCode:422)
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth) })
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsOrAttorneysWereSelected.Message));
		}

		private static void VerifyCreatedMessages_ForDefendants()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<MiscellaneousTemplateData>("Subcutaneous/DocumentGeneration/TestData/disclaimer_for_defendants.json");
		}
	}
}