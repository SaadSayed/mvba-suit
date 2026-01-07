using SuitSystem.Core.Web.Actions.Bankruptcy;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.DebtorOtherBusinessNames
{
    public static class Common
    {
        public static void SetRequiredFields(UpdateBankruptcyDebtorOtherBusinessNamesReact.Request model)
        {
            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();

            model.BankruptcyCaseId = bankruptcyCase.Id.ToString();
        }
    }
}