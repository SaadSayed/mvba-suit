using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class SoldPropertyAccountModelForTemplates
	{
		public string AccountNumber { get; set; }
		public bool IsCoPlaintiff { get; set; }
		public string Jurisdiction { get; set; }
	}
}