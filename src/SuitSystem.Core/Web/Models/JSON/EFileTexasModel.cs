using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class EFileTexasModel : IHaveAlert
    {
        public CodeModel Code { get; set; } = new CodeModel();

        public string CourtCode { get; set; }
        public int Id { get; set; }
        public List<CodeModel> Values { get; set; } = new List<CodeModel>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}