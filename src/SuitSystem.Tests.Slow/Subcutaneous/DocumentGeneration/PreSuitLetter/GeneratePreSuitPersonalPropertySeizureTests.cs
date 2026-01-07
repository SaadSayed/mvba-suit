using System;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.PreSuitLetter
{
	[TestFixture]
	public class GeneratePreSuitPersonalPropertySeizureTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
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
				.GetModel(m => answerModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectPreSuitLetter()
				.Select(DocumentType.PreSuitPersonalPropertySeizureLetter)
				.GotoGenerationDetails()
				.Set(x => x.DeadlineDate = new DateTime(2016, 4, 18))
				.Set(x => x.Attorneys.Add(new LetterAttorneyModel
				{
					Key = answerModel.GetAttorneyKey(),
					Selected = true
				}))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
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
				.Set(x => x.MailingAddress.Street = "123 Main st")
                .Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectPreSuitLetter()
				.Select(DocumentType.PreSuitPersonalPropertySeizureLetter)
				.GotoGenerationDetails()
				.Set(x => x.DeadlineDate = new DateTime(2016, 4, 18))
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendantModel.Id,
					Selected = true
				}))
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Generate();

			VerifyCreatedMessages_ForDefendants();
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
					.Set(x => x.MailingAddress.Street = "123 Main st")
                    .Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitPersonalPropertySeizureLetter)
					.GotoGenerationDetails()
					.Set(x => x.DeadlineDate = new DateTime(2016, 4, 18))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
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
					.Set(x => x.MailingAddress.Street = "123 Main st")
                    .Save()
					.Dismiss()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitPersonalPropertySeizureLetter)
					.GotoGenerationDetails(expectedStatusCode: 422)
					.SelectAllDefendants()
					.Set(x => x.DeadlineDate = new DateTime(2016, 4, 18))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

			Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsOrAttorneysWereSelected.Message));
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_defendants_but_none_have_mailing_addresses()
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
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitPersonalPropertySeizureLetter)
					.GotoGenerationDetails(expectedStatusCode: 422)
					.SelectAllDefendants()
					.Set(x => x.DeadlineDate = new DateTime(2016, 4, 18))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

			Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsOrAttorneysWereSelected.Message));
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_defendants_with_mailing_addresses_but_their_ServiceType_is_Citation_by_Posting()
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
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.ServiceType = new SemanticDropDownListModel
					{
						SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
					})
					.Save()
					.Dismiss()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitPersonalPropertySeizureLetter)
					.GotoGenerationDetails(expectedStatusCode: 422)
					.SelectAllDefendants()
					.Set(x => x.DeadlineDate = new DateTime(2016, 4, 18))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

			Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsOrAttorneysWereSelected.Message));
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_defendants_with_mailing_addresses_but_their_ServiceType_is_Citation_by_Publication()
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
					.Set(x => x.MailingAddress.Street = "123 Main st")
					.Set(x => x.ServiceType = new SemanticDropDownListModel
					{
						SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPublication)
					})
					.Set(x => x.Capacity = new SemanticDropDownListModel
                    {
						SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
					})
					.Save()
					.Dismiss()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitPersonalPropertySeizureLetter)
					.GotoGenerationDetails(expectedStatusCode: 422)
					.SelectAllDefendants()
					.Set(x => x.DeadlineDate = new DateTime(2016, 4, 18))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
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
					.SelectPreSuitLetter()
					.Select(DocumentType.PreSuitPersonalPropertySeizureLetter)
					.GotoGenerationDetails(expectedStatusCode: 422)
					.Set(x => x.DeadlineDate = new DateTime(2016, 4, 18))
					.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
					.Set(x => x.TaxCalculationYear = taxCalculationYear)
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

			Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsOrAttorneysWereSelected.Message));
		}

		private static void VerifyCreatedMessages_ForAttorneys()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<LetterTemplateData>("Subcutaneous/DocumentGeneration/TestData/pre_suit_personal_property_seizure_letter_for_attorneys.json");
		}

		private static void VerifyCreatedMessages_ForDefendants()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<LetterTemplateData>("Subcutaneous/DocumentGeneration/TestData/pre_suit_personal_property_seizure_letter_for_defendants.json");
		}
	}
}