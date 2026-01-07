namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ParticipantRules
    {
        public bool IsDebtor { get; set; }
        public bool IsCustom { get; set; }
        public bool IsTrustee { get; set; }
    }
}