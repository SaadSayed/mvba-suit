using System;

namespace SuitSystem.Core.Web.Models.JSON
{
    [Serializable]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TaxWarrantCaseModel
    {
        public string CaseDetails { get; set; }
        public int Id { get; set; }
    }
}