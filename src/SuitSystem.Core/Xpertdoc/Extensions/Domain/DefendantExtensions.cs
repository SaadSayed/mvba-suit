using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;
using Defendant = SuitSystem.Core.Domain.Defendant;
// ReSharper disable MemberCanBePrivate.Global

namespace SuitSystem.Core.Xpertdoc.Extensions.Domain
{
	public static class DefendantExtensions
	{
		public const string SecretaryOfStateExecutionCounty = "Travis";

		private static void AddAlias(Defendant defendant, DefendantDescription description)
		{
			if (!string.IsNullOrEmpty(defendant.Alias))
			{
				description.Add(new DescriptionPart
				{
					Prefix = " ",
					Text = defendant.Alias
				});
			}
		}

		private static void AddBusinessDescription(Defendant defendant, DefendantDescription description, State businessState)
		{
			var stateName = businessState is null ? "" : businessState.TemplateText;
			if (defendant.DefendantType == SuitDefendantType.ForeignCorporateFiduciary && businessState == State.Foreign)
			{
				stateName = "";
			}

			var descriptionPart = new DescriptionPart
			{
				Prefix = ", "
			};
			var text = new List<string>();
			if (!(defendant.BusinessStatus is null))
			{
				text.Add(defendant.BusinessStatus.TemplateText);
			}

			if (!string.IsNullOrEmpty(stateName))
			{
				text.Add(stateName);
			}

			text.Add(defendant.DefendantType.TemplateText);
			descriptionPart.Text = text.ToArray().Join(" ").Trim().PrefixWithAOrAn();

			description.Add(descriptionPart);
		}

		private static void AddCapacity(Defendant defendant, DefendantDescription description)
		{
			if (!(defendant.Capacity is null))
			{
				var addComma = defendant.Capacity.CapacityValueShouldBeAddedToDefendantDescription;
				description.Add(new DescriptionPart
				{
					Prefix = addComma ? ", " : " ",
					Text = defendant.Capacity.TemplateText
				});
			}
		}

		private static void AddDefendantInformation(Defendant defendant, DefendantDescription description)
		{
			if (!string.IsNullOrEmpty(defendant.Information))
			{
				description.Add(new DescriptionPart
				{
					Prefix = ", ",
					Text = defendant.Information
				});
			}
		}

		private static void AddName(Defendant defendant, SuitDefendantType defendantType, DefendantDescription description)
		{
			if (!string.IsNullOrEmpty(defendantType.TemplateTextPrefix))
			{
				description.Add(new DescriptionPart
				{
					Text = defendantType.TemplateTextPrefix,
					Suffix = " "
				});
			}

			description.Add(new DescriptionPart
			{
				Text = defendant.Name
			});
		}

		public static string FormatAnswers(this IEnumerable<Defendant> defendants)
		{
			var defendantsWithAnswers = defendants.Where(x => x.Answers.Any()).ToList();
			if (defendantsWithAnswers.Count == 0)
			{
				return "";
			}

			var defendantAnswers = (from defendant in defendantsWithAnswers
				let answer = defendant.Answers.OrderByDescending(x => x.AnswerDate).FirstOrDefault()
				where answer?.AnswerType != AnswerType.Disclaimer
				select new DefendantAnswer(defendant, answer)).ToList();
			if (defendantAnswers.Count == 0)
			{
				return "";
			}

			var attorneys = defendantAnswers.Where(x => x.AnswerHasAttorney).Select(x => x.Answer.Attorney).Distinct();

			var formattedAnswers = defendantAnswers.Where(x => !x.AnswerHasAttorney).Select(x => x.Defendant).Select(defendant => $"{defendant.Name}, {defendant.GetMailingAddress()?.FormatUsingCommaSeparator() ?? ""}").ToList();
			formattedAnswers.AddRange(from distinctAttorney in attorneys
				let defendantsWithAttorney = defendantAnswers
                    .Where(x => x.AnswerHasAttorney)
                    // ReSharper disable once PossibleNullReferenceException
                    .Where(x => x.Answer.Attorney.Equals(distinctAttorney))
                    .Select(x => x.Defendant.Name).ToList().CombineAsEnglishSentence()
				select $"{distinctAttorney.Name}, {distinctAttorney.AttorneysForText} {defendantsWithAttorney}, {distinctAttorney.Address?.FormatUsingCommaSeparator() ?? ""}");

			return formattedAnswers.CombineAsEnglishSentence("; ", "; and ");
		}

		public static string FormatAnswerWithoutProSeAnswers(this IEnumerable<Defendant> defendants)
		{
			var defendantsWithAnswers = defendants.Where(x => x.Answers.Any()).ToList();
			if (defendantsWithAnswers.Count == 0)
			{
				return "";
			}

			var defendantAnswers = (from defendant in defendantsWithAnswers
				let answer = defendant.Answers.OrderByDescending(x => x.AnswerDate).FirstOrDefault()
				where answer?.AnswerType != AnswerType.Disclaimer && answer?.AnswerType != AnswerType.Prose
				select new DefendantAnswer(defendant, answer)).ToList();
			if (defendantAnswers.Count == 0)
			{
				return "";
			}

			var attorneys = defendantAnswers.Where(x => x.AnswerHasAttorney).Select(x => x.Answer.Attorney).Distinct();

			var formattedAnswers = defendantAnswers.Where(x => !x.AnswerHasAttorney).Select(x => x.Defendant).Select(defendant => $"{defendant.Name}, {defendant.GetMailingAddress()?.FormatUsingCommaSeparator() ?? ""}").ToList();
			formattedAnswers.AddRange(from distinctAttorney in attorneys
				let defendantsWithAttorney = defendantAnswers
                    .Where(x => x.AnswerHasAttorney)
                    // ReSharper disable once PossibleNullReferenceException
                    .Where(x => x.Answer.Attorney.Equals(distinctAttorney))
                    .Select(x => x.Defendant.Name).ToList().CombineAsEnglishSentence()
				select $"{distinctAttorney.Name}, {distinctAttorney.AttorneysForText} {defendantsWithAttorney}, {distinctAttorney.Address?.FormatUsingCommaSeparator() ?? ""}");

			return formattedAnswers.CombineAsEnglishSentence("; ", "; and ");
		}

		public static string FormatProSeAnswers(this IEnumerable<Defendant> defendants)
		{
			var defendantsWithAnswers = defendants.Where(x => x.Answers.Any()).ToList();
			if (defendantsWithAnswers.Count == 0)
			{
				return "";
			}

			var defendantAnswers = (from defendant in defendantsWithAnswers
				let answer = defendant.Answers.OrderByDescending(x => x.AnswerDate).FirstOrDefault()
				where answer?.AnswerType == AnswerType.Prose
				select new DefendantAnswer(defendant, answer)).ToList();
			if (defendantAnswers.Count == 0)
			{
				return "";
			}

			var attorneys = defendantAnswers.Where(x => x.AnswerHasAttorney).Select(x => x.Answer.Attorney).Distinct();

			var formattedAnswers = defendantAnswers.Where(x => !x.AnswerHasAttorney).Select(x => x.Defendant).Select(defendant => $"{defendant.Name}, {defendant.GetMailingAddress()?.FormatUsingCommaSeparator() ?? ""}").ToList();
			formattedAnswers.AddRange(from distinctAttorney in attorneys
				let defendantsWithAttorney = defendantAnswers
                    .Where(x => x.AnswerHasAttorney)
                    // ReSharper disable once PossibleNullReferenceException
                    .Where(x => x.Answer.Attorney.Equals(distinctAttorney))
                    .Select(x => x.Defendant.Name).ToList().CombineAsEnglishSentence()
				select $"{distinctAttorney.Name}, {distinctAttorney.AttorneysForText} {defendantsWithAttorney}, {distinctAttorney.Address?.FormatUsingCommaSeparator() ?? ""}");

			return formattedAnswers.CombineAsEnglishSentence("; ", "; and ");
		}

		public static string FormatServedDefendants(this IEnumerable<Defendant> defendants)
		{
			var servedDefendantsWithoutAnswers = defendants
				.Where(x => x.CitationHistory.Any(service => service.HasBeenServed))
				.Where(x => x.Answers is null || x.Answers.Count == 0)
				.Where(x => x.ServiceType != ServiceType.CitationByPosting && x.ServiceType != ServiceType.CitationByPublication)
				.Where(x => x.DefendantType != SuitDefendantType.FederalGovernment).ToList();
			if (servedDefendantsWithoutAnswers.Count == 0)
			{
				return "";
			}

			var formattedAnswers = servedDefendantsWithoutAnswers
				.Select(defendant => $"{defendant.Name}, {defendant.GetMailingAddress()?.FormatUsingCommaSeparator() ?? ""}").ToList();

			return formattedAnswers.CombineAsEnglishSentence("; ", "; and ");
		}

		public static string GetAddressState(this Defendant defendant)
		{
			return defendant.ServiceType == ServiceType.SecretaryOfState || defendant.ServiceType == ServiceType.CertifiedMail
				? SystemDefaults.DefaultStateName
				: State.GetNonNullDescription(defendant.ServiceAddress?.State);
		}

		public static DefendantDescriptionModelForTaxWarrantTemplates GetDefendantAndDescriptionForTaxWarrantDocuments(this Defendant defendant)
		{
			var defendantDescription = new DefendantDescriptionModelForTaxWarrantTemplates
			{
				Name = GetDescriptionNoBusinessDescription(defendant, true).ToString()
			};

			var defendantDescriptionWithoutCapacity = GetDescriptionWithoutCapacity(defendant).ToString();
			if (!defendant.MailingAddress.IsNullOrEmpty())
			{
				defendantDescriptionWithoutCapacity += ", " + (GetMailingAddress(defendant)?.FormatUsingCommaSeparator() ?? "");
			}

			if (!string.IsNullOrEmpty(defendant.ServiceParty) || !defendant.ServiceAddress.IsNullOrEmpty())
			{
				defendantDescriptionWithoutCapacity += ", upon whom notice of the seizure of the subject personal property may be obtained by delivery of a copy of the Tax Search and Seizure Warrant to ";
				if (defendant.ServicePartyType.OrDefault() != ServicePartyType.None)
				{
					defendantDescriptionWithoutCapacity += "its " + defendant.ServicePartyType.OrDefault().Description + ", ";
				}

				if (!string.IsNullOrEmpty(defendant.ServiceParty))
				{
					defendantDescriptionWithoutCapacity += defendant.ServiceParty + ", " + (defendant.ServiceAddress?.FormatUsingCommaSeparator() ?? "");
				}
				else
				{
					defendantDescriptionWithoutCapacity += defendant.ServiceAddress?.FormatUsingCommaSeparator() ?? "";
				}
			}

			defendantDescription.NameWithDescription = defendantDescriptionWithoutCapacity;
			defendantDescription.Description = defendantDescriptionWithoutCapacity.Substring(defendantDescription.Name.Length);

			return defendantDescription;
		}

		public static string GetDemandLetterType(this Defendant defendant)
		{
			if (defendant is null)
			{
				return "";
			}

			if (defendant.HasPersonalLiability())
			{
				return Capacity.PersonalLiability.Description;
			}

			if (defendant.HasNoPersonalLiability())
			{
				return Capacity.NoPersonalLiability.Description;
			}

			if (defendant.IsLienHolder())
			{
				return Capacity.Lienholder.Description;
			}

			return defendant.IsGovernmentLienHolder() ? "Government " + Capacity.Lienholder.Description : "";
		}

		[NotNull]
		public static string GetWaiverOfServiceName(this Defendant defendant)
		{
			if (defendant.DefendantType == SuitDefendantType.Individual 
			    || defendant.DefendantType == SuitDefendantType.StateOfTexas
			    || defendant.DefendantType == SuitDefendantType.FederalGovernment
				|| string.IsNullOrEmpty(defendant.ServiceParty))
			{
				return $"{defendant.Name}";
			}

			return defendant.ServiceParty;
		}

		[CanBeNull]
		public static string GetWaiverOfServicePartyDescription(this Defendant defendant)
		{
			if (defendant.DefendantType == SuitDefendantType.Individual 
			    || defendant.DefendantType == SuitDefendantType.StateOfTexas
			    || defendant.DefendantType == SuitDefendantType.FederalGovernment
				|| string.IsNullOrEmpty(defendant.ServiceParty))
			{
				return null;
			}

			if (defendant.ServicePartyType == ServicePartyType.RegisteredAgent)
			{
				return $"{defendant.ServicePartyType?.TemplateText} for {defendant.Name}";
			}
			return defendant.ServicePartyType == ServicePartyType.None ? $"_____________ of {defendant.Name}" : $"{defendant.ServicePartyType?.TemplateText} of {defendant.Name}";
		}

		[NotNull]
		public static string GetWaiverOfServiceNameWithLanguage(this Defendant defendant)
		{
			if (defendant.DefendantType == SuitDefendantType.Individual
			    || defendant.DefendantType == SuitDefendantType.StateOfTexas
			    || defendant.DefendantType == SuitDefendantType.FederalGovernment
				|| string.IsNullOrEmpty(defendant.ServiceParty))
			{
				return $"{defendant.Name}, am the";
			}

			if (defendant.ServicePartyType == ServicePartyType.RegisteredAgent)
			{
				return $"{defendant.ServiceParty}, am the {defendant.ServicePartyType?.TemplateText} for {defendant.Name}, a";
			}
			return defendant.ServicePartyType == ServicePartyType.None 
				? $"{defendant.ServiceParty}, am the ____________________ of {defendant.Name}, a"
				: $"{defendant.ServiceParty}, am the {defendant.ServicePartyType?.TemplateText} of {defendant.Name}, a";
		}

		[NotNull]
		public static DefendantDescription GetDescription(this Defendant defendant)
		{
			var description = new DefendantDescription();
			var defendantType = defendant.DefendantType.OrDefault();

			AddName(defendant, defendantType, description);
			AddAlias(defendant, description);
			AddDefendantInformation(defendant, description);

			if (defendant.DefendantType.IsBusiness && defendant.DefendantType != SuitDefendantType.GenericBusiness)
			{
				AddBusinessDescription(defendant, description, defendant.BusinessState);
			}

			return description;
		}

		[NotNull]
		public static DefendantDescription GetDescriptionNoBusinessDescription(this Defendant defendant, bool includeAliasesAndInformation)
		{
			var description = new DefendantDescription();
			var defendantType = defendant.DefendantType.OrDefault();

			AddName(defendant, defendantType, description);
			if (includeAliasesAndInformation)
			{
				AddAlias(defendant, description);
				AddDefendantInformation(defendant, description);
			}

			return description;
		}

		public static DefendantDescription GetDescriptionWithCapacity(this Defendant defendant)
		{
			var description = GetDescription(defendant);
			AddCapacity(defendant, description);
			return description;
		}

		public static DefendantDescription GetDescriptionWithoutCapacity(this Defendant defendant)
		{
			var description = GetDescription(defendant);
			return description;
		}

		[NotNull]
        public static string GetExecutingOfficer(this Defendant defendant, [CanBeNull] County county)
		{
			var serviceType = defendant.ServiceType.OrDefault();
			if (serviceType == ServiceType.SecretaryOfState)
			{
				return ServiceOfficer.Constable.Description;
			}

			if (serviceType == ServiceType.CertifiedMail)
			{
				return $"{ServiceOfficer.Sheriff.Description}/{ServiceOfficer.Constable.Description}/{ServiceOfficer.DistrictClerk.Description}";
			}

			if (defendant.IsOutOfStatePersonalService())
			{
				return $"{ServiceOfficer.Sheriff.Description}/{ServiceOfficer.Constable.Description}";
			}

			return (county?.ServiceOfficer).OrDefault().Description;
		}

		public static string GetExecutionCounty(this Defendant defendant, Case @case)
		{
			if (defendant.ServiceType == ServiceType.SecretaryOfState)
			{
				return SecretaryOfStateExecutionCounty;
			}

			if (defendant.ServiceType == ServiceType.CertifiedMail)
			{
				return @case.FilingCounty?.Name;
			}

			return defendant.ServiceAddress?.County ?? "";
		}

		[CanBeNull]
		public static AddressWithCountry GetMailingAddress([NotNull] this Defendant defendant)
		{
			if (!defendant.MailingAddress.IsNullOrEmpty())
			{
				return defendant.MailingAddress;
			}

			return defendant.ServiceAddress ?? new AddressWithCountry();
		}

		public static string GetNameWithAffixes(this Defendant defendant)
		{
			var defendantType = defendant.DefendantType.OrDefault();
			return string.Concat(defendantType.TemplateTextPrefix, " ", defendant.Name, defendantType.TemplateText).Trim();
		}

		public static string GetNameWithAlias(this Defendant defendant, bool includeDefendantTypeAffixes = true)
		{
			return string.Concat(includeDefendantTypeAffixes ? GetNameWithAffixes(defendant) : defendant.Name, " ", defendant.Alias).Trim();
		}

		[NotNull]
		public static DefendantDescription GetServiceDescription(this Defendant defendant)
		{
			return GetServiceDescription(defendant, true);
		}

		[NotNull]
		private static DefendantDescription GetServiceDescription(this Defendant defendant, bool includeStateAndTypeForBusinesses)
		{
			var description = new DefendantDescription();
			var defendantType = defendant.DefendantType.OrDefault();

			AddName(defendant, defendantType, description);
			AddAlias(defendant, description);
			AddDefendantInformation(defendant, description);

			if (defendant.ServiceType == ServiceType.SecretaryOfState)
			{
				AddCapacity(defendant, description);
			}

			var isInactiveTexasCorporation = false;
			if (defendant.DefendantType.IsBusiness && defendant.DefendantType != SuitDefendantType.GenericBusiness)
			{
				var businessState = defendant.BusinessState;
				var stateName = businessState?.TemplateText;
				if (string.Equals(stateName, SystemDefaults.DefaultStateName, StringComparison.CurrentCulture) &&
				    defendant.BusinessStatus == BusinessStatus.InActive &&
				    defendant.DefendantType == SuitDefendantType.Corporation)
				{
					isInactiveTexasCorporation = true;
				}

				if (!isInactiveTexasCorporation)
				{
					if (includeStateAndTypeForBusinesses)
					{
						AddBusinessDescription(defendant, description, businessState);
					}
				}
			}

			if (defendant.ServiceType != ServiceType.SecretaryOfState)
			{
				if (!(defendant.Capacity is null))
				{
					var addComma = defendant.Capacity.CapacityValueShouldBeAddedToDefendantDescription;
					description.Add(new DescriptionPart
					{
						Prefix = addComma ? ", " : " ",
						Text = defendant.Capacity.TemplateText
					});
				}
			}

			if (includeStateAndTypeForBusinesses)
			{
				if (isInactiveTexasCorporation)
                {
                    description.Add(new DescriptionPart
					{
                        // ReSharper disable once PossibleNullReferenceException
                        Text = "is an " + BusinessStatus.InActive.TemplateText + " " + SystemDefaults.DefaultStateName + " " + SuitDefendantType.Corporation.TemplateText,
						Prefix = ", "
					});
                }
			}

			return description;
		}

		public static string GetServicePartyDescription(this Defendant defendant)
		{
			var result = "";
			if (!(defendant.ServiceParty is null))
			{
				result += defendant.ServiceParty;
			}

			if (!(defendant.ServicePartyType is null) && defendant.ServicePartyType != ServicePartyType.None)
			{
				if (result.Length > 0)
				{
					result += ", ";
				}

				result += defendant.ServicePartyType.TemplateText;
			}

			return result;
		}

		public static ServiceType GetServiceType(this Defendant defendant)
		{
			return defendant.CitationHistory.LastOrDefault()?.ServiceType;
		}

		/// <summary>
		///     excludes "a texas corporation"
		/// </summary>
		/// <param name="defendant"> </param>
		/// <returns> </returns>
		[NotNull]
		public static DefendantDescription GetShortServiceDescription(this Defendant defendant)
		{
			return GetServiceDescription(defendant, false);
		}

		public static bool HasAnswers(this IEnumerable<Defendant> defendants)
		{
			return defendants.Any(defendant => defendant.Answers.Any());
		}

		public static bool HasAnswersWithoutProSe(this IEnumerable<Defendant> defendants)
		{
			return defendants.Any(defendant => defendant.Answers.Any(x=>x.AnswerType != AnswerType.Prose && x.AnswerType != AnswerType.Disclaimer));
		}

		public static bool HasProSeAnswers(this IEnumerable<Defendant> defendants)
		{
			return defendants.Any(defendant => defendant.Answers.Any(x=>x.AnswerType == AnswerType.Prose));
		}

		public static bool HasBeenServed(this IEnumerable<Defendant> defendants)
		{
			return defendants.Where(x => x.ServiceType != ServiceType.CitationByPosting && x.ServiceType != ServiceType.CitationByPublication).Any(defendant => defendant.CitationHistory.Any(service => service.HasBeenServed));
		}

		public static bool HasBeenServedWithoutAnswer(this IEnumerable<Defendant> defendants)
		{
			return defendants.Where(defendant => defendant.CitationHistory.Any(service => service.HasBeenServed)).Any(defendant => defendant.Answers is null || defendant.Answers.Count == 0);
		}

		public static bool HasFederalDefendant(this IEnumerable<Defendant> defendants)
		{
			return defendants.Any(defendant => defendant.DefendantType == SuitDefendantType.FederalGovernment);
		}

		public static bool HasNonDisclaimerAnswers(this IEnumerable<Defendant> defendants)
		{
			return defendants.Any(defendant => defendant.Answers.Any(answer => answer.AnswerType != AnswerType.Disclaimer));
		}

		public static bool HasNonFederalDefendant(this IEnumerable<Defendant> defendants)
		{
			return defendants.Any(defendant => defendant.DefendantType != SuitDefendantType.FederalGovernment);
		}

		public static bool HasNoPersonalLiability(this Defendant defendant)
		{
			return defendant.Capacity == Capacity.NoPersonalLiability;
		}

		public static bool HasPersonalLiability(this Defendant defendant)
		{
			return defendant.Capacity == Capacity.PersonalLiability;
		}

		public static bool IsGovernmentLienHolder(this Defendant defendant)
		{
			return (defendant.Capacity == Capacity.Lienholder || defendant.Capacity == Capacity.JudgmentLienholder) && defendant.DefendantType.IsGovernmentDefendant();
		}

		public static bool IsLienHolder(this Defendant defendant)
		{
			return (defendant.Capacity == Capacity.Lienholder || defendant.Capacity == Capacity.JudgmentLienholder) && !defendant.DefendantType.IsGovernmentDefendant();
		}

		public static bool IsOutOfStatePersonalService([NotNull] this Defendant defendant)
		{
			if (defendant.ServiceType == ServiceType.PersonalService &&
			    !string.Equals(State.GetNonNullStateCode(defendant.ServiceAddress?.State), SystemDefaults.DefaultStateCode, StringComparison.CurrentCulture))
			{
				return true;
			}

			return false;
		}

		public static bool NeedsAffidavit([NotNull] this Defendant defendant)
		{
			return defendant.ServiceType == ServiceType.PrivateProcessServer || defendant.IsOutOfStatePersonalService();
		}

		public static bool NeedsCertificateOfService(this IList<Defendant> defendants)
		{
			return defendants.HasFederalDefendant() || defendants.HasNonDisclaimerAnswers() || defendants.HasBeenServed();
		}

		public class DefendantAnswer
		{
			public DefendantAnswer(Defendant defendant, Answer answer)
			{
				Defendant = defendant;
				Answer = answer;
			}

			public Answer Answer { get; }
            public bool AnswerHasAttorney => Answer?.Attorney?.IsValid() == true;
			public Defendant Defendant { get; }
			public bool Marked { get; set; }
		}

		public class DefendantDescription
		{
			private readonly List<DescriptionPart> _parts = new List<DescriptionPart>();

			public IEnumerable<DescriptionPart> Parts => _parts;

			public void Add(DescriptionPart descriptionPart)
			{
				_parts.Add(descriptionPart);
			}

			private static void AddText(string text, StringBuilder description)
			{
				if (string.IsNullOrEmpty(text))
				{
					return;
				}

				if (description.Length < text.Length)
				{
					description.Append(text);
					return;
				}

				var substr = description.ToString(description.Length - text.Length, text.Length);
				if (!substr.Equals(text))
				{
					description.Append(text);
				}
			}

			public override string ToString()
			{
				var description = new StringBuilder();
				foreach (var part in _parts)
				{
					AddText(part.Prefix, description);
					description.Append(part.Text);
					AddText(part.Suffix, description);
				}

				return description.ToString().TrimEnd();
			}
		}

		public class DescriptionPart
		{
			private string _prefix;
			private string _suffix;
			public string Prefix
			{
				get => _prefix ?? "";
				set => _prefix = value;
			}
			public string Suffix
			{
				get => _suffix ?? "";
				set => _suffix = value;
			}
			public string Text { get; set; }
		}
	}
}