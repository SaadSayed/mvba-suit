using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Xpertdoc.Model;

using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class DelinquentTaxStatementTemplateData : IXpertdocTemplateData
	{
        public IList<TaxStatement> TaxStatements { get; set; } = new List<TaxStatement>();
        public string Jurisdiction { get; set; }
		public string DataLoadFileDate { get; set; }
		public string OutputPath { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
	}
	
	[Serializable]
	public class TaxStatement
	{
        public string AccountNumber { get; set; }
		public bool AddPageBreak { get; set; } = true;
        public TaxYearSubTotalModelForTemplates CurrentSubTotal { get; set; }
		public string GeoNumber { get; set; }
		// ReSharper disable once UnusedMember.Global
		public bool HasSitusAddress => !string.IsNullOrEmpty(SitusAddress);
		public string JurisdictionContactDetails { get; set; }
		public string JurisdictionName { get; set; }
		public string LegalDescription { get; set; }
		public TaxYearSubTotalModelForTemplates NextSubTotal { get; set; }
		public string OfficeContactDetails { get; set; }
		public string OwnerAddressLabel { get; set; }
		public string SitusAddress { get; set; }
		public bool HasSuitNumber { get; set; }
		public string SuitNumber { get; set; }
		public IList<TaxYearSubTotalModelForTemplates> TaxYearSubTotals { get; set; } = new List<TaxYearSubTotalModelForTemplates>();
        public DateTime? DataloadFileDate { get; set; }
	}

	public class DelinquentTaxStatementFormData
	{
		public CalculationDate CalculationDate { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public User RequestedByUser { get; set; }
	}
}