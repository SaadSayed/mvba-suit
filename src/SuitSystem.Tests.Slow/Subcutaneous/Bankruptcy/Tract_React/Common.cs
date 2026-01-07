using System;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_React
{
    public static class Common
    {
        public static void SetRequiredFields(CreateBankruptcyTractReact.Request model, string bankruptcyCaseId = null)
        {
            if (bankruptcyCaseId is null)
            {
                var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
                bankruptcyCaseId = bankruptcyCase.Id.ToString();
            }

            model.BankruptcyCaseId = bankruptcyCaseId;
            model.AccountNumber = Guid.NewGuid().ToString();
            model.PropertyTypeKey = PropertyAccountType.Real.Key;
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