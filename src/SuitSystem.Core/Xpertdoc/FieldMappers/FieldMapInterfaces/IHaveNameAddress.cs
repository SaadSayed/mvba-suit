using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveNameAddress
	{
		IList<NameAddressModelForTemplates> NameAddresses { get; set; }
	}
}