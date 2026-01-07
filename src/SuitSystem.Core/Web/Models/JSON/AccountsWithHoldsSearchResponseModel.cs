using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Service.SubstantialAccountService.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [Serializable]
    public class AccountsWithHoldsSearchResponseModel : IPagerData<AccountHoldInfo>, IHaveAlert
    {
        public string ReturnResultsMessage { get; set; }
        [CanBeNull]
        public AccountPagingData PagingData { get; set; }
        public IHaveHoldReportFields RequestModel { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
        public List<AccountHoldInfo> List { get; set; } = new List<AccountHoldInfo>();
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int TotalCount { get; set; }
    }
}