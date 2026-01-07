using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [Serializable]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class RemoveReturnDateModel
    {
        public string EnterprisePropertyAccountId { get; set; }
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
    }
}