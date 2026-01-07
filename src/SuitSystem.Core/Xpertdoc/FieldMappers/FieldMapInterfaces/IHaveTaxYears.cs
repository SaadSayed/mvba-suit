namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveTaxYears
	{
		bool HaveMultipleTaxYears { get; set; }
		string TaxYears { get; set; }
	}

	public interface IHaveCheckDetails
	{
		string CheckAmount { get; set; }
		string CheckNumber { get; set; }
	}
}