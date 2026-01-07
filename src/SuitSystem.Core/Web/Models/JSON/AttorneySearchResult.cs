using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class AttorneySearchResult : IHaveAlert, IHaveMessage
    {
// ReSharper disable NotAccessedField.Global
        public List<AttorneyLookupModel> Items = new List<AttorneyLookupModel>();
// ReSharper restore NotAccessedField.Global
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}