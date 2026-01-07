using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveRetainReason
	{
		string RetainReason { get; set; }
	}

	public interface IHavePartyLists
	{
		IList<PartyModelForTemplates> Parties { get; set; }
		IList<PartyModelForTemplates> PartiesExcludingPotentialIntervenors { get; set; }
	}

	public interface IHaveIntervenorLists
	{
		bool HasIntervenors { get; }
		bool HasActualIntervenors { get; }
		bool HasPotentialIntervenors { get; }
		IList<string> IntervenorNames { get; }
		IList<string> ActualIntervenorNames { get; }
		IList<string> PotentialIntervenorNames { get; }
		IList<PartyModelForTemplates> Intervenors { get; set; }
		IList<PartyModelForTemplates> ActualIntervenors { get; set; }
		IList<PartyModelForTemplates> PotentialIntervenors { get; set; }
		IList<PartyModelForTemplates> MvbaIntervenors { get; set; }

	}
	public interface IHaveParties : IHavePartyLists, IHaveIntervenorLists
	{
		bool IsSuit { get; set; }
		string PartyType { get; set; }
		IList<string> PlaintiffNames { get; }
		IList<PartyModelForTemplates> Plaintiffs { get; set; }
		bool IrsIsAParty { get; set; }
	}

	public interface IHaveCoPlaintiffs
	{
		IList<string> CoPlaintiffs { get; set; }
		bool HasCoPlaintiffs { get; }
	}

	public interface IHaveMvbaParties
	{
		IList<PartyModelForTemplates> MvbaParties { get; set; }
		IList<PartyModelForTemplates> MvbaPartiesExcludingPotentialIntervenors { get; set; }
		IList<PartyModelForTemplates> MvbaPlaintiffs { get; set; }
		IList<PartyModelForTemplates> MvbaActualIntervenors { get; set; }
	}
}