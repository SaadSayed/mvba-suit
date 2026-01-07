using System.Collections.Generic;

using SuitSystem.Core.Common;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ConfigureCourtsModel : IHaveMessage, IHaveAlert, IHaveValidation
    {
        public string CountyName { get; set; }
        public List<KeyValue> MatchingStateCourts { get; set; } = new List<KeyValue>();
        public List<KeyValue> NonMatchingStateCourts { get; set; } = new List<KeyValue>();
        public EFilingConfigurationModel EFilingConfig { get; set; } = new EFilingConfigurationModel();
        public int Id { get; set; }
        public MultiSelectModel StateCourt { get; set; } = new MultiSelectModel();

        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}