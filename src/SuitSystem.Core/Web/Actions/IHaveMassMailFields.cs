using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions
{
    public interface IHaveMassMailFields
    {
        [NotNull, ValidationRequireNonEmpty]
        string WorkOrderNumber { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Dataload { get; }
        [CanBeNull]
        string BatchId { get; }
        [CanBeNull, ValidationType(typeof(MassMailRunType))]
        string RunType { get; }
        [CanBeNull, ValidationType(typeof(AmountType))]
        string TaxType { get; }
        [CanBeNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        string TaxMin { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        string TaxMax { get; set; }
        bool AggregateTaxDueByOwner { get; }
        [CanBeNull]
        string ReportComments { get; }
        [CanBeNull, ValidationType(typeof(MassMailFileFormat))]
        string FileFormat { get; }
    }
}