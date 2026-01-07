using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.TemplateGeneration
{
	[TestFixture]
	public class JudgmentTemplateGeneratorTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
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
				.SelectJudgment()
				.Select(DocumentType.Judgment)
				.Select(DocumentType.AbstractOfJudgment)
				.GotoGenerationDetails()
				.Generate();

			GetNumberOfDocumentGenerationMessageRequests(2).ShouldBeEqualTo(2);
		}

		[Test][Retry(2)]
		public void When_asked_to_generate_documents_for_2_cases__all_cases_have_errors__should_not_generate_any_documents()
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
				.SelectJudgment()
				.Select(DocumentType.StatementOfEvidence)
				.GotoGenerationDetails()
				.Generate(VerifyThatCaseHasActiveDefendants.Message, false);

			GetNumberOfDocumentGenerationMessageRequests(0).ShouldBeEqualTo(0);
		}

		[Test][Retry(2)]
		public void When_asked_to_generate_documents_for_2_cases__there_are_no_errors_but_there_is_1_warning__should_generate_one_document()
		{
			WorkingSetListItemModel activeWorkingSet = null;
            var propertyType = GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Real);

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewNormalWorkingSet()
                .GetModel(m => activeWorkingSet = m)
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
                .Set(x => x.PropertyType.SelectedValue = propertyType)
                .Save()
                .ReturnToCase()
                .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                .AddToWorkingSet()
                .GotoCaseList()
                .NewSuit()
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
                .SelectJudgment()
                .Select(DocumentType.StatementOfEvidence)
                .GotoGenerationDetails()
                .Generate(VerifyThatCaseHasActiveDefendantsCitedByPostingOrPublication.Message, expectedStatusCode:400); // true b/c warning

            GetNumberOfDocumentGenerationMessageRequests(1).ShouldBeEqualTo(1);
		}
	}
}