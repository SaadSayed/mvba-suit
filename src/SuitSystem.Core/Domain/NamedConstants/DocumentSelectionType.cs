using System;
using System.Collections.Generic;
using System.Linq;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class DocumentSelectionType : NamedConstant<DocumentSelectionType>
	{
		// ReSharper disable once StringLiteralTypo
		public static readonly DocumentSelectionType BankruptcyCase = new DocumentSelectionType("bankruptcycase", "Bankruptcy Case", DocumentCategory.BankruptcyClaims, new[] { DocumentCategory.BankruptcyClaims, DocumentCategory.BankruptcyClientLetters, DocumentCategory.BankruptcyObjectionsAndMotions }, (mediator, id) => mediator.GetBankruptcyCase(id).GetCaseDetails(), null, DocumentSelectionReferrerType.BankruptcyCase, (mediator, id) => !(mediator.TryGetBankruptcyCase(id) is null), (mediator, id) => int.Parse(id));
		[DefaultKey]
		public static readonly DocumentSelectionType Case = new DocumentSelectionType("case", "Case", DocumentCategory.NewCases, new[] { DocumentCategory.NewCases, DocumentCategory.Judgments, DocumentCategory.Sales, DocumentCategory.DismissalsAndReleases, DocumentCategory.Miscellaneous, DocumentCategory.PreSuitLetters, DocumentCategory.SuitLetters, DocumentCategory.NoticeOfTrial, DocumentCategory.CertifiedMail, DocumentCategory.CauseList }, (mediator, id) => mediator.GetSuitCase(id).GetCaseDetails(), (mediator, id, caseIds) =>
		{
			var @case = mediator.TryGetSuitCase(id) ?? new Case();
			return new List<Case>
			{
				@case
			};
		}, DocumentSelectionReferrerType.Case, (mediator, id) => !(mediator.TryGetSuitCase(id) is null), (mediator, id) => mediator.TryGetSuitCase(id)?.Id??0);


		public static readonly DocumentSelectionType CaseSet = new DocumentSelectionType("caseset", "Working Set", DocumentCategory.NewCases, new[] { DocumentCategory.NewCases, DocumentCategory.Judgments, DocumentCategory.Sales, DocumentCategory.DismissalsAndReleases, DocumentCategory.Miscellaneous, DocumentCategory.PreSuitLetters, DocumentCategory.SuitLetters, DocumentCategory.NoticeOfTrial, DocumentCategory.CertifiedMail, DocumentCategory.CauseList }, (mediator, id) => mediator.GetWorkingSet(id).DisplayName, (mediator, id, caseIds) =>
		{
			if (!(caseIds is null) && caseIds.Any())
			{
				var list = caseIds.ToList();
				return list.Select(mediator.TryGetSuitCase);
			}
			return (mediator.TryGetCaseSet(id) ?? new CaseSet()).GetOrderedCases();
		}, DocumentSelectionReferrerType.CaseSet, (mediator, id) => !(mediator.TryGetWorkingSet(id) is null), (mediator, id) => int.Parse(id));

		public static readonly DocumentSelectionType Sale = new DocumentSelectionType("sale", "Sale", DocumentCategory.Sales, new[] { DocumentCategory.Sales, DocumentCategory.CertifiedMail }, (mediator, id) => mediator.GetSale(id).SearchName, (mediator, id, caseIds) =>
		{
			if (!(caseIds is null) && caseIds.Any())
			{
				var list = caseIds.ToList();
				return list.Select(mediator.TryGetSuitCase);
			}
			return (mediator.TryGetSale(id) ?? new Sale()).GetOrderedCases();
		}, DocumentSelectionReferrerType.Sale, (mediator, id) => !(mediator.TryGetSale(id) is null), (mediator, id) => int.Parse(id));

		public static readonly DocumentSelectionType Setting = new DocumentSelectionType("setting", "Setting", DocumentCategory.Judgments, new[] { DocumentCategory.Judgments, DocumentCategory.DismissalsAndReleases, DocumentCategory.SetList, DocumentCategory.NoticeOfTrial, DocumentCategory.CertifiedMail }, (mediator, id) => mediator.GetSetting(id).SearchName, (mediator, id, caseIds) =>
		{
			if (!(caseIds is null) && caseIds.Any())
			{
				var list = caseIds.ToList();
				return list.Select(mediator.TryGetSuitCase);
			}
			return (mediator.TryGetSetting(id) ?? new Setting()).GetOrderedCases();
		}, DocumentSelectionReferrerType.Setting, (mediator, id) => !(mediator.TryGetSetting(id) is null), (mediator, id) => int.Parse(id));

		public static readonly DocumentSelectionType TaxWarrant = new DocumentSelectionType("taxwarrant", "Tax Warrant", DocumentCategory.TaxWarrants, new[] { DocumentCategory.TaxWarrants, DocumentCategory.DismissalsAndReleases, DocumentCategory.PreSuitLetters, DocumentCategory.CertifiedMail, DocumentCategory.CauseList }, (mediator, id) => mediator.GetSuitCase(id).GetCaseDetails(), (mediator, id, caseIds) =>
		{
			var @case = mediator.TryGetSuitCase(id) ?? new Case();
			return new List<Case>
			{
				@case
			};
		}, DocumentSelectionReferrerType.Case, (mediator, id) => !(mediator.TryGetSuitCase(id) is null), (mediator, id) => mediator.TryGetSuitCase(id)?.Id ?? 0);

		public static readonly DocumentSelectionType TaxWarrantSet = new DocumentSelectionType("taxwarrantset", "Tax Warrant Working Set", DocumentCategory.TaxWarrants, new[] { DocumentCategory.TaxWarrants, DocumentCategory.DismissalsAndReleases, DocumentCategory.PreSuitLetters, DocumentCategory.CertifiedMail, DocumentCategory.CauseList }, (mediator, id) => mediator.GetWorkingSet(id).DisplayName, (mediator, id, caseIds) =>
		{
			if (!(caseIds is null) && caseIds.Any())
			{
				var list = caseIds.ToList();
				return list.Select(mediator.TryGetSuitCase);
			}
			return (mediator.TryGetCaseSet(id) ?? new CaseSet()).GetOrderedCases();
		}, DocumentSelectionReferrerType.CaseSet, (mediator, id) => !(mediator.TryGetWorkingSet(id) is null), (mediator, id) => int.Parse(id));

		private DocumentSelectionType(
            string key, 
            string description, 
            DocumentCategory defaultDocumentCategory, 
            DocumentCategory[] displayDocumentCategories, 
            Func<IMediator, int, string> getTitle, 
            Func<IMediator, int, IList<int>, IEnumerable<Case>> getOrderedCases, 
            DocumentSelectionReferrerType referrerType, 
            Func<IMediator, int, bool> isValidEntity,
            Func<IMediator, string, int> getIntId)
		{
			Description = description;
			DefaultDocumentCategory = defaultDocumentCategory;
			DisplayDocumentCategories = displayDocumentCategories;
			GetTitle = getTitle;
			GetOrderedCases = getOrderedCases;
			ReferrerType = referrerType;
			IsValidEntity = isValidEntity;
            GetIntId = getIntId;
            Add(key, this);
		}

		public string Description { get; }
		public DocumentCategory DefaultDocumentCategory { get; }
		public DocumentCategory[] DisplayDocumentCategories { get; }
		public Func<IMediator, int, string> GetTitle { get; }
		public Func<IMediator, int, IList<int>, IEnumerable<Case>> GetOrderedCases { get; }
		public DocumentSelectionReferrerType ReferrerType { get; }
		public Func<IMediator, int, bool> IsValidEntity { get; }
        public Func<IMediator, string, int> GetIntId { get; }
    }
}