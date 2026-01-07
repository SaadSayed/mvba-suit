using System.Collections.Generic;
using System.Linq;
using System.Text;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Service.SubstantialList
{
	public static class IEnumerable_EnterprisePropertyAccountExtensions
	{
		public static IEnumerable<PropertyAccountRowWithFilterLog> ToPropertyAccountRows(this IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, StringBuilder messageLog = null)
		{
			var rows = PropertyAccountIndex.Convert(enterprisePropertyAccounts, messageLog).ToList();
			return rows;
		}
	}
}