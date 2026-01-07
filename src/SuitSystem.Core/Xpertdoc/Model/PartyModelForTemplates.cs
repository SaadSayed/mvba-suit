using System;
using System.Collections.Generic;

using Newtonsoft.Json;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class PartyModelForTemplates
	{
		public string CollectingFor { get; set; }
		public IList<string> CollectingForNameList { get; set; }
		public bool IsIntervenor { get; set; }
		public bool IsPlaintiff { get; set; }
		public string Name { get; set; }
		public bool IsClient { get; set; }
		[JsonIgnore]
		public int DisplayOrder { get; set;  }
		[JsonIgnore]
		public bool IsActualIntervenor { get; set; }
	}


	[Serializable]
	public class JurisdictionModelForTemplates
	{
		public string Name { get; set; }
		public string CollectionOfficerName { get; set; }
		public string CollectionOfficerTitle { get; set; }
		public string MailingAddress { get; set; }
		public string Phone { get; set; }
	}
}