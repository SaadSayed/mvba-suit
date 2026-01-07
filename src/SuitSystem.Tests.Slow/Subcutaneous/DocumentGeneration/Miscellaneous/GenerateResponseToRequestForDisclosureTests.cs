using System;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Miscellaneous
{
	[TestFixture]
	public class GenerateResponseToRequestForDisclosureTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_and_attorneys_are_selected()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 12, 31));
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
					SelectedValue = GetAnswerTypesDropDownList.GetItem(AnswerType.Disclaimer)
                })
				.Set(x => x.Attorney.Name = "Bob")
				.Set(x => x.Attorney.BarNumber = "Bob123")
				.Set(x => x.Attorney.Address = new AngularUsAddressModel
					{
						Street = "700 Jeffrey Way",
						City = "Round Rock",
						State = new SemanticDropDownListModel
						{
							SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.GetFor(SystemDefaults.DefaultStateCode))
						},
						ZipCode = "78665"
					})
				.Save()
				.GetModel(m => answerModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectSuitMiscellaneous()
				.Select(DocumentType.ResponseToRequestForDisclosure)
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
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 12, 31));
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
				.SelectSuitMiscellaneous()
				.Select(DocumentType.ResponseToRequestForDisclosure)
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
		public void Does_not_include_inactive_lienholder_defendants()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 12, 31));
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
				.Set(x=>x.Capacity = new SemanticDropDownListModel
                {
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
				})
				.Save()
				.GetModel(m => defendantModel = m)
				.Dismiss()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectSuitMiscellaneous()
				.Select(DocumentType.ResponseToRequestForDisclosure)
				.GotoGenerationDetails()
				.Set(x => x.Defendants.Add(new SelectedValueWithIdAndSelected
                {
					Id = defendantModel.Id,
					Selected = true
				}))
				.Set(x => x.TaxCalculationMonth = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
				.Generate();

			VerifyCreatedMessages_ForInactiveLienholderDefendants();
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
					.SelectSuitMiscellaneous()
					.Select(DocumentType.ResponseToRequestForDisclosure)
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
					.Select(DocumentType.ResponseToRequestForDisclosure)
					.GotoGenerationDetails(expectedStatusCode: 422)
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
					.Select(DocumentType.ResponseToRequestForDisclosure)
					.GotoGenerationDetails(expectedStatusCode: 422)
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

		private static void VerifyCreatedMessages_ForAttorneys()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<MiscellaneousTemplateData>("Subcutaneous/DocumentGeneration/TestData/response_to_request_for_disclosure_for_attorneys.json");
		}

		private static void VerifyCreatedMessages_ForDefendants()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<MiscellaneousTemplateData>("Subcutaneous/DocumentGeneration/TestData/response_to_request_for_disclosure_for_defendants.json");
		}

		private static void VerifyCreatedMessages_ForInactiveLienholderDefendants()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<MiscellaneousTemplateData>("Subcutaneous/DocumentGeneration/TestData/response_to_request_for_disclosure_for_inactive_lienholder_defendants.json");
		}
	}
}