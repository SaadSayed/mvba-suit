namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DefendantRules
    {
        public bool HasCorporateInformation { get; set; }
        public bool IsFederalGovernment { get; set; }
        public bool IsLienholder { get; set; }
        public bool IsIndividual { get; set; }
        public bool IsSecretaryOfState { get; set; }
    }
}