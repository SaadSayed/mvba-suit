using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Sale
{
	[TestFixture]
	public class SheriffsReturnTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
        [Test][Retry(2)]
        [Ignore("Sale date")]
        public void Can_generate_if_there_is_a_re_sale()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;
			var suit = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tract = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToCase();

            suit
                .Edit()
                .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update()
                .ReturnToCase()
				.EditTract(tract)
				.AddPriorSale()
				.SavePriorSale()
				.ReturnToCase()
				.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(activeWorkingSet)
				.GoToAddTracts()
				.SelectTract(tract.Id)
				.AddTractsToSale()
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.SheriffsReturn)
				.GotoGenerationDetails()
				.Generate();

			var saleTemplateData = ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/sheriffs_return_resale.json");
			saleTemplateData.ReSaleCases.Count.ShouldBeGreaterThan(0);

			var repository = IoCUtility.GetInstance<IRepository>();
			var saleEvents = repository.GetAll<SaleEvent>().ToList();
			saleEvents.Count.ShouldBeEqualTo(1);
			saleEvents.First().Document.ShouldBeEqualTo(DocumentType.SheriffsReturn);

			var caseEvents = repository.GetAll<CaseEvent>().ToList();
			caseEvents.Count.ShouldBeEqualTo(1);
			caseEvents.First().Document.ShouldBeEqualTo(DocumentType.SheriffsReturn);
		}

		[Test][Retry(2)]
		public void Can_generate_if_there_is_a_sale()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;
			var suit = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtType.SelectedValue = GetCourtTypesDropDownList.GetItem(CourtType.District))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tract = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToCase();

            suit
                .Edit()
                .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update()
				.ReturnToCase()
				.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(activeWorkingSet)
				.GoToAddTracts()
				.SelectTract(tract.Id)
				.AddTractsToSale()
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.SheriffsReturn)
				.GotoGenerationDetails()
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/sheriffs_return.json");
		}
	}
}