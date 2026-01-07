using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadNewAccountsModel : IHaveAlert
    {
        public List<DataloadNewAccountDetailsModel> Added { get; } = new List<DataloadNewAccountDetailsModel>();

        public string FileName { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}