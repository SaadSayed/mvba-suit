using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveSalesOfficer
	{
		string SalesOfficer { get; set; }
		ContactDetails SalesOfficerAddress { get; set; }
		string SalesOfficerName { get; set; }
	}
}