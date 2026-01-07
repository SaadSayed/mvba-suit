using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TractRequestModel
    {
        public int CaseId { get; set; }
        public List<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        public string EnterprisePropertyAccountId { get; set; }
    }
}