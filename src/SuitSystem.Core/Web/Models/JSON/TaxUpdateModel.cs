using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SuitTaxUpdateModel
    {
        public string Id { get; set; }
        public List<string> ItemIds { get; set; } = new List<string>();
    }

    public class SuitTaxUpdateComponentModel : IAmValidatable // variant of above
    {
        [TsNotNull, NotNull, ValidationType(typeof(Case))]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("Tax Record")]
        public IList<string> ItemIds { get; set; } = new List<string>();
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class WorkingSetTaxUpdateModel
    {
        public IList<SuitTaxUpdateModel> Cases { get; set; } = new List<SuitTaxUpdateModel>();
    }
}