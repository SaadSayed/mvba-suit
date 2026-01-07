using System;
using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [Serializable]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ImportAccountsModel : IHaveAlert
    {
        public DropDownListModel Jurisdiction { get; set; } = new DropDownListModel();
        public SemanticDropDownListModel HoldType { get; set; } = new SemanticDropDownListModel();
        public string AccountNumbers { get; set; }
        public List<PropertyAccountSearchResultAngularModel> AccountInfo { get; set; }
        public List<string> MissingNumbers { get; set; }
        public List<string> SelectedAccounts { get; set; } = new List<string>();
        public List<KeyValue> Action { get; set; } = new List<KeyValue>();
        public string SelectedAction { get; set; }

        public string SelectedJurisdictionKey => Jurisdiction?.SelectedValue?.Key;
        public string SelectedHoldTypeKey => HoldType?.SelectedValue?.Key;
        public string GeoNumbers { get; set; }
        public string BatchName { get; set; }
        public string FileName { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}