using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [Serializable]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MarkReturnedModel
    {
        public string EnterprisePropertyAccountId { get; set; }
        public DateTime? ReturnDate { get; set; }
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
    }
}