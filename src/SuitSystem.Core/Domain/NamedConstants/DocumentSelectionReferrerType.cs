using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class DocumentSelectionReferrerType : NamedConstant<DocumentSelectionReferrerType>
	{
		// ReSharper disable once StringLiteralTypo
		public static readonly DocumentSelectionReferrerType BankruptcyCase = new DocumentSelectionReferrerType("bankruptcycase", "Bankruptcy Case",
			Constants.Routes.BankruptcyDetails,
			(mediator, id) => DocumentSelectionType.BankruptcyCase,
			(mediator, user, id) => new List<Case>(),
			(mediator, id) => (mediator.TryGetBankruptcyCase(id) ?? new BankruptcyCase()).GetCaseDetails(),
			(mediator, caseIds, id) => Alert.Empty(),
			(repository, user, id) => Alert.Empty(),
            (mediator, id) => int.Parse(id));

		[DefaultKey]
		public static readonly DocumentSelectionReferrerType Case = new DocumentSelectionReferrerType("case", "Case",
			Constants.Routes.CaseDetails,
			(mediator, id) => (mediator.TryGetSuitCase(id) ?? new Case()).SuitType == SuitType.TaxWarrant ? DocumentSelectionType.TaxWarrant : DocumentSelectionType.Case,
			(mediator, user, id) =>
			{
				var @case = mediator.TryGetSuitCase(id) ?? new Case();
				return new List<Case>
				{
					@case
				};
			},
			(mediator, id) => (mediator.TryGetSuitCase(id) ?? new Case()).GetCaseDetails(),
			(mediator, user, id) =>
			{
				var @case = mediator.TryGetSuitCase(id) ?? new Case();
				if (@case.Inactive)
				{
					return Alert.Failure(VerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens.Message);
				}
				if (@case.FilingCounty is null)
				{
					return Alert.Failure("Case doesn't have filing county. Update filing county before you continue.");
				}
				return GetDefendantTractAssociationValidationMessage(new List<Case>
				{
					@case
				});
			},
			(mediator, caseIds, id) =>
			{
				var @case = mediator.TryGetSuitCase(id) ?? new Case();
				if (@case.Inactive)
				{
					return Alert.Failure(VerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens.Message);
				}
				if (@case.FilingCounty is null)
				{
					return Alert.Failure("Case doesn't have filing county. Update filing county before you continue.");
				}
				return GetDefendantTractAssociationValidationMessage(new List<Case>
				{
					@case
				});
			},
            (mediator, id) => mediator.TryGetSuitCase(id)?.Id??0);

		public static readonly DocumentSelectionReferrerType CaseSet = new DocumentSelectionReferrerType("caseset", "Working Set",
			Constants.Routes.WorkingSetEdit,
			(mediator, id) => DocumentSelectionType.CaseSet,
			(mediator, user, id) => (mediator.TryGetCaseSet(id) ?? new CaseSet()).GetSelectedOrderedCases(user),
			(mediator, id) => "Working Set",
			(mediator, user, id) =>
			{
				var cases = (mediator.TryGetCaseSet(id) ?? new CaseSet()).GetSelectedOrderedCases(user).ToList();
				return GetValidationMessage(cases);
			},
			(mediator, caseIds, id) =>
			{
				var cases = caseIds.Select(mediator.GetSuitCase).ToList();
				return GetValidationMessage(cases);
			},
            (mediator, id) => int.Parse(id));

		public static readonly DocumentSelectionReferrerType Sale = new DocumentSelectionReferrerType("sale", "Sale",
			Constants.Routes.SaleEdit,
			(mediator, id) => DocumentSelectionType.Sale,
			(mediator, user, id) => (mediator.TryGetSale(id) ?? new Sale()).GetOrderedCases(),
			(mediator, id) => (mediator.TryGetSale(id) ?? new Sale()).SearchName,
			(mediator, user, id) =>
			{
				var cases = (mediator.TryGetSale(id) ?? new Sale()).GetOrderedCases().ToList();
				return GetValidationMessage(cases);
			},
			(mediator, caseIds, id) =>
			{
				var cases = (mediator.TryGetSale(id) ?? new Sale()).GetOrderedCases().ToList();
				return GetValidationMessage(cases);
			},
            (mediator, id) => int.Parse(id));

		public static readonly DocumentSelectionReferrerType Setting = new DocumentSelectionReferrerType("setting", "Setting",
			Constants.Routes.SettingEdit,
			(mediator, id) => DocumentSelectionType.Setting,
			(mediator, user, id) => (mediator.TryGetSetting(id) ?? new Setting()).GetSelectedOrderedCases(user),
			(mediator, id) => (mediator.TryGetSetting(id) ?? new Setting()).SearchName,
			(mediator, user, id) =>
			{
				var cases = (mediator.TryGetSetting(id) ?? new Setting()).GetSelectedOrderedCases(user).ToList();
				return GetValidationMessage(cases);
			},
			(mediator, caseIds, id) =>
			{
				var cases = caseIds.Select(mediator.GetSuitCase).ToList();
				return GetValidationMessage(cases);
			},
            (mediator, id) => int.Parse(id));

		private DocumentSelectionReferrerType(string key, string description,
			Func<int, string> getUrl,
			Func<IMediator, int, DocumentSelectionType> getDocumentSelectorType,
			Func<IMediator, User, int, IEnumerable<Case>> getOrderedCases,
			Func<IMediator, int, string> getPageTitle,
			Func<IMediator, User, int, Alert> getAlert,
			Func<IMediator, IEnumerable<int>, int, Alert> getAlert2,
            Func<IMediator, string, int> getIntId)
		{
			Description = description;
			GetUrl = getUrl;
			GetDocumentSelectorType = getDocumentSelectorType;
			GetOrderedCases = getOrderedCases;
			GetPageTitle = getPageTitle;
			GetAlert = getAlert;
			GetAlert2 = getAlert2;
            GetIntId = getIntId;
            Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
		public Func<IMediator, int, DocumentSelectionType> GetDocumentSelectorType { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public Func<IMediator, User, int, Alert> GetAlert { get; }
		public Func<IMediator, IEnumerable<int>, int, Alert> GetAlert2 { get; }
        public Func<IMediator, string, int> GetIntId { get; }
        public Func<IMediator, User, int, IEnumerable<Case>> GetOrderedCases { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public Func<IMediator, int, string> GetPageTitle { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public Func<int, string> GetUrl { get; }

		[NotNull]
		private static Alert GetDefendantTractAssociationValidationMessage([NotNull] IEnumerable<Case> cases)
		{
			// Check for defendants with no associated tracts
			var defendantHasNoTracts = false;
			var caseList = "";
			var numberOfCases = 0;

            foreach (var @case in cases.Where(AnyActiveDefendantHasNoLinkedTracts))
			{
				defendantHasNoTracts = true;
				numberOfCases++;
				caseList = caseList + $"{(numberOfCases > 1 ? ", " : "")}" + (@case.CauseNumber ?? @case.ControlNumber);
			}
			if (defendantHasNoTracts)
			{
				var defendantHasNoTractsMessage = "defendant(s) that have no associated tracts. The documents created might have unexpected results.";
				if (numberOfCases > 1)
				{
					defendantHasNoTractsMessage = $"Cases: {caseList} have " + defendantHasNoTractsMessage;
				}
				else
				{
					defendantHasNoTractsMessage = $"Case: {caseList} has " + defendantHasNoTractsMessage;
				}
				return Alert.Warning(defendantHasNoTractsMessage, 422);
			}
			return Alert.Empty();

            bool AnyActiveDefendantHasNoLinkedTracts(Case @case)
            {
                var activeDefendants = @case.ActiveDefendants.ToHashSet();
                var activeTractDefendants = @case.ActiveTracts.SelectMany(x => x.Defendants).ToHashSet();
                activeDefendants.ExceptWith(activeTractDefendants);
                return activeDefendants.Any();  // there are defendants not linked to a tract
            }
        }

		[NotNull]
		private static Alert GetValidationMessage([NotNull] IList<Case> cases)
		{
			if (cases.Any() && cases.All(x => x.Inactive))
			{
				return Alert.Failure("All the cases have been dismissed. Only Release of Lis Pendens can be generated.");
			}
			if (cases.Any(x => x.FilingCounty is null))
			{
				return Alert.Failure("One or more cases in the working set don't have filing county. Update filing counties before you continue.");
			}
			return !cases.Any() ? Alert.Failure("Add/select cases before you continue.") : GetDefendantTractAssociationValidationMessage(cases);
		}
	}
}