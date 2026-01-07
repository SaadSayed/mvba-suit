using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcySuitPropertyAccounts
    {
        public List<PropertyAccountInSuitsForBankruptcyAngularModel> PropertyAccounts { get; set; } = new List<PropertyAccountInSuitsForBankruptcyAngularModel>();
        public bool HasSuitsToSelect { get; set; }
        public string ReturnResultsMessage { get; set; }
    }
}