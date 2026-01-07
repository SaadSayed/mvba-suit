using System;
using System.Collections.Generic;
using System.Linq;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class OrderOfSaleTemplateData :
		IXpertdocTemplateData,
		IHaveAdLitemAttorney,
		IHaveActiveDefendants,
		IHaveParties,
		IHaveCoPlaintiffs,
		IHaveIssueDate,
		IHaveJudgmentDate,
		IHaveFilingCounty,
		IHaveTaxRecordSummaryFromJudgment,
		IHaveTitleStyling

	{
        public IList<DefendantModelForTemplates> ActiveDefendants { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> ActiveDefendantNames { get; set; } = new List<string>();
        public IList<string> ActiveDefendantDescriptionsWithCapacity { get; set; } = new List<string>();
        public AttorneyModelForTemplates AdLitemAttorney { get; set; }
		public string AdLitemAttorneyFee { get; set; }
		public DateTime? AdLitemAppointmentDate { get; set; }
		public string CitationType { get; set; }
		public bool HasAdLitemAttorney { get; set; }
		public bool HasAdLitemAppointmentDate { get; set; }
		public IList<string> CoPlaintiffs { get; set; } = new List<string>();
        [JsonIgnore]
		public bool HasCoPlaintiffs => CoPlaintiffs.Any();
		public string CountySeat { get; set; }
		public string FilingCounty { get; set; }
		public string ExecutingOfficerName { get; set; }
		public string IssueDate { get; set; }
		public DateTime? JudgmentDate { get; set; }
		public bool IsSuit { get; set; }
		[JsonIgnore]
		public bool HasIntervenors => Intervenors.Any();
		public IList<PartyModelForTemplates> Intervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> ActualIntervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> PotentialIntervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> MvbaIntervenors { get; set; }
		public IList<PartyModelForTemplates> Plaintiffs { get; set; } = new List<PartyModelForTemplates>();
        public bool IrsIsAParty { get; set; }
		public IList<string> PlaintiffNames { get; set; }
		[JsonIgnore]
		public bool HasActualIntervenors => ActualIntervenors.Any();
		[JsonIgnore]
		public bool HasPotentialIntervenors => PotentialIntervenors.Any();
		[JsonIgnore]
		public IList<string> IntervenorNames => Intervenors.Select(x => x.Name).ToList();
		[JsonIgnore]
		public IList<string> ActualIntervenorNames => ActualIntervenors.Select(x => x.Name).ToList();
		[JsonIgnore]
		public IList<string> PotentialIntervenorNames => PotentialIntervenors.Select(x => x.Name).ToList();

		public IList<PartyModelForTemplates> Parties { get; set; }
		public IList<PartyModelForTemplates> PartiesExcludingPotentialIntervenors { get; set; }
		public string PartyType { get; set; }
		public TaxRecordSummaryTemplateData TaxRecordSummaryTemplateData { get; set; }
		public TitleStylingTemplateData TitleStylingTemplateData { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
	}
}