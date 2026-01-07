using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Reference.Admin
{
	[UsedImplicitly]
	public class LegalDocumentTests
	{
		[TestFixture]
		public class LegalDocumentPageTestsWithPermissionToChangeLookupData : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private const string FileName = "baseFile";

			[Test][Retry(2)]
			public void Given_document_type_LisPendens_is_selected_and_a_baseFileName_is_entered_should_retain_the_baseFileName_after_save()
			{
				var documentType = DocumentType.LisPendens;
				Start
					.OnHomePage().Menu().Reference().LegalDocuments()
					.AddNew()
					.UiState(
						x => x.DropDownListWithLabel("Document Type:").SetTo(documentType.Description),
						x => x.WaitUntil(y => !x.InputWithLabel("Name:").HasTextValue(""), errorMessage:"wait for name to populate"),
						x => x.InputWithId("baseFileName").SetTo(FileName)
					)
					.Save()
					.UiState(
						x => x.InputWithId("baseFileName").ShouldBeEqualTo(FileName)
					)
					.ReturnToLegalDocumentList();
			}

			[Test][Retry(2)]
			public void Given_document_type__None__is_selected_and_a_baseFileName_is_entered__Should_retain_the_baseFileName_after_save()
			{
				const string documentType = "NewDocument";

				Start
					.OnHomePage().Menu().Reference().LegalDocuments()
					.AddNew()
					.UiState(
						x => x.DropDownListWithLabel("Document Type:").SetTo(DocumentType.None.Description),
						x => x.InputWithLabel("Name:").SetTo(documentType),
						x => x.InputWithId("baseFileName").SetTo(FileName)
					)
					.Save()
					.UiState(
						x => x.InputWithId("baseFileName").ShouldBeEqualTo(FileName)
					)
					.ReturnToLegalDocumentList();
			}

			[Test][Retry(2)]
			public void Given_filing_type__None__is_selected__Should_show_None_after_save()
			{
				var documentType = DocumentType.LisPendens;
				Start
					.OnHomePage().Menu().Reference().LegalDocuments()
					.AddNew()
					.UiState(
						x => x.DropDownListWithLabel("Document Type:").SetTo(documentType.Description),
						x => x.WaitUntil(y => !x.InputWithLabel("Name:").HasTextValue(""), errorMessage:"wait for name to populate"),
						x => x.InputWithId("baseFileName").SetTo(FileName),
						x => x.RadioOptionWithId("filingTypeNone").SelectIt()
					)
					.Save()
					.UiState(
						x => x.RadioOptionWithId("filingTypeNone").ShouldBeSelected()
					);
			}

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
                ExecuteRawSql("delete from LegalDocument where baseFileName = '" + FileName + "'");
			}
		}

		[TestFixture]
		public class LegalDocumentPageTestsWithoutPermissionToChangeLookUpData : BaseBrowserTestWithoutCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void LegalDocumentListTest()
			{
				Start
					.OnHomePage().Menu()
					.UiState(
						x => MenuWrapper.Controls.Admin(x).Exists().ShouldBeFalse()
					)
					.UiState(
						x => x.NavigateTo(Core.Constants.Routes.LegalDocuments())
					);
			}
		}
	}
}