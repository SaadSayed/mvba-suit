using System;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claimants
{
    public static class Common
    {
        public static void SetRequiredFields(CreateMultipleBankruptcyClaimantsReact.Request model, string bankruptcyCaseId = null)
        {
            if (bankruptcyCaseId is null)
            {
                var bankruptcyCase = Case_React.Common.CreateBankruptcyCase();
                bankruptcyCaseId = bankruptcyCase.Id.ToString();
            }

            model.BankruptcyCaseId = bankruptcyCaseId;
            var jurisdiction = TestObjects.AnyJurisdiction;
            model.JurisdictionKeys.Add(new Random().Next(2) == 1 ? jurisdiction.Key : jurisdiction.Id.ToString());
        }
    }
}