using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class IntervenorDeleteTests : SubcutaneousIntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_a_Intervenor_that_has_Tax_records_in_an_active_Tract__should_not_be_able_to_delete_the_Intervenor()
		{
			var subjurisdiction = TestObjects.AnySubjurisdiction;
			SuitCasePartyModel intervenor = null;
			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
                    .NewIntervenor()
			        .SetMvbaClient(subjurisdiction)
			        .GetModel(x => intervenor = x)
			        .Save()
			        .ReturnToCase()
			        .NewTract()
			        .Save()
			        .NewPropertyAccount()
			        .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
			        .Update()
			        .ReturnToCase()
			        .EditIntervenor(intervenor)
			        .Delete(DeleteSuitCasePartyByIdAngular.MessageCannotDeleteAPartyThatHasTaxRecordsInTheCase, false, 422);
		}

		[Test][Retry(2)]
		public void Given_a_Intervenor_that_only_has_Tax_records_in_a_dismissed_Tract__should_be_able_to_delete_the_Intervenor()
		{
			var subjurisdiction = TestObjects.AnySubjurisdiction;
			SuitCasePartyModel intervenor = null;
			SuitCaseTractModel3 tract = null;
			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
                    .NewIntervenor()
			        .SetMvbaClient(subjurisdiction)
			        .GetModel(x => intervenor = x)
			        .Save()
			        .ReturnToCase()
			        .NewTract()
			        .Save()
			        .GetModel(x => tract = x)
			        .NewPropertyAccount()
			        .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
			        .Update()
			        .ReturnToCase()
			        .EditTract(tract)
			        .Dismiss()
			        .EditIntervenor(intervenor)
			        .Delete("Intervenor was successfully deleted");
		}
	}
}