using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class PlaintiffDeleteTests : SubcutaneousIntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_a_Plaintiff_that_has_Tax_records_in_an_active_Tract__should_not_be_able_to_delete_the_plaintiff()
		{
			var subjurisdiction = TestObjects.AnySubjurisdiction;
			SuitCasePartyModel plaintiff = null;
			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
                    .NewPlaintiff()
			        .AsMvbaClient()
			        .SetMvbaClient(subjurisdiction)
			        .GetModel(x => plaintiff = x)
			        .Save()
			        .ReturnToCase()
			        .NewTract()
			        .Save()
			        .NewPropertyAccount()
			        .Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
			        .Update()
			        .ReturnToCase()
			        .EditPlaintiff(plaintiff)
			        .Delete(DeleteSuitCasePartyByIdAngular.MessageCannotDeleteAPartyThatHasTaxRecordsInTheCase, expectSuccess:false, expectedStatusCode: 422);
		}

		[Test][Retry(2)]
		public void Given_a_Plaintiff_that_only_has_Tax_records_in_a_dismissed_Tract__should_be_able_to_delete_the_plaintiff()
		{
			var subjurisdiction = TestObjects.AnySubjurisdiction;
			SuitCasePartyModel plaintiff = null;
			SuitCaseTractModel3 tract = null;
			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
                    .NewPlaintiff()
			        .AsMvbaClient()
			        .SetMvbaClient(subjurisdiction)
			        .GetModel(x => plaintiff = x)
			        .Save()
			        .ReturnToCase()
			        .NewTract()
			        .Save()
			        .GetModel(x => tract = x)
			        .NewPropertyAccount()
			        .Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
			        .Update()
			        .ReturnToCase()
			        .EditTract(tract)
			        .Dismiss()
			        .EditPlaintiff(plaintiff)
			        .Delete();
		}
	}
}