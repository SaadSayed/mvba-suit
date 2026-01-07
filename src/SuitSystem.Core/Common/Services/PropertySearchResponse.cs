using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Common.Services
{
	[Serializable]
	public class PropertySearchResponse
	{
		public string Message;
		public List<PropertyAccountSummary> PropertyAccountSummaries = new List<PropertyAccountSummary>();
    }
}