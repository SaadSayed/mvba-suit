using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHaveCreateSubjurisdictionFields : IHavePopulateSubjurisdictionFields
    {
        [NotNull]
        string SubjurisdictionCode { get; set; }
    }
    public interface IHavePopulateSubjurisdictionFields : IAmValidatable
    {
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
        string JurisdictionId { get; }
        [NotNull]
        string ContractLongName { get; }
        [NotNull]
        string ContractShortName { get; }
        [NotNull, ValidationRequireNonEmpty]
        string ContractSortName { get; }
        [NotNull, ValidationType(typeof(ContractStatus))]
        DropDownListRequestModelHavingSelectedValueWithKey ContractStatus { get; }
        [NotNull, ValidationType(typeof(SubjurisdictionType))]
        DropDownListRequestModelHavingSelectedValueWithKey SubjurisdictionType { get; }
        [CanBeNull]
        string SuitName { get; }
        bool SelfCollect { get; }
        [CanBeNull, ValidationType(typeof(Entity), FieldValidationType.DomainTypeId), ValidationReplaceZeroValueWithNull]
        DropDownListRequestModelHavingSelectedValueWithId Entity { get; }
        bool IsReport { get; }
        bool IsClient { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey PenaltyAndInterestRate { get; }
        [CanBeNull, ValidationType(FieldValidationType.NonNegativeRate)]
        string AttorneyFeeRate { get; }
        [CanBeNull, ValidationType(FieldValidationType.NonNegativeRate)]
        string BankruptcyCollectionFeeRate { get; }
        bool IsSelectForProcessing { get; }
        [CanBeNull, ValidationType(FieldValidationType.NonNegativeRate)]
        string Fee3311Rate { get; }
        bool Fee3311Enabled { get; }
        [CanBeNull]
        IList<SubjurisdictionCollectionFeeComponentModel> CollectionFees { get; }
        [CanBeNull]
        string SubjurisdictionDataloadComment { get; }
    }
}