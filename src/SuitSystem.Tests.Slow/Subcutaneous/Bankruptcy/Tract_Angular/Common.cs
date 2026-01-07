using System;

using SuitSystem.Core.Domain;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_Angular
{
    public static class Common
    {
        public static void SetRequiredFields(BankruptcyTractAngularModel model, BankruptcyCase bankruptcyCase)
        {
            SetRequiredFields(model, bankruptcyCase.Id.ToString());
        }

        public static void SetRequiredFields(BankruptcyTractAngularModel model, string bankruptcyCaseId)
        {
            model.AccountNumber = Guid.NewGuid().ToString();
            model.CaseId = bankruptcyCaseId.ToInt32();
        }
        
        public static BankruptcyTract CreateBankruptcyTract(BankruptcyCase @case, string accountNumber = "aaa")
        {
            var bankruptcyTract = new BankruptcyTract
            {
                AccountNumber = accountNumber
            };
            @case.BankruptcyTracts.Add(bankruptcyTract);
            bankruptcyTract.BankruptcyCase = @case;
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Save(bankruptcyTract);
            return bankruptcyTract;
        }
    }
}