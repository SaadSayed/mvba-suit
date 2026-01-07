using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.NoticeOfTrial
{
	[TestFixture]
	public class GenerateNoticeOfTrialNoTaxAmountsLetterTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_and_attorneys_are_selected()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var county =TestObjects.AnyCounty;

			DefendantAngularModel defendantModel = null;
			AnswerModel answerModel = null;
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
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Generate();

			VerifyCreatedMessages_ForAttorneys();
		}

		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_and_defendants_are_selected()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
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
				.SelectNoticeOfTrial()
				.Select(DocumentType.SuitNoticeOfTrialNoTaxAmountsLetter)
				.GotoGenerationDetails()
				.Set(x => x.Defendants.Add(new SelectedValueWithIdAndSelected
				{
					Id = defendantModel.Id,
					Selected = true
				}))
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Generate();

			VerifyCreatedMessages_ForDefendants();
		}

		[Test][Retry(2)]
		public void Can_generate_notice_of_trial_for_court_costs_if_judgment_type_is_Court_cost_judgment_with_no_case_fees_and_there_are_active_defendants_and_attorneys_are_selected()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var county =TestObjects.AnyCounty;
			DefendantAngularModel defendantModel = null;
			AnswerModel answerModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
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
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Generate();

			VerifyCourtCostsCreatedMessages_ForAttorneys();
		}

		[Test][Retry(2)]
		public void Can_generate_notice_of_trial_for_court_costs_if_judgment_type_is_Court_cost_judgment_with_no_case_fees_and_there_are_active_defendants_and_defendants_are_selected()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var county =TestObjects.AnyCounty;
			DefendantAngularModel defendantModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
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
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Generate();

			VerifyCourtCostsCreatedMessages_ForDefendants();
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_active_defendants_but_no_defendants_or_attorneys_are_selected()
		{
			Exception expectedException = null;
			try
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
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
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNoticeOfTrial()
					.Select(DocumentType.SuitNoticeOfTrialNoTaxAmountsLetter)
					.GotoGenerationDetails()
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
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
		public void Can_not_generate_if_there_are_defendants_but_none_are_active()
		{
			Exception expectedException = null;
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
					.SelectNoticeOfTrial()
					.Select(DocumentType.SuitNoticeOfTrialNoTaxAmountsLetter)
					.GotoGenerationDetails(expectedStatusCode:422)
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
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
				var county =TestObjects.AnyCounty;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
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
					.SelectNoticeOfTrial()
					.Select(DocumentType.SuitNoticeOfTrialNoTaxAmountsLetter)
					.GotoGenerationDetails(expectedStatusCode:422)
					.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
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
		public void Cannot_generate_if_judgment_type_is_not_set()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;
			var county =TestObjects.AnyCounty;
			DefendantAngularModel defendantModel = null;
			AnswerModel answerModel = null;
			var wrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.JudgmentType.SelectedValue = null)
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
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString());

			try
			{
				wrapper.Generate();
				Assert.Fail("should not be able to create a notice of trial document");
			}
			catch (Exception e)
			{
				e.Message.ShouldContain("expected message type Success but was Failure with message: Failure: Judgment Type has not been set for Case(s)");
			}
		}


		[Test][Retry(2)]
		public void Cannot_generate_if_judgment_type_is_take_nothing_judgment()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;

			DefendantAngularModel defendantModel = null;
			AnswerModel answerModel = null;
			var county =TestObjects.AnyCounty;

			var wrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.TakeNothingJudgment))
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
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString());

			try
			{
				wrapper.Generate();
				Assert.Fail("should not be able to create a notice of trial document");
			}
			catch (Exception e)
			{
				e.Message.ShouldContain("expected message type Success but was Failure with message: Failure: Cannot be generated for Take Nothing Judgment");
			}
		}

		private static void VerifyCourtCostsCreatedMessages_ForAttorneys()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<LetterTemplateData>("Subcutaneous/DocumentGeneration/TestData/suit_notice_of_trial_court_costs_no_tax_amounts_letter_for_attorneys.json");
		}

		private static void VerifyCourtCostsCreatedMessages_ForDefendants()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<LetterTemplateData>("Subcutaneous/DocumentGeneration/TestData/suit_notice_of_trial_court_costs_no_tax_amounts_letter_for_defendants.json");
		}

		private static void VerifyCreatedMessages_ForAttorneys()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<LetterTemplateData>("Subcutaneous/DocumentGeneration/TestData/suit_notice_of_trial_no_tax_amounts_letter_for_attorneys.json");
		}

		private static void VerifyCreatedMessages_ForDefendants()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<LetterTemplateData>("Subcutaneous/DocumentGeneration/TestData/suit_notice_of_trial_no_tax_amounts_letter_for_defendants.json");
		}
	}
}