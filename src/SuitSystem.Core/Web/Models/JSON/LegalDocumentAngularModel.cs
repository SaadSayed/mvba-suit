using System.Collections.Generic;

using SuitSystem.Core.Models;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.eFileTexas.Model;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class LegalDocumentAngularModel : IHaveAlert
    {
        public bool IsSuitCaseType { get; set; }
        public bool IsTaxWarrantCaseType { get; set; }
        public bool IsBankruptcyCaseType { get; set; }
        public string BaseFileName { get; set; }
        public SemanticDropDownListModel DocumentType { get; set; } = new SemanticDropDownListModel();
        public EFileTexasFilingCodeConfigurationModel EFileTexasFilingCodeConfiguration { get; set; } = new EFileTexasFilingCodeConfigurationModel();
        public IList<KeyValue> FilingTypes { get; set; } = new List<KeyValue>();
        public string Id { get; set; }
        public string Name { get; set; }
        public string Inactive { get; set; }
        public bool IsInitialFiling { get; set; }
        public bool IsSubsequentFiling { get; set; }
        public IList<SimpleEFileTexasCode> OptionalServices { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public bool Inactive2 { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}