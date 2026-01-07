using System.Collections.Generic;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Common.Services
{
	public class TaxRecordsResponse
	{
		public string Message;
		// ReSharper disable once MemberCanBePrivate.Global
		public List<PropertyAccount> PropertyAccounts = new List<PropertyAccount>();
    }
}