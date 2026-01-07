using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveSecondaryAttorney
	{
		bool HasSecondaryAttorney { get; set; }
		AttorneyModelForTemplates SecondaryAttorney { get; set; }
	}
}