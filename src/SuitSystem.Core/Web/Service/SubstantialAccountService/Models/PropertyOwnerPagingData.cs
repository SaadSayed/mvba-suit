using System.Collections.Generic;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Web.Service.SubstantialAccountService.Models
{

    public class PropertyOwnerPagingData
    {
        public Address Address { get; set; }
        public string OwnerName { get; set; }
        public decimal BaseTax { get; set; }
        public int FilteredPropertyAccountCount { get; set; }
        public string OwnerKey { get; set; }
        public List<string> EnterprisePropertyAccountIds { get; set; }
        public decimal TotalDue { get; set; }
        public int UnmatchedPropertyAccountCountForCriteria { get; set; }
    }
}