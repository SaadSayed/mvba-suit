using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.TemplateGeneration
{
	[TestFixture]
	public class SuitLetterTemplateGeneratorTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_when_a_setting_has_multiple_cases()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;

			WorkingSetListItemModel workingSetModel = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			var defendant1Id = 0;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSettingWorkingSet(DateTime.Now.ToString())
				.GetModel(x => workingSetModel = x)
                .EditSetting()
                .Set(x=>x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                .Update();

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
				.ReturnToCase()
				.NewDefendant()
                .Save()
				.GetModel(x => defendant1Id = x.Id)
				.ReturnToCase()
				.SetWorkingSetToAddCaseTo(workingSetModel.Id)
				.AddToWorkingSet();

			var defendant2Id = 0;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewSettingWorkingSet()
                .GetModel(x => workingSetModel = x)
                .EditSetting()
                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                .Update();

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
				.ReturnToCase()
				.NewDefendant()
                .Save()
				.GetModel(x=>defendant2Id = x.Id)
				.ReturnToCase()
				.SetWorkingSetToAddCaseTo(workingSetModel.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSetting(workingSetModel)
				.GotoGenerateDocuments()
				.SelectNoticeOfTrial()
				.Select(DocumentType.SuitNoticeOfTrialNoTaxAmountsLetter)
				.GotoGenerationDetails()
				.Set(x => x.Defendants.Add(new SelectedValueWithIdAndSelected
				{
					Id = defendant1Id,
					Selected = true
				}))
				.Set(x => x.Defendants.Add(new SelectedValueWithIdAndSelected
				{
					Id = defendant2Id,
					Selected = true
				}))
				.Set(x => x.TaxCalculationMonth= new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
				.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
                .Set(x=>x.SettingTime="10:00am")
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<LetterTemplateData>("Subcutaneous/DocumentGeneration/TestData/setting_notice_of_trial_2_cases.json");
		}


		[Test][Retry(2)]
		public void When_asked_to_generate_2_letters__all_cases_have_errors__should_not_generate_any_documents()
		{
			Exception expectedException = null;
			try
			{
				WorkingSetListItemModel activeWorkingSet = null;
				var county =TestObjects.AnyCounty;
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(m => activeWorkingSet = m)
					.NewSuit()
					.Set(x => x.ControlNumber = "STJTTX")
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Save()
					.ReturnToCase()
					.NewDefendant()
                    .Save()
					.ReturnToCase()
					.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
					.AddToWorkingSet()
					.GotoCaseList()
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.ControlNumber = "HFBDHX")
					.Save()
                    .ReturnToCaseDetail()
					.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.GoToCaseList(activeWorkingSet)
					.SelectAll()
					.GotoGenerateDocumentsButIgnoreInformationalMessage()
					.SelectSuitLetter()
					.Select(DocumentType.SuitInquiryLetter)
					.Select(DocumentType.SuitNewOwnerLetter)
					.GotoGenerationDetails()
					.Generate();

				GetNumberOfDocumentGenerationMessageRequests(0).ShouldBeEqualTo(0);
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

			Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatDefendantsOrAttorneysWereSelected.Message + "|" + VerifyThatDefendantsOrAttorneysWereSelected.Message));
		}

		[Test][Retry(2)]
		public void When_asked_to_generate_2_letters_and_there_are_no_errors_and_no_warnings_should_generate_2_documents()
		{
			DefendantAngularModel defendantModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendant()
                .GetModel(m => defendantModel = m)
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectSuitLetter()
				.Select(DocumentType.SuitInquiryLetter)
				.Select(DocumentType.SuitNewOwnerLetter)
				.GotoGenerationDetails()
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendantModel.Id,
					Selected = true
				}))
				.Generate();

			GetNumberOfDocumentGenerationMessageRequests(2).ShouldBeEqualTo(2);
		}
	}
}