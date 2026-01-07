namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveFederalGovernmentAsDefendant
	{
		bool HasFederalGovernmentAsDefendant { get; set; }
		bool HasNonFederalDefendant { get; set; }
	}
}