using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, UsedImplicitly, TsIgnoreBase]
    public class WorkOrderFilterRequestModel : IAmValidatable
    {
        [TsNull, CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        public IList<string> JurisdictionKeys { get; set; }
        [TsNull, CanBeNull]
        public IList<string> LetterTemplateIds { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(WorkOrderStatus))]
        public string StatusId { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        public IList<string> Months { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
        public IList<string> Years { get; set; }
    }
}