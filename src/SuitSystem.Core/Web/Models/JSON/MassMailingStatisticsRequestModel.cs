using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MassMailingStatisticsRequestModel : IHaveValidation
    {
        public int CountyId { get; set; }
        public IList<int> JurisdictionIds { get; set; } = new List<int>();
        public IList<int> SubjurisdictionIds { get; set; } = new List<int>();
        public string ReportType { get; set; }
        public string LetterTemplate { get; set; }
        public int RequesterId { get; set; }
        public int OperatorId { get; set; }
        public DateTime? LetterDateFrom { get; set; }
        public DateTime? LetterDateTo { get; set; }
        public DateTime? TransactionDateFrom { get; set; }
        public DateTime? TransactionDateTo { get; set; }
        public bool IncludeHistory { get; set; }

        public ValidationModel Validation { get; set; } = new ValidationModel
        {
            Properties = new List<PropertyValidationModel>
            {
                new PropertyValidationModel("JurisdictionId",
                    new RulesModel
                    {
                        IsRequired = true
                    })
            }
        };
        public string ClassName { get; set; }
    }

    public class MassMailingStatisticsRequestComponentModel : IAmValidatable // variation of above
    {
        [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<string> JurisdictionIds { get; set; } = new List<string>();
        [TsNull, CanBeNull, ValidationType(typeof(Subjurisdiction), FieldValidationType.DomainTypeId)]
        public IList<string> SubjurisdictionIds { get; set; } = new List<string>();
        [TsNotNull, NotNull, ValidationRequireNonEmpty]
        public string ReportType { get; set; } = "";
        [TsNull, CanBeNull]
        public string LetterTemplate { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits)] // user id
        public string RequesterId { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits)] // user id
        public string OperatorId { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string LetterDateFrom { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string LetterDateTo { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string TransactionDateFrom { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string TransactionDateTo { get; set; }
        public bool IncludeHistory { get; set; }
    }

}