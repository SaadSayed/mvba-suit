namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveCourtCosts
	{
		string CourtCosts { get; set; }
		string CourtCostsWithTitleResearchExpenses { get; set; }
		bool HasCourtCosts { get; set; }
		bool HasTitleResearchExpenses { get; set; }
		string TitleResearchExpenses { get; set; }
	}
}