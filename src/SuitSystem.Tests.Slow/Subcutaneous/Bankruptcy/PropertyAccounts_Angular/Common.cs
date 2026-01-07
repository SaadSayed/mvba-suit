using System;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_Angular
{
    public static class Common
    {
        public static void SetRequiredFields(BankruptcyPropertyAccountAngularModel model, BankruptcyTract bankruptcyTract)
        {
            model.AccountNumber = Guid.NewGuid().ToString();
            var jurisdiction = TestObjects.AnyJurisdiction;
            model.Jurisdiction = new DropDownListModel
            {
                SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction)
            };
            model.TractId = bankruptcyTract.Id;
            model.PropertyType = new SemanticDropDownListModel
            {
                SelectedValue = new DropDownListItemModel
                {
                    Key = PropertyAccountType.Real.Key
                }
            };
        }

        public static void SetRequiredFields(BankruptcyPropertyAccountAngularModel model, BankruptcyTractAngularModel bankruptcyTract)
        {
            model.AccountNumber = Guid.NewGuid().ToString();
            var jurisdiction = TestObjects.AnyJurisdiction;
            model.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction);
            model.TractId = bankruptcyTract.Id.ToInt32();
            model.PropertyType.SelectedValue = new DropDownListItemModel
            {
                Key = PropertyAccountType.Real.Key
            };
        }

        public static BankruptcyTract CreateCaseAndTract()
        {
            var @case = Case_Angular.Common.CreateBankruptcyCase();

            var bankruptcyTract = Tract_Angular.Common.CreateBankruptcyTract(@case);
            return bankruptcyTract;
        }

        public static BankruptcyPropertyAccount CreateBankruptcyPropertyAccount(BankruptcyTract tract, string accountNumber = "aaa")
        {
            var bankruptcyPropertyAccount = new BankruptcyPropertyAccount
            {
                AccountNumber = accountNumber
            };
            tract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);
            bankruptcyPropertyAccount.BankruptcyTract = tract;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Save(bankruptcyPropertyAccount);
            return bankruptcyPropertyAccount;
        }

        public static TaxRecordAngularModel CreateTaxRecord()
        {
            return new TaxRecordAngularModel
            {
                BaseTax = 10,
                SubjurisdictionId = TestObjects.AnySubjurisdiction.Id,
                TaxYear = 2022
            };
        }

    }
}