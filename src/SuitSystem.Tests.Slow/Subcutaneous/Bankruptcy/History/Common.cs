using System;

using SuitSystem.Core.Web.Actions.Bankruptcy;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.History
{
    public static class Common
    {
        public static void SetRequiredFields(CreateBankruptcyCaseHistoryCommentReact.Request model)
        {
            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            model.BankruptcyCaseId = bankruptcyCase.Id.ToString();
            model.Comment = "Comment " + Guid.NewGuid();
        }
    }
}