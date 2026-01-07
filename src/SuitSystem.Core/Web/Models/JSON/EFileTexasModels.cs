using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFileTexasModels : IHaveAlert
    {
        public EFileTexasModel SuitCode { get; set; } = new EFileTexasModel();
        public EFileTexasModel TaxWarrantCode { get; set; } = new EFileTexasModel();
        public List<CodeModel> Values { get; set; } = new List<CodeModel>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}