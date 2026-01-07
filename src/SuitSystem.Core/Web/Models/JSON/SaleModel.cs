using System;
using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class SaleModel : IHaveAlert, IHaveValidation
    {
        public string CountyName { get; set; }
        public string DeputySaleOfficer { get; set; }
        public bool UseBlankDeputy { get; set; }
        public int Id { get; set; }
        public DropDownListModel IssueDay { get; set; } = new DropDownListModel();
        public DropDownListModel IssueMonth { get; set; } = new DropDownListModel();
        public DropDownListModel ReturnDay { get; set; } = new DropDownListModel();
        public DropDownListModel ReturnMonth { get; set; } = new DropDownListModel();
        public DropDownListModel Newspaper { get; set; } = new DropDownListModel();
        public DropDownListModel SaleOfficer { get; set; } = new DropDownListModel();
        public int? IssueYear { get; set; }
        public string Name { get; set; }
        public DateTime? PublicationDate1 { get; set; }
        public DateTime? PublicationDate2 { get; set; }
        public DateTime? PublicationDate3 { get; set; }
        public int? ReturnYear { get; set; }
        public DateTime SaleDate { get; set; }
        public string SaleTime { get; set; }
        public string SaleLocation { get; set; }
        public bool IsOnline { get; set; }
        public WorkingSetDetailsModel WorkingSet { get; set; } = new WorkingSetDetailsModel();
        public bool CanBeDeleted { get; set; }
        public List<SaleCaseModel> SaleCases { get; set; } = new List<SaleCaseModel>();
        public List<SuitCaseListing> Cases { get; set; } = new List<SuitCaseListing>();
        public List<SaleCaseModel> WithdrawnSaleCases { get; set; } = new List<SaleCaseModel>();
        public int TractCount { get; set; }
        public int WithdrawnTractCount { get; set; }
        public SemanticRadioButtonListModel ReasonToRemoveTractFromSale { get; set; } = new SemanticRadioButtonListModel();
        public bool HasSaleTractsToAct { get; set; }
        public bool CanRemoveTractsFromSale { get; set; }
        public bool CanAddTractsToSale { get; set; }
        public int CasesCount { get; set; }
        public bool HasSelectedWorkingSetToAdd { get; set; }
        public KeyValue SelectedWorkingSetToAdd { get; set; } = new KeyValue();
        public List<KeyValue> OtherWorkingSetsToAdd { get; set; } = new List<KeyValue>();
        public string EntityType { get; set; }
        public EntitySortModel CaseOrder { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}