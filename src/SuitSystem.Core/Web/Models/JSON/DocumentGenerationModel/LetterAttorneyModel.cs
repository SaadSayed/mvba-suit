namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class LetterAttorneyModel : SelectedValueWithKeyAndSelected
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CauseNumber { get; set; }
        public string Address { get; set; }
    }
}