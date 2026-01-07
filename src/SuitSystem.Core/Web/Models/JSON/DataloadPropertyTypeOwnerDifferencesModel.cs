using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadPropertyTypeOwnerDifferencesModel : IHaveAlert
    {
        public List<DataloadOwnerDifferencesModel> Changes { get; } = new List<DataloadOwnerDifferencesModel>();

        public string FileName { get; set; }
        public string PropertyTypeCode { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}