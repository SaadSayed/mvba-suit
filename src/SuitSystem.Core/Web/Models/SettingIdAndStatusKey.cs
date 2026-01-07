using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models
{

    public class SettingIdAndStatusKey
    {
        public int Id { get; set; }
        /// <summary>
        /// status Key
        /// </summary>
        [TsNull, CanBeNull, ValidationType(typeof(SettingStatus))]
        public string Value { get; set; }
    }
}