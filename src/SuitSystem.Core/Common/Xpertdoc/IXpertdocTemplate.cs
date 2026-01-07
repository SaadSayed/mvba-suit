using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace SuitSystem.Core.Common.Xpertdoc
{
	[SuppressMessage("ReSharper", "IdentifierTypo")]
	public interface IXpertdocTemplate
	{
		void Execute();
		void SetLicenseInfo(string XDINTERNAL_name, string XDINTERNAL_company, string XDINTERNAL_key);
		void SetOutputStream(Stream XDINTERNAL_stream);
	}
}