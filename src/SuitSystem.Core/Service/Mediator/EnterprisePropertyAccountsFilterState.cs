using System.Collections.Generic;

using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Service.Mediator
{
	public class EnterprisePropertyAccountsFilterState
	{
		public SubstantialListQueryModel QueryModel { get; set; }
		public IEnumerable<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; set; }
	}
}