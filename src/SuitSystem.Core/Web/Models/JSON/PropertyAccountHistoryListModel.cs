using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountHistoryListModel
    {
        public Alert Alert { get; set; } = Alert.Success("");
        public List<PropertyAccountHistoryModel> Items { get; set; } = new List<PropertyAccountHistoryModel>();
        public List<PropertyAccountHistoryModel> DeletedItems { get; set; } = new List<PropertyAccountHistoryModel>();
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
        public PropertyAccountHistoryModel LastWorksheet { get; set; } = new PropertyAccountHistoryModel();
        public PropertyAccountHistoryModel AddComment { get; set; } = new PropertyAccountHistoryModel();
        public DateTime CurrentDate { get; set; }
        public bool HasDeletedComments { get; set; }
    }
}