using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class BankruptcyCaseTractModel2 : NavigationAngularModel, IHaveAlert, IHaveValidation
    {
        public int Id { get; set; }
        public int CaseId { get; set; }
        public string AccountNumber { get; set; }
        public string DeedReference { get; set; }
        public string AssessedName { get; set; }
        // [AllowHtml]
        public string LegalDescription { get; set; }
        public AngularUsAddressModel SitusAddress { get; set; } = new AngularUsAddressModel();
        public decimal? MarketValue { get; set; }
        public bool IsDeactivated { get; set; }
        public bool CanBeDeleted { get; set; }
        public bool IsCaseDeactivated { get; set; }
        public bool HasJudgment { get; set; }
        public int DisplayOrderNumber { get; set; }
        public SemanticDropDownListModel PropertyType { get; set; } = new SemanticDropDownListModel();
        public List<TractPropertyAccountListItemAngularModel> PropertyAccounts { get; set; } = new List<TractPropertyAccountListItemAngularModel>();
        public List<KeyValue> TractDefendants { get; set; } = new List<KeyValue>();
        public int TractNumber { get; set; }
        public string CaseDetails { get; set; }
        public List<TractCoPlaintiffListItemModel> CoPlaintiffs { get; set; } = new List<TractCoPlaintiffListItemModel>();
        public PriorSaleAngularModel PriorSale { get; set; } = new PriorSaleAngularModel();
        public MobileHomeLienAngularModel MobileHomeLien { get; set; } = new MobileHomeLienAngularModel();
        public NonMvbaClientTractAngularModel NonMvbaClient { get; set; } = new NonMvbaClientTractAngularModel();
        public bool HasPotentialCoPlaintiffs { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public DropDownListModel BatchJurisdiction { get; set; } = new DropDownListModel();
        public bool HasBatchJurisdictions { get; set; }
        public BankruptcyPropertyAccountAngularModel PropertyAccount { get; set; } = new BankruptcyPropertyAccountAngularModel();
        public Alert NoNewPropertyAccountAlert { get; set; } = Alert.Success("");
        public Alert NoNewCoPlaintiffAlert { get; set; } = Alert.Success("");
        public List<BankruptcyClaimModel2> BankruptcyClaims { get; set; } = new List<BankruptcyClaimModel2>();
        public List<TractPropertyAccountListItemAngularModel> InactivePropertyAccounts { get; set; } = new List<TractPropertyAccountListItemAngularModel>();
        public bool CanAddTracts { get; set; }
        public string CaseControlNumber { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }

    public class SuitCaseTractModel2 : NavigationAngularModel, IHaveAlert, IHaveValidation
    {
        public int Id { get; set; }
        public int CaseId { get; set; }
        public string AccountNumber { get; set; }
        public string DeedReference { get; set; }
        public string AssessedName { get; set; }
        // [AllowHtml]
        public string LegalDescription { get; set; }
        public AngularUsAddressModel SitusAddress { get; set; } = new AngularUsAddressModel();
        public decimal? MarketValue { get; set; }
        public bool IsDeactivated { get; set; }
        public bool CanBeDeleted { get; set; }
        public bool IsCaseDeactivated { get; set; }
        public bool HasJudgment { get; set; }
        public int DisplayOrderNumber { get; set; }
        public SemanticDropDownListModel PropertyType { get; set; } = new SemanticDropDownListModel();
        public List<TractPropertyAccountListItemAngularModel> PropertyAccounts { get; set; } = new List<TractPropertyAccountListItemAngularModel>();
        public List<KeyValue> TractDefendants { get; set; } = new List<KeyValue>();
        public int TractNumber { get; set; }
        public string CaseDetails { get; set; }
        public List<TractCoPlaintiffListItemModel> CoPlaintiffs { get; set; } = new List<TractCoPlaintiffListItemModel>();
        public PriorSaleAngularModel PriorSale { get; set; } = new PriorSaleAngularModel();
        public MobileHomeLienAngularModel MobileHomeLien { get; set; } = new MobileHomeLienAngularModel();
        public NonMvbaClientTractAngularModel NonMvbaClient { get; set; } = new NonMvbaClientTractAngularModel();
        public bool HasPotentialCoPlaintiffs { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public DropDownListModel BatchJurisdiction { get; set; } = new DropDownListModel();
        public bool HasBatchJurisdictions { get; set; }
        public BankruptcyPropertyAccountAngularModel PropertyAccount { get; set; } = new BankruptcyPropertyAccountAngularModel();
        public Alert NoNewPropertyAccountAlert { get; set; } = Alert.Success("");
        public Alert NoNewCoPlaintiffAlert { get; set; } = Alert.Success("");
        public List<BankruptcyClaimModel2> BankruptcyClaims { get; set; } = new List<BankruptcyClaimModel2>();
        public List<TractPropertyAccountListItemAngularModel> InactivePropertyAccounts { get; set; } = new List<TractPropertyAccountListItemAngularModel>();
        public bool CanAddTracts { get; set; }
        public string CaseControlNumber { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}