using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SuitBankruptcyPropertyAccounts
    {
        public List<PropertyAccountsInBankruptciesForCase> PropertyAccounts { get; set; } = new List<PropertyAccountsInBankruptciesForCase>();
        public string ReturnResultsMessage { get; set; }
        public bool HasBankruptciesToSelect { get; set; }
    }
}