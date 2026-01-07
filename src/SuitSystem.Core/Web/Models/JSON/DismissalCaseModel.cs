using System;

namespace SuitSystem.Core.Web.Models.JSON
{
    [Serializable]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DismissalCaseModel
    {
        public string Defendants { get; set; }
        public string Tracts { get; set; }
        public string CaseDetails { get; set; }
        public int Id { get; set; }
    }
}