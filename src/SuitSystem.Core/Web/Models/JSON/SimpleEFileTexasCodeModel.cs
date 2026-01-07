namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SimpleEFileTexasCodeModel
    {
        public bool Selected { get; set; }
        public string Code { get; set; }
        public string FilingType { get; set; }
        public bool HasMultiplier { get; set; }
        public int? Multiplier { get; set; }
        public bool IsRequired { get; set; }
        public string Name { get; set; }
    }
}