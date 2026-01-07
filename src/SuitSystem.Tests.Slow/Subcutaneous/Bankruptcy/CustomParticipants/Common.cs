using System;

using SuitSystem.Core.Web.Actions.Bankruptcy;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.CustomParticipants
{
    public static class Common
    {
        public static void SetRequiredFields(CreateBankruptcyCustomParticipantReact.Request model, string bankruptcyCaseId = null)
        {
            if (bankruptcyCaseId is null)
            {
                var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
                bankruptcyCaseId = bankruptcyCase.Id.ToString();
            }

            model.BankruptcyCaseId = bankruptcyCaseId;
            model.Name = Guid.NewGuid().ToString();
            model.CustomParticipantType = "Foo";
        }
    }
}