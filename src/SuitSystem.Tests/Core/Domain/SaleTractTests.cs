using System;
using System.Collections.Generic;
using System.Reflection;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class SaleTractTests
	{
		[TestFixture]
		public class When_asked_if_the_tract_is_a_resale
		{
			private SaleTract _saleTract;
			private bool _isReSaleTract;
			private Tract _tract;

			[SetUp]
			public void BeforeEachTest()
			{
				_tract = new Tract
					{
						Id = 1,
						AccountNumber = "A1234"
					};
				_saleTract = new SaleTract
					{
						Status = TractSaleStatus.SalePending,
						Tract = _tract

					};
				
				var sale = new Sale
					{
						County = new County
							{
								Id = 1,
								Name = "Anderson"
							},
						SaleDate = new DateTime(2011, 11, 23),
						SaleType = SaleType.CatalogOnly
					};
				sale.Tracts.Add(_saleTract);
				AddSaleTractReferenceToTract(_saleTract);
			}

			private static void AddSaleTractReferenceToTract(SaleTract saleTract)
			{
				var field = typeof(Tract).GetField("_saleTracts", BindingFlags.NonPublic | BindingFlags.Instance);
// ReSharper disable once PossibleNullReferenceException
				var list = (IList<SaleTract>)field.GetValue(saleTract.Tract);
				if (list is null)
				{
					list = new List<SaleTract>();
					field.SetValue(saleTract.Tract, list);
				}
				if (!list.Contains(saleTract))
				{
					list.Add(saleTract);
				}
			}

			[Test][Retry(2)]
			public void Should_return_true_if_tract_had_prior_bid_in_trust()
			{
				Test
					.Given(_saleTract)
					.When(Asked_if_the_tract_is_a_resale)
					.With(Tract_that_had_prior_bid_in_trust)
					.Should(Return_true)
					.Verify();
			}
			
			[Test][Retry(2)]
			public void Should_return_true_if_tract_has_prior_withdrawn_after_bid_in_trust()
			{
				Test
					.Given(_saleTract)
					.When(Asked_if_the_tract_is_a_resale)
					.With(Tract_that_has_prior_withdrawn_prior_after_bid_in_trust)
					.Should(Return_true)
					.Verify();
			}
			
			[Test][Retry(2)]
			public void Should_return_false_if_tract_has_no_prior_bid_in_trust()
			{
				Test
					.Given(_saleTract)
					.When(Asked_if_the_tract_is_a_resale)
					.With(Tract_that_has_no_prior_bid_in_trust)
					.Should(Return_false)
					.Verify();
			}

			private void Tract_that_has_no_prior_bid_in_trust()
			{
				var saleTract = new SaleTract
				{
					Status = TractSaleStatus.SalePending,
					Tract = _tract
				};
				var sale = new Sale
				{
					County = new County
					{
						Id = 1,
						Name = "Anderson"
					},
					SaleDate = new DateTime(2011, 10, 30),
					SaleType = SaleType.CatalogOnly
				};
				sale.Tracts.Add(saleTract);
				AddSaleTractReferenceToTract(saleTract);
			}
				
			private void Tract_that_had_prior_bid_in_trust()
			{
				var saleTract = new SaleTract
					{
						Status = TractSaleStatus.BidInTrust,
						Tract = _tract
					};
				var sale = new Sale
					{
						County = new County
							{
								Id = 1,
								Name = "Anderson"
							},
						SaleDate = new DateTime(2011, 10, 23),
						SaleType = SaleType.CatalogOnly
					};
				sale.Tracts.Add(saleTract);
				AddSaleTractReferenceToTract(saleTract);
			}

			private void Tract_that_has_prior_withdrawn_prior_after_bid_in_trust()
			{
				Tract_that_had_prior_bid_in_trust();
				var saleTract = new SaleTract
					{
						Status = TractSaleStatus.Withdrawn,
						Tract = _tract
					};
				var sale = new Sale
					{
						County = new County
							{
								Id = 1,
								Name = "Anderson"
							},
						SaleDate = new DateTime(2011, 10, 30),
						SaleType = SaleType.CatalogOnly
					};
				sale.Tracts.Add(saleTract);
				AddSaleTractReferenceToTract(saleTract);
			}

			private void Return_true()
			{
				_isReSaleTract.ShouldBeTrue();	
			}

			private void Return_false()
			{
				_isReSaleTract.ShouldBeFalse();	
			}

			private void Asked_if_the_tract_is_a_resale()
			{
				_isReSaleTract = _saleTract.IsReSale();
			}
		}
	}
}