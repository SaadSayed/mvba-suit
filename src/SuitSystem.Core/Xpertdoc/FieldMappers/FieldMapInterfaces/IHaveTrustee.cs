using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveTrustee
	{
		ParticipantModelForTemplates Trustee { get; set; }
	}
}