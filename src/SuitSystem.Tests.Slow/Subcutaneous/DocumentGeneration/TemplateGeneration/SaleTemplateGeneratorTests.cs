using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.TemplateGeneration
{
	[TestFixture]
	public class SaleTemplateGeneratorTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void When_asked_to_generate_1_document_for_2_cases__all_cases_have_errors__should_not_generate_any_documents()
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
                    .ReturnToCase()
					.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.GoToCaseList(activeWorkingSet)
					.SelectAll()
					.GotoGenerateDocumentsButIgnoreInformationalMessage()
					.SelectSale()
					.Select(DocumentType.OrderOfSale)
					.GotoGenerationDetails()
					.Generate();

				GetNumberOfDocumentGenerationMessageRequests(0).ShouldBeEqualTo(0);
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}
			Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: No tracts selected."));
		}

		[Test][Retry(2)]
		public void When_asked_to_generate_1_document_for_2_cases__there_are_no_errors__should_generate_2_documents()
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
				.SelectSale()
				.Select(DocumentType.OrderOfSale)
				.GotoGenerationDetails()
				.Generate();

			GetNumberOfDocumentGenerationMessageRequests(2).ShouldBeEqualTo(2);
		}

		[Test][Retry(2)]
		public void When_asked_to_generate_1_document_for_a_case__there_are_no_errors_and_no_warnings__should_generate_1_documents()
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
			        .SelectSale()
			        .Select(DocumentType.OrderOfSale)
			        .GotoGenerationDetails()
			        .Generate();

			GetNumberOfDocumentGenerationMessageRequests(1).ShouldBeEqualTo(1);
		}
	}
}