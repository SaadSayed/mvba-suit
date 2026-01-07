using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFileTexasModelWithType : IHaveAlert
    {
        public List<CodeWithTypeModel> Codes { get; set; } = new List<CodeWithTypeModel>();

        public string CourtCode { get; set; }
        public int Id { get; set; }
        public List<CodeModel> Values { get; set; } = new List<CodeModel>();

        public Alert Alert { get; set; } = Alert.Success("");
    }
}