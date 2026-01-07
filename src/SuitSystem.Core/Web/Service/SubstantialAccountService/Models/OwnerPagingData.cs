using System.Collections.Generic;

namespace SuitSystem.Core.Web.Service.SubstantialAccountService.Models
{

    public class OwnerPagingData
    {
        public List<PropertyOwnerPagingData> List { get; set; } = new List<PropertyOwnerPagingData>();
        public int TotalCount { get; set; }
    }
}