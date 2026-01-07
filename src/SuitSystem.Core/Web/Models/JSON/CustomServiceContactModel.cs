namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CustomServiceContactModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int Id { get; set; }
        public int EnvelopeId { get; set; }
    }
}