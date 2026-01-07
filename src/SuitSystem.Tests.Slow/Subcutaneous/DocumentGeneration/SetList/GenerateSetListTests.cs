using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.SetList
{
	[TestFixture]
	public class GenerateSetListTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_for_all_cases_in_set_list_with_judgment_types()
		{
			WorkingSetListItemModel workingSetModel = null;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSettingWorkingSet()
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
                .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSetting(workingSetModel)
				.GotoGenerateDocuments()
				.SelectSetList()
				.Select(DocumentType.SetList)
				.GotoGenerationDetails()
				.Generate();

			var setListTemplateData = ITestFileSystemExtensions.VerifyDataMessageContent<SetListTemplateData>("Subcutaneous/DocumentGeneration/TestData/setlist.json");
			setListTemplateData.JudgmentCases.Count.ShouldBeEqualTo(1);
		}
	}
}