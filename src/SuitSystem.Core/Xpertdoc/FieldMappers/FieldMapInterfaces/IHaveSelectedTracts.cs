using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveSelectedTracts
	{
		bool HasSelectedTracts { get; set; }
		IReadOnlyList<TractModelForTemplates> SelectedTracts { get; set; }
	}

	public interface IHaveSaleTracts
	{
		bool HasSaleTracts { get; set; }
		IList<SaleTractModelForTemplates> SaleTracts { get; set; }
	}

	public interface IHavePurchaserDeedTracts
	{
		bool HasPurchaserDeedTracts { get; set; }
		IList<SaleTractModelForTemplates> PurchaserDeedTracts { get; set; }
	}

	public interface IHaveBidInTrustDeedTracts
	{
		IList<SaleTractModelForTemplates> BidInTrustDeedTracts { get; set; }
		bool HasBidInTrustDeedTracts { get; set; }
	}

	public interface IHaveResaleDeedTracts
	{
		bool HasReSaleDeedTracts { get; set; }
		IList<SaleTractModelForTemplates> ReSaleDeedTracts { get; set; }
	}

	public interface IHaveSaleCases
	{
		IList<SaleCaseModelForTemplates> SaleCases { get; set; }
	}

	public interface IHaveResaleCases
	{
		IList<SaleCaseModelForTemplates> ReSaleCases { get; set; }
	}

	public interface IHaveResaleTracts
	{
		bool HasReSaleTracts { get; set; }
		IList<ResaleTractModelForTemplates> ReSaleTracts { get; set; }
	}
}