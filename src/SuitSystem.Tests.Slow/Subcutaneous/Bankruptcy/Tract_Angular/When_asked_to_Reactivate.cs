using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_Angular
{
    [TestFixture]
    public class When_asked_to_Reactivate : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
    {
        [Test][Retry(2)]
        public void Reactivate_a_tract()
        {
            BankruptcyTractAngularModel tractModel = null;
            var jurisdiction = TestObjects.AnyJurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewBankruptcy()
                .Save()
                .NewTract()
                .Set(x => x.AccountNumber = "A1234")
                .Save()
                .GetModel(x => tractModel = x)
                .NewPropertyAccount()
                .Set(x => x.AccountNumber = "A1234")
                .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
                .Save()
                .ReturnToBankruptcyTract()
                .Dismiss()
                .ReactivateTract(tractModel.Id);

            var tract = Repository.TryGet<BankruptcyTract>(tractModel.Id.ToInt32());
            tract.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
            tract.Inactive.ShouldBeFalse();
        }
    }
}