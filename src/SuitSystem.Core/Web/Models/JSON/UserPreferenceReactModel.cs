using System.Collections.Generic;

using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class UserPreferenceReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string DomainId { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<string> SettingIds { get; set; } = new List<string>();
        [TsNotNull, NotNull]
        public string UserKey { get; set; } = "";
        [TsNotNull, NotNull]
        public string Type { get; set; } = "";
        [TsNotNull, NotNull]
        public string Version { get; set; } = "";
    }
}