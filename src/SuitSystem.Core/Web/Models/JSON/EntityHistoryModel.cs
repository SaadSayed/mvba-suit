using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EntityHistoryModel : IHaveAlert
    {
        public string Details { get; set; }
        public int EntityId { get; set; }
        [TrimmedValueMaxLength(4000)]
        public string Comment { get; set; }

        public List<KeyValue> Filters { get; set; } = new List<KeyValue>();
        public List<EventListItemAngularModel> Events { get; set; } = new List<EventListItemAngularModel>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}