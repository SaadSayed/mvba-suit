using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.TemplateGeneration
{
	[TestFixture]
	public class DismissalsAndReleasesTemplateGeneratorTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void When_asked_to_generate_1_document_for_2_cases__first_case_has_an_error_second_has_no_errors__should_generate_one_document()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewNormalWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.ControlNumber = "STJTTX")
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
				.AddToWorkingSet()
				.GotoCaseList()
				.NewSuit()
				.Set(x => x.ControlNumber = "HFBDHX")
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPublication)
				})
				.Set(x => x.Capacity = new SemanticDropDownListModel
                {
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
				})
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.ReturnToCase()
				.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.GoToCaseList(activeWorkingSet)
				.SelectAll()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.PartialReleaseOfJudgment)
				.GotoGenerationDetails()
				.Generate();

			GetNumberOfDocumentGenerationMessageRequests(2).ShouldBeEqualTo(2);
		}

		[Test][Retry(2)]
		public void When_asked_to_generate_2_documents_for_a_case__there_are_no_errors_and_no_warnings__should_generate_2_documents()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
				.Select(DocumentType.PartialReleaseOfJudgment)
				.GotoGenerationDetails()
				.Generate();

			GetNumberOfDocumentGenerationMessageRequests(3).ShouldBeEqualTo(3);
		}

		[Test][Retry(2)]
		public void When_asked_to_generate_documents_for_2_cases__all_cases_have_errors__should_generate()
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
				.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
				.AddToWorkingSet()
				.GotoCaseList()
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.ControlNumber = "HFBDHX")
				.Save()
                .ReturnToCase()
				.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.GoToCaseList(activeWorkingSet)
				.SelectAll()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.PartialReleaseOfJudgment)
				.GotoGenerationDetails()
				.Generate();

			GetNumberOfDocumentGenerationMessageRequests(2).ShouldBeEqualTo(2);
		}
	}
}