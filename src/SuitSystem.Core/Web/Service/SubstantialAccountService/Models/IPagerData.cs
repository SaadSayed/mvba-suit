using System.Collections.Generic;

namespace SuitSystem.Core.Web.Service.SubstantialAccountService.Models
{
    public interface IPagerData<T>
    {
        List<T> List { get; set; }
        int PageSize { get; set; }
        int TotalCount { get; set; }
    }
}