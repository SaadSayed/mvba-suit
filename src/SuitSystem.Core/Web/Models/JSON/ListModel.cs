using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class ListModel<T> : IHaveAlert, IHaveMessage
    {
        public ListModel()
        {
        }

        public ListModel(List<T> items, Alert alert = null)
        {
            Items = items;
            Alert = alert ?? Alert.Empty();
        }

        public List<T> Items { get; set; }
        public bool IsDeactivated { get; set; }
        public string Name { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; } // for service contact search on intervenor page
    }
}