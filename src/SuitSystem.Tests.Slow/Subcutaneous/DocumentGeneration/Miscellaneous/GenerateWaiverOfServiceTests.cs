using System;
using System.Collections.Generic;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Miscellaneous
{
	[TestFixture]
	public class GenerateWaiverOfServiceTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_individual_defendants_and_defendants_are_selected()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 11, 1));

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
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectSuitMiscellaneous()
				.Select(DocumentType.WaiverOfService)
				.GotoGenerationDetails()
				.Set(x => x.DefendantsForWaiverOfService.ForEach(y=>y.Selected = true))
				.Set(x => x.NotaryCounty = county.Name)
				.Set(x => x.SignMonth = new DropDownListRequestModelHavingSelectedValueWithId
                {
                    SelectedValue = GetMonthsDropDownList.GetItem(3)
                })
				.Set(x => x.SignDay = new DropDownListRequestModelHavingSelectedValueWithId
                {
                    SelectedValue = GetDaysDropDownList.GetItem(13)
                })
				.Set(x => x.SignYear = 2019.ToString())
				.Generate();

			VerifyCreatedMessages_ForDefendants();
		}

		private static void VerifyCreatedMessages_ForDefendants()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<MiscellaneousTemplateData>("Subcutaneous/DocumentGeneration/TestData/waiver_of_service.json");
		}
	}
}