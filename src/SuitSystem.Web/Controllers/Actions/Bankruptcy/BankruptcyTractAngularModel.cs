using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

using SuitSystem.Core;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.Actions.Bankruptcy
{
    public class BankruptcyTractAngularModel : NavigationAngularModel, IHaveAlert, IHaveValidation
    {
        public string Id { get; set; }
        public int CaseId { get; set; }
        public string AccountNumber { get; set; }
        public string DeedReference { get; set; }
        public string AssessedName { get; set; }
        [AllowHtml]
        public string LegalDescription { get; set; }
        public AngularUsAddressModel SitusAddress { get; set; } = new AngularUsAddressModel();
        public decimal? MarketValue { get; set; }
        public bool IsDeactivated { get; set; }
        public bool CanBeDeleted { get; set; }
        public bool IsCaseDeactivated { get; set; }
        public bool HasJudgment { get; set; }
        public int DisplayOrderNumber { get; set; }
        public SemanticDropDownListModel PropertyType { get; set; } = new SemanticDropDownListModel();
        public IList<TractPropertyAccountListItemAngularModel> PropertyAccounts { get; set; } = new List<TractPropertyAccountListItemAngularModel>();
        public IList<KeyValue> TractDefendants { get; set; } = new List<KeyValue>();
        public int TractNumber { get; set; }
        public string CaseDetails { get; set; }
        public List<TractCoPlaintiffListItemModel> CoPlaintiffs { get; set; } = new List<TractCoPlaintiffListItemModel>();
        public PriorSaleAngularModel PriorSale { get; set; } = new PriorSaleAngularModel();
        public MobileHomeLienAngularModel MobileHomeLien { get; set; } = new MobileHomeLienAngularModel();
        public NonMvbaClientTractAngularModel NonMvbaClient { get; set; } = new NonMvbaClientTractAngularModel();
        public bool HasPotentialCoPlaintiffs { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public DropDownListModel BatchJurisdiction { get; set; } = new DropDownListModel();
        public bool HasBatchJurisdictions => BatchJurisdiction.Values.Any();
        public BankruptcyPropertyAccountAngularModel PropertyAccount { get; set; } = new BankruptcyPropertyAccountAngularModel();
        public Alert NoNewPropertyAccountAlert { get; set; } = Alert.Success("");
        public Alert NoNewCoPlaintiffAlert { get; set; } = Alert.Success("");
        public IList<BankruptcyClaimModel2> BankruptcyClaims { get; set; } = new List<BankruptcyClaimModel2>();
        public IList<TractPropertyAccountListItemAngularModel> InactivePropertyAccounts { get; set; } = new List<TractPropertyAccountListItemAngularModel>();
        public bool CanAddTracts { get; set; }
        public string CaseControlNumber { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}