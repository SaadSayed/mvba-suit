using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[UsedImplicitly]
	public class SuitCaseFeeNewTests
	{
		[TestFixture]
		public class Add_a_Case_Fee : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Given_Type__Ad_Litem_Fee__Description__Ad_Litem_Fee__no_Payee_zero_amount_not_paid()
			{
				Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewCaseFee()
					.Set(x => x.Description = SuitCaseFeeType.AdLitem.Description)
					.Set(x => x.Amount = 0)
					.Set(x => x.Paid = false)
					.Set(x => x.CaseFeeType = new SemanticDropDownListModel
					{
						SelectedValue = GetSuitCaseFeeTypesDropDownList.GetItem(SuitCaseFeeType.AdLitem)
					})
					.Save();

				var caseFees = Repository.GetAll<CaseFee>().ToList();
				caseFees.Count.ShouldBeEqualTo(1);

				var caseFee = caseFees.First();
				caseFee.Description.ShouldBeEqualTo(SuitCaseFeeType.AdLitem.Description);
				caseFee.Amount.ShouldBeEqualTo(0);
				caseFee.Paid.ShouldBeFalse();
				caseFee.Type.ShouldBeEqualTo(SuitCaseFeeType.AdLitem);
			}

			[Test][Retry(2)]
			public void Given_a_CaseFee_is_added_then_the_Type_is_changed_and_Save_is_clicked_should_update_the_Case_Fee()
			{
				Wrappers.Subcutaneous
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewCaseFee()
					.Set(x => x.Description = SuitCaseFeeType.AdLitem.Description)
					.Set(x => x.Amount = 0)
					.Set(x => x.Paid = false)
					.Set(x => x.CaseFeeType = new SemanticDropDownListModel
					{
						SelectedValue = GetSuitCaseFeeTypesDropDownList.GetItem(SuitCaseFeeType.AdLitem)
					})
					.Save()
					.Set(x => x.CaseFeeType = new SemanticDropDownListModel
					{
						SelectedValue = GetSuitCaseFeeTypesDropDownList.GetItem(SuitCaseFeeType.Liens)
                    })
					.Update();

				var caseFees = Repository.GetAll<CaseFee>().ToList();
				caseFees.Count.ShouldBeEqualTo(1);

				var caseFee = caseFees.First();
				caseFee.Description.ShouldBeEqualTo(SuitCaseFeeType.AdLitem.Description);
				caseFee.Amount.ShouldBeEqualTo(0);
				caseFee.Paid.ShouldBeFalse();
				caseFee.Type.ShouldBeEqualTo(SuitCaseFeeType.Liens);
			}
		}
	}
}