using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class PropertyOwnerSearchModel
    {
        public string OwnerName { get; set; }
        public Address Address { get; set; }
        public string OwnerAddress { get; set; }
        public decimal BaseTax { get; set; }
        public decimal TotalDue { get; set; }
        public int UnmatchedPropertyAccountCountForCriteria { get; set; }
        public int FilteredPropertyAccountCount { get; set; }
        public int TotalPropertyAccountCount { get; set; }
        public bool IsMoreThanInlineCountLimit { get; set; }
        public IList<string> EnterprisePropertyAccountIds { get; set; }
        [CanBeNull]
        public IList<PropertyAccountSearchResultAngularModel> PropertyAccounts { get; set; }
        public string OwnerKey { get; set; }
    }
}