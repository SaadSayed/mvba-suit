using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadSubjurisdictionBaseTaxDifferencesModel : IHaveAlert
    {
        public List<DataloadBaseTaxDifferencesModel> Changes { get; } = new List<DataloadBaseTaxDifferencesModel>();

        public string FileName { get; set; }
        public string SubjurisdictionCode { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}