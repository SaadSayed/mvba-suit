using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveCountyClerk
	{
		ContactDetails ClerkContactDetails { get; set; }
		string ClerkName { get; set; }
		bool ClerkHandlesCiteByPost { get; set; }
	}
}