using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class ReturnOnSaleTemplateData :
		IXpertdocTemplateData,
		IHaveTitleStyling

	{
        public IList<CaseModelForTemplates> Cases { get; } = new List<CaseModelForTemplates>();

        public string CountySeat { get; set; }
		public string CourtTypes { get; set; }
		public string DeputyName { get; set; }
		public string FilingCounty { get; set; }
		public DateTime? FirstPublicationDate { get; set; }
		public string IssueDate { get; set; }
		public string NewspaperName { get; set; }
		public DateTime? ReturnDate { get; set; }
		public DateTime? SaleDate { get; set; }
		public string SalesOfficer { get; set; }
		public string SalesOfficerName { get; set; }
		public TitleStylingTemplateData TitleStylingTemplateData { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
	}
}