using System;

using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class LetterHeadInfoModelForTemplates
	{
		public ContactDetails Address { get; set; }
		public string AttorneyEmail { get; set; }
		public string AttorneyName { get; set; }
		public string AttorneyPhone { get; set; }
		public DateTime LetterDate { get; set; }
		public string LetterHeadOfficeAddress { get; set; }
		public string LetterHeadOfficeFax { get; set; }
		public string Name { get; set; }
		public string TaxCollectorName { get; set; }
		public string TaxCollectorTitle { get; set; }
	}
}