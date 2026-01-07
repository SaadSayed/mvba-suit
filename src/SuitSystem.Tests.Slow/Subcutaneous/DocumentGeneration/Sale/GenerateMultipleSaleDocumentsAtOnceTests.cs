using System;
using System.Collections.Generic;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Sale
{
	[TestFixture]
	public class GenerateMultipleSaleDocumentsAtOnceTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Requesting_multiple_sale_documents_should_trigger_only_one_message_per_document_type()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			DefendantAngularModel defendant = null;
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
			                   .GetModel(x => tract1 = x)
			                   .NewPropertyAccount()
			                   .Save()
			                   .ReturnToCase()
			                   .NewTract()
			                   .Save()
			                   .GetModel(x => tract2 = x)
			                   .NewPropertyAccount()
			                   .Save()
			                   .ReturnToCase()
			                   .NewDefendant()
			                   .GetModel(x => defendant = x)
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
				.SelectTract(tract1.Id)
				.SelectTract(tract2.Id)
				.AddTractsToSale()
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.BidSheet)
				.Select(DocumentType.NoticeOfSale)
				.Select(DocumentType.NoticeOfSaleCoverLetter)
				.GotoGenerationDetails()
				.Set(x => x.Defendants = new List<LetterDefendantModel>
					                                 {
						                                 new LetterDefendantModel
						                                 {
															 Id = defendant.Id,
															 Selected = true
														 }
					                                 })
				.Set(x => x.Tracts = new List<KeyValue>
					                             {
						                             new KeyValue(tract1.Id, ""),
						                             new KeyValue(tract2.Id, "")
					                             })
				.Generate();

			GetNumberOfDocumentGenerationMessageRequests(3).ShouldBeEqualTo(3); // bidsheet, notice of sale, notice of sale cover letter
		}
	}
}