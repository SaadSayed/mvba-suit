using System;
using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class SaleCaseModelForTemplates
	{
        public bool AddPageBreak { get; set; } = true;
        public string CauseNumber { get; set; }
		public List<SaleTractModelForTemplates> SaleTracts { get; set; } = new List<SaleTractModelForTemplates>();
        public bool ShowDisbursementDetails { get; set; }
		public List<SoldPropertyAccountModelForTemplates> SoldPropertyAccounts { get; } = new List<SoldPropertyAccountModelForTemplates>();
        public TitleStylingTemplateData TitleStylingTemplateData { get; set; } = new TitleStylingTemplateData();
        public string TotalPurchasePrice { get; set; }
	}
}