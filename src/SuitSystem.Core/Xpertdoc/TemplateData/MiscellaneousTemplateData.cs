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
	public class MiscellaneousTemplateData :
		IHaveLetterDate,
		IHaveLetterAttorneys,
		IHaveLetterDefendants,
		IHaveWaiverOfServiceDefendants,
		IHaveParties,
		IHaveMvbaParties,
		IHaveCoPlaintiffs,
		IHaveRequestForDisclosureItems,
		IHaveSecondaryAttorney,
		IHaveSignDate,
		IHaveSigningAttorneyForMiscellaneousDocuments,
		IHaveIncludeCoverLetter,
		IHaveNotaryCounty,
		IXpertdocTemplateData
	{
        public bool HasSelectedAttorneys { get; set; }
		public IList<LetterAttorneyModelForTemplates> SelectedAttorneys { get; set; } = new List<LetterAttorneyModelForTemplates>();
        public bool HasSelectedDefendants { get; set; }
		public IList<LetterDefendantModelForTemplates> SelectedDefendants { get; set; } = new List<LetterDefendantModelForTemplates>();
        public bool IsSuit { get; set; }
		[JsonIgnore]
		public bool HasIntervenors => Intervenors.Any();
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

		public IList<PartyModelForTemplates> Intervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> ActualIntervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> PotentialIntervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> MvbaIntervenors { get; set; }
		public IList<PartyModelForTemplates> Parties { get; set; }
		public IList<PartyModelForTemplates> PartiesExcludingPotentialIntervenors { get; set; }
		public string PartyType { get; set; }
		public IList<string> PlaintiffNames { get; set; }
		public IList<PartyModelForTemplates> Plaintiffs { get; set; }
		public bool IrsIsAParty { get; set; }
		public IList<RequestForDisclosureModelForTemplates> RequestForDisclosureItems { get; set; } = new List<RequestForDisclosureModelForTemplates>();
        public bool HasSecondaryAttorney { get; set; }
		public AttorneyModelForTemplates SecondaryAttorney { get; set; }
		public string SignDate { set; get; }
		public string SignYear { set; get; }
		public AttorneyModelForTemplates SigningAttorney { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }

		public bool IncludeCoverLetter { get; set; }
		public DateTime? LetterDate { get; set; }
		public string NotaryCounty { get; set; }
		public bool HasWaiverOfServiceDefendants { get; set; }
		public IList<LetterDefendantModelForTemplates> WaiverOfServiceDefendants { get; set; } = new List<LetterDefendantModelForTemplates>();
        public IList<string> CoPlaintiffs { get; set; }
		[JsonIgnore]
		public bool HasCoPlaintiffs => CoPlaintiffs.Any();
		public IList<PartyModelForTemplates> MvbaParties { get; set; }
		public IList<PartyModelForTemplates> MvbaPartiesExcludingPotentialIntervenors { get; set; }
		public IList<PartyModelForTemplates> MvbaPlaintiffs { get; set; }
		public IList<PartyModelForTemplates> MvbaActualIntervenors { get; set; }
	}
}