using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Service.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToSuitCaseModelsTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_Tract : SubcutaneousIntegrationTestBase
		{
			private ConvertToSuitCaseModels _converter;
			private Sale _sale;
			private HashSet<int> _selectedTractsIds;
			private Tract _tract;

			protected override void Before_Each_Test()
			{
				_converter = IoCUtility.GetInstance<ConvertToSuitCaseModels>();
				_sale = new Sale();
				_tract = new Tract();
				_selectedTractsIds = new HashSet<int>();
			}

			[Test][Retry(2)]
			public void Given_the_Tract_has_status_BidInTrust__should_set_DisableSelection_to_true()
			{
				_sale.Tracts.Add(new SaleTract
					                 {
						                 Tract = _tract,
						                 Status = TractSaleStatus.BidInTrust
					                 });
				var result = _converter.ConvertTract(_sale, _tract, _selectedTractsIds, TractSaleOperation.TractsInSale);
				result.DisableSelection.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_Tract_has_status_SalePending__should_set_DisableSelection_to_false()
			{
				_sale.Tracts.Add(new SaleTract
					                 {
						                 Tract = _tract,
						                 Status = TractSaleStatus.SalePending
					                 });
				var result = _converter.ConvertTract(_sale, _tract, _selectedTractsIds, TractSaleOperation.TractsInSale);
				result.DisableSelection.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_Tract_has_status_Sold__should_set_DisableSelection_to_true()
			{
				_sale.Tracts.Add(new SaleTract
					                 {
						                 Tract = _tract,
						                 Status = TractSaleStatus.Sold
					                 });
				var result = _converter.ConvertTract(_sale, _tract, _selectedTractsIds, TractSaleOperation.TractsInSale);
				result.DisableSelection.ShouldBeTrue();
			}
		}
	}
}