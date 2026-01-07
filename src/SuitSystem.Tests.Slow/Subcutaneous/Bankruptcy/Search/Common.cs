using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Bankruptcy;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Search
{
    public static class Common
    {
        public static void SetSearchFields(AdvancedSearchBankruptciesReact.Request model, BankruptcyCase bankruptcyCase)
        {
            model.BankruptcyStatusTypes = new List<string>(new[] { bankruptcyCase.Status.Key });
            model.PageSize = GetMenuModel.PageSize;
            model.PageNumber = 1;
        }
    }
}