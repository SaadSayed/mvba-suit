namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PenaltyAndInterestRateAngularModel : IHaveAlert, IHaveValidation
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public bool CalculateFees { get; set; }
        public int EffectiveTaxYear { get; set; }
        public SemanticDropDownListModel InterestCalcType { get; set; }
        public string NewInterestMonthlyRate { get; set; }
        public string OldInterestMonthlyRate { get; set; }
        public string PenaltyMaxRate { get; set; }
        public string PenaltyMonthlyRate { get; set; }
        public string PenaltyRateOffset { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}