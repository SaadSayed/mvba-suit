using System;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class CoPlaintiffDeleteTests : SubcutaneousIntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_a_CoPlaintiff_that_has_Amounts_in_an_active_Tract__should_not_be_able_to_delete_the_CoPlaintiff()
		{
			var coPlaintiffAmountType = TestObjects.AnyCommonCoPlaintiffAmountType;
			var delinquencyDate = new DateTime(2011, 8, 29);
			const decimal baseAmount = 121.50m;

			var commonCoPlaintiff = TestObjects.AnyCommonCoPlaintiff;
			SuitCoPlaintiffModel coPlaintiff = null;
			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
			        .NewCoPlaintiff()
			        .SetCoPlaintiff(commonCoPlaintiff)
			        .GetModel(x => coPlaintiff = x)
			        .Save()
			        .ReturnToCase()
			        .NewTract()
			        .Save()
			        .NewCoPlaintiff()
                    .SelectACommonCoPlaintiff()
                    .Save()
			        .NewCoPlaintiffAmount(coPlaintiffAmountType, delinquencyDate.Year, delinquencyDate, baseAmount)
			        .Update()
			        .ReturnToCase()
			        .EditCoPlaintiff(coPlaintiff)
			        .Delete(DeleteSuitCoPlaintiffByIdAngular.MessageCannotDeleteACoPlaintiffThatHasAmountsInTheCase, false, 422);
		}

		[Test][Retry(2)]
		public void Given_a_CoPlaintiff_that_only_has_Amounts_in_a_dismissed_Tract__should_be_able_to_delete_the_CoPlaintiff()
		{
			var coPlaintiffAmountType = TestObjects.AnyCommonCoPlaintiffAmountType;
			var delinquencyDate = new DateTime(2011, 8, 29);
			const decimal baseAmount = 121.50m;

			var commonCoPlaintiff = TestObjects.AnyCommonCoPlaintiff;
			SuitCoPlaintiffModel coPlaintiff = null;
			SuitCaseTractModel3 tract = null;
			Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
                    .ReturnToCase()
			        .NewCoPlaintiff()
			        .SetCoPlaintiff(commonCoPlaintiff)
			        .GetModel(x => coPlaintiff = x)
			        .Save()
			        .ReturnToCase()
			        .NewTract()
			        .Save()
			        .GetModel(x => tract = x)
			        .NewCoPlaintiff()
                    .SelectACommonCoPlaintiff()
                    .Save()
			        .NewCoPlaintiffAmount(coPlaintiffAmountType, delinquencyDate.Year, delinquencyDate, baseAmount)
			        .Update()
			        .ReturnToCase()
			        .EditTract(tract)
			        .Dismiss()
			        .EditCoPlaintiff(coPlaintiff)
			        .Delete("Co-Plaintiff was successfully deleted");
		}
	}
}