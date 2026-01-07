using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class ReactSubjurisdictionListModel
    {
        public string Id { get; set; }
        public string DisplayName { get; set; }
        public int DisplayOrderNumber { get; set; }
        public bool IsSelectForProcessing { get; set; }
        public bool Active { get; set; }
        public bool IsClient { get; set; }
        public string SubjurisdictionCode { get; set; }
    }
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SubjurisdictionModel : NavigationAngularModel, IHaveAlert, IHaveValidation
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public string ContractSortName { get; set; }
        public string SubjurisdictionCode { get; set; }
        public int DisplayOrderNumber { get; set; }
        public bool IsSelectForProcessing { get; set; }
        public bool Active { get; set; }
        public string ContractLongName { get; set; }
        public string ContractShortName { get; set; }
        public bool IsClient { get; set; }
        public string SuitName { get; set; }
        public bool SelfCollect { get; set; }
        public int JurisdictionId { get; set; }
        public decimal AttorneyFeeRate { get; set; }
        public bool IsReport { get; set; }
        public decimal Fee3311Rate { get; set; }
        public bool Fee3311Enabled { get; set; }
        public SemanticDropDownListModel PenaltyAndInterestRate { get; set; }
        public DropDownListModel Entity { get; set; }
        public string JurisdictionName { get; set; }
        public SemanticDropDownListModel ContractStatus { get; set; }
        public List<SubjurisdictionCollectionFeeModel> CollectionFees { get; set; } = new List<SubjurisdictionCollectionFeeModel>();
        public int? AddCollectionFeeEffectiveYear { get; set; }
        public decimal? AddCollectionFeeRate { get; set; }
        public string JurisdictionKey { get; set; }
        public string SubjurisdictionDataloadComment { get; set; }
        [RequiresNonNullValueForPersistence]
        public SemanticDropDownListModel SubjurisdictionType { get; set; }
        public decimal BankruptcyCollectionFeeRate { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}