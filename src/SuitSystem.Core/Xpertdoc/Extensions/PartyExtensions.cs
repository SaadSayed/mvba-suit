using System.Collections.Generic;
using System.Linq;
using System.Text;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Extensions
{
	public static class PartyExtensions
	{
		private static string ChooseParty(this IEnumerable<string> parties, IEnumerable<string> plaintiffs, IEnumerable<string> intervenors)
		{
			if (!parties.Any())
			{
				return "Plaintiff/s and Intervenor/s";
			}
			var localPlaintiffs = plaintiffs.ToList();
			if (!localPlaintiffs.Any())
			{
				return intervenors.Skip(1).Any() ? "Intervenors" : "Intervenor";
			}
			var localIntervenors = intervenors.ToList();
			if (!localIntervenors.Any())
			{
				return localPlaintiffs.Skip(1).Any() ? "Plaintiffs" : "Plaintiff";
			}
			var singularOrPlural = new StringBuilder();
			singularOrPlural.Append(localPlaintiffs.Skip(1).Any() ? "Plaintiffs" : "Plaintiff");
			singularOrPlural.Append(" and ");
			singularOrPlural.Append(localIntervenors.Skip(1).Any() ? "Intervenors" : "Intervenor");
			return singularOrPlural.ToString();
		}

		public static string ChooseSingularOrPluralParty(this IEnumerable<PartyModelForTemplates> parties, IEnumerable<PartyModelForTemplates> plaintiffs, IEnumerable<PartyModelForTemplates> intervenors)
		{
			return parties.Select(x => x.Name).ChooseParty(plaintiffs.Select(x => x.Name), intervenors.Select(x => x.Name));
		}

// ReSharper disable ParameterTypeCanBeEnumerable.Global
		public static string ChooseSingularOrPluralParty(this IList<string> parties, IList<string> plaintiffs, IList<string> intervenors)
// ReSharper restore ParameterTypeCanBeEnumerable.Global
		{
			return parties.ChooseParty(plaintiffs, intervenors);
		}
		
		private static string ChoosePossessiveParty(this IEnumerable<string> parties, IEnumerable<string> plaintiffs, IEnumerable<string> intervenors)
		{
			if (!parties.Any())
			{
				return "Plaintiff/s and Intervenor/s";
			}
			var localPlaintiffs = plaintiffs.ToList();
			if (!localPlaintiffs.Any())
			{
				return intervenors.Skip(1).Any() ? "Intervenors'" : "Intervenor's";
			}
			var localIntervenors = intervenors.ToList();
			if (!localIntervenors.Any())
			{
				return localPlaintiffs.Skip(1).Any() ? "Plaintiffs'" : "Plaintiff's";
			}
			var singularOrPlural = new StringBuilder();
			singularOrPlural.Append(localPlaintiffs.Skip(1).Any() ? "Plaintiffs'" : "Plaintiff's");
			singularOrPlural.Append(" and ");
			singularOrPlural.Append(localIntervenors.Skip(1).Any() ? "Intervenors'" : "Intervenor's");
			return singularOrPlural.ToString();
		}

		public static string ChooseSingularOrPluralPossessiveParty(this IEnumerable<PartyModelForTemplates> parties, IEnumerable<PartyModelForTemplates> plaintiffs, IEnumerable<PartyModelForTemplates> intervenors)
		{
			return parties.Select(x => x.Name).ChoosePossessiveParty(plaintiffs.Select(x => x.Name), intervenors.Select(x => x.Name));
		}

// ReSharper disable ParameterTypeCanBeEnumerable.Global
		public static string ChooseSingularOrPluralPossessiveParty(this IList<string> parties, IList<string> plaintiffs, IList<string> intervenors)
// ReSharper restore ParameterTypeCanBeEnumerable.Global
		{
			return parties.ChoosePossessiveParty(plaintiffs, intervenors);
		}
	}
}