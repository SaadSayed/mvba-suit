namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SettingCaseModel
    {
        public int Id { get; set; }
        public int WorkingSetCaseId { get; set; }
        public string JudgmentType { get; set; }
        public string SettingStatus { get; set; }
        public string CourtCosts { get; set; }
        public int SettingCaseId { get; set; }
        public bool IsDeactivated { get; set; }
        public int DisplayOrderNumber { get; set; }
        public bool Withdrawn { get; set; }
        public bool HasJudgment { get; set; }
    }
}