using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.CauseList
{
	[TestFixture]
	public class GenerateCauseListTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_cited_by_Posting_and_plaintiffs_and_defendants_are_selected()
		{
			const int taxYear = 2009;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Set(x => x.Capacity = new SemanticDropDownListModel
				{
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
				})
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
				})
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectCauseList()
				.Select(DocumentType.CauseList)
				.GotoGenerationDetails()
				.Generate();

			VerifyCreatedMessages();
		}

		private static void VerifyCreatedMessages()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<CauseListTemplateData>("Subcutaneous/DocumentGeneration/TestData/causelist.json");
		}
	}
}