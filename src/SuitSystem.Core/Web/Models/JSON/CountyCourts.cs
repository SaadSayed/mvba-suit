using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class CountyCourts : IHaveAlert
    {
        public int CaseId { get; set; }
        public int CountyId { get; set; }
        public string CourtType { get; set; }
        public IList<CourtModel> Courts { get; set; }
        public Message Message => Message.SuccessMessage("");
        public Alert Alert { get; set; } = Alert.Success("");
    }
}