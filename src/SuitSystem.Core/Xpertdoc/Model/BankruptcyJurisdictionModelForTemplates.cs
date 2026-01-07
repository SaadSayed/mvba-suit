using System;

using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class BankruptcyJurisdictionModelForTemplates
	{
		public ContactDetails ContactDetails { get; set; }
		public string Name { get; set; }
		public string SuitNameAndCollectingFor { get; set; }
	}
}