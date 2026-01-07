using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class KeyValueList : IHaveAlert
    {
        public IList<KeyValue> Items { get; set; } = new List<KeyValue>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}