using System;
using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class LetterTemplateData :
		IXpertdocTemplateData,
		IHaveLetterDate,
		IHaveDeadlineDate,
		IHaveSetDateTime,
		IHaveCreateDate,
		IHaveReferenceField,
		IHaveLetterDefendants,
		IHaveCertifiedMailFor,
		IHaveSigningAttorney,
		IHaveTaxCalculationMonthYear,
		IHaveUserInitials,
		IHaveLetterAttorneys,
		IHaveLegalAssistant
	{
        public IList<List<CertifiedMailModelForTemplates>> CertifiedMailForInSets => CertifiedMailFor.InSetsOf(2, true, new CertifiedMailModelForTemplates()).ToList();
		public IList<CertifiedMailModelForTemplates> CertifiedMailFor { get; set; } = new List<CertifiedMailModelForTemplates>();
        public DateTime CreateDate { get; set; }
		public bool HasSelectedAttorneys { get; set; }
		public IList<LetterAttorneyModelForTemplates> SelectedAttorneys { get; set; } = new List<LetterAttorneyModelForTemplates>();
        public DateTime? LetterDate { get; set; }
		public DateTime? DeadlineDate { get; set; }
		public bool HasSelectedDefendants { get; set; }
		public IList<LetterDefendantModelForTemplates> SelectedDefendants { get; set; } = new List<LetterDefendantModelForTemplates>();
        public string Reference { get; set; }
		public DateTime? SetDate { get; set; }
		public string SetTime { get; set; }
		public AttorneyModelForTemplates SigningAttorney { get; set; }
		public string TaxCalculationMonthYear { get; set; }
		public string UserInitials { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
		public LegalAssistantModelForTemplates LegalAssistant { get; set; }
	}
}