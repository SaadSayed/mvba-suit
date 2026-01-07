using System;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.NewCase
{
	[TestFixture]
	public class GenerateRule106MotionAndOrderTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_and_plaintiffs_and_defendants_are_selected()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 5, 1));
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			DefendantAngularModel defendantModel = null;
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
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectNewCase()
				.Select(DocumentType.Rule106MotionAndOrder)
				.GotoGenerationDetails()
				.Set(x => x.Rule106Defendants.Add(new KeyValue(defendantModel.Id, defendantModel.Name, true)))
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Set(x => x.SignYear = 2011.ToString())
				.Set(x => x.IssueYear = 2011.ToString())
				.Set(x => x.ReturnYear = 2011.ToString())
				.Generate();

			VerifyCreatedMessages();
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_no_defendants_are_selected()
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
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.Rule106MotionAndOrder)
					.GotoGenerationDetails()
					.Set(x => x.Rule106Defendants.Clear())
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsWereSelectedWithWarning.Message));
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
			Exception expectedException = null;
			try
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				DefendantAngularModel defendantModel = null;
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
					.GetModel(m => defendantModel = m)
					.Dismiss()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.Rule106MotionAndOrder)
					.GotoGenerationDetails()
					.Set(x => x.Rule106Defendants.Add(new KeyValue(defendantModel.Id, defendantModel.Name)))
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatCaseHasActiveDefendants.Message));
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
					.SelectNewCase()
					.Select(DocumentType.Rule106MotionAndOrder)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatCaseHasDefendants.Message));
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_no_defendants_were_selected()
		{
			Exception actualException = null;
			try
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
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNewCase()
					.Select(DocumentType.Rule106MotionAndOrder)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			}
			catch (Exception exception)
			{
                actualException = exception;
			}

            Assert.That(actualException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsWereSelected.Message));
		}

		private static void VerifyCreatedMessages()
		{
            ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/rule_106_motion.json", DocumentType.Rule106Motion);
            ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/rule_106_order.json", DocumentType.Rule106Order);
		}
	}
}