using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[DomainEntityUIDescription("CaseFee")]
	public class RavenSuitCaseFee : IDisplayOrder, IRavenChildObject
	{
		public int CaseFeeId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public decimal Amount { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Description { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Type { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Payee { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool Paid { get; set; }
		public int DisplayOrderNumber { get; set; }

		public int GetDbId()
		{
			return CaseFeeId;
		}
	}
}