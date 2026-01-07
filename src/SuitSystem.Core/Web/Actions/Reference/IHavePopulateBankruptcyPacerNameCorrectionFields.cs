using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulateBankruptcyPacerNameCorrectionFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string PacerName { get; set; }
        [NotNull]
        string CorrectedName { get; set; }
    }
}