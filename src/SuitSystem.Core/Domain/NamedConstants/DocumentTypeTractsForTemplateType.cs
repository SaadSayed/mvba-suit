using System;
using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class DocumentTypeTractsForTemplateType : NamedConstant<DocumentTypeTractsForTemplateType>
	{
		public static readonly DocumentTypeTractsForTemplateType NoTracts = new DocumentTypeTractsForTemplateType("notracts", (t, c, generateAll, s) => new List<Tract>());
		[DefaultKey]
		public static readonly DocumentTypeTractsForTemplateType NoUserSelectedTracts = new DocumentTypeTractsForTemplateType("nouserselectedtracts", (t, c, generateAll, s) => null);
		public static readonly DocumentTypeTractsForTemplateType SelectedTractsForCTATaxSchedule = new DocumentTypeTractsForTemplateType("selectedtractsforctataxschedule", (t, c, generateAll, s) => generateAll ? GetTractsForCtaTaxStatementFrom(c.ActiveTracts) : t.CTAScheduleFor);
		public static readonly DocumentTypeTractsForTemplateType SelectedTractsForLisPendens = new DocumentTypeTractsForTemplateType("selectedtractsforlispenens", (t, c, generateAll, s) => generateAll ? GetTractsForLisPendensFrom(c.ActiveTracts) : t.LisPendensFor);
		public static readonly DocumentTypeTractsForTemplateType SelectedTractsOnly = new DocumentTypeTractsForTemplateType("selectedtractsonly", (t, c, generateAll, s) => t.SelectedTracts);
		public static readonly DocumentTypeTractsForTemplateType SelectedTractsForOrderOfSale = new DocumentTypeTractsForTemplateType("selectedtractsfororderofsale", (t, c, generateAll, s) => s is null ? t.SelectedTracts : t.SelectedTracts.Where(x=>x.Case == c));
		public static readonly DocumentTypeTractsForTemplateType SelectedTractsWithFallbackToActiveTracts = new DocumentTypeTractsForTemplateType("selectedwithfallbacktoactive", (t, c, generateAll, s) => t.SelectedTracts.Any() ? t.SelectedTracts : c.ActiveTracts);

		private DocumentTypeTractsForTemplateType(string key, Func<TemplateAggregateListContainer, Case, bool, Sale, IEnumerable<Tract>> getTractsForTemplate)
		{
			GetTractsForTemplate = getTractsForTemplate;
			Add(key, this);
		}

		public Func<TemplateAggregateListContainer, Case, bool, Sale, IEnumerable<Tract>> GetTractsForTemplate { get; }

		private static IEnumerable<Tract> GetTractsForCtaTaxStatementFrom(IEnumerable<Tract> tracts)
		{
			return tracts;
		}

		public static IEnumerable<Tract> GetTractsForLisPendensFrom(IEnumerable<Tract> tracts)
		{
			return tracts.Where(tract => tract.AccountType == PropertyAccountType.Real || tract.AccountType == PropertyAccountType.Oil);
		}

		public static IEnumerable<Tract> GetTractsForOrderOfSaleFrom(IEnumerable<Tract> tracts)
		{
			return tracts.Where(tract => tract.AccountType != PropertyAccountType.Personal);
		}
	}
}