namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class LetterDefendantModel : SelectedValueWithIdAndSelected
    {
        public string Name { get; set; }
        public string CauseNumber { get; set; }
        public string Capacity { get; set; }
        public string Answer { get; set; }
        public string MailingAddress { get; set; }
        public string ServiceAddress { get; set; }
    }
}