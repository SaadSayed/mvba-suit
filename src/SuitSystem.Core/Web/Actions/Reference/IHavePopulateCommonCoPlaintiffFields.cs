using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateCommonCoPlaintiffFields : IAmValidatable
    {
        [NotNull]
        RequestUsAddressModel Address { get; set; }
        [NotNull, ValidationType(typeof(CoPlaintiffType))]
        string CoPlaintiffTypeId { get; set; }
        [CanBeNull]
        string ContactPersonName { get; set; }
        [CanBeNull]
        string ContactPersonTitle { get; set; }
        [NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)] // fetched from db by key in PopulateCommonCoPlaintiff
        IList<string> CountyKeys { get; set; }
        bool IncludeInJudgment { get; set; }
        bool IncludeInLetters { get; set; }
        bool IncludeInPetition { get; set; }
        [CanBeNull]
        string JudgmentLanguage { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; set; }
        [CanBeNull]
        string PetitionLanguage { get; set; }
        [NotNull, ValidationType(typeof(ScheduleDisplayType)), ValidationReplaceEmptyStringWithNull]
        string ScheduleDisplayType { get; set; }
    }
}