using System.Diagnostics.CodeAnalysis;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
	public class RavenSuitTractCoPlaintiff
	{
		public string AccountNumber { get; set; }
		public RavenSuitTractCoPlaintiffAmount[] CoPlaintiffAmounts { get; set; }
		public int CoPlaintiffId { get; set; }
		public int CommonCoPlaintiffId { get; set; }
	}
}