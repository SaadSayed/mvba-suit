using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapMvbaContactTests
	{
		[TestFixture]
		public class When_asked_to_map : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_sale_with_no_tracts__should_not_map_the_contact()
			{
				var converter = IoCUtility.GetInstance<MapMvbaContact>();
				var target = new SaleTemplateData();
				var sale = new Sale();
				var templateData = new TemplateData
				                   {
					                   Sale = sale
				                   };
				converter.MapTo(target, templateData, null);
				target.MvbaContact.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_tract_with_1_inactive_and_1_active_tract_property_account__should_map_the_contact_to_the_active_property_account_jurisdiction()
			{
				var converter = IoCUtility.GetInstance<MapMvbaContact>();
				var target = new SaleTemplateData();
				var sale = new Sale();
				var tract = new Tract();
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                AccountNumber = "a",
					                                Inactive = true,
					                                Jurisdiction = new Jurisdiction
					                                               {
						                                               MvbaContactPerson = "a"
					                                               }
				                                });
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                AccountNumber = "b",
					                                Jurisdiction = new Jurisdiction
					                                               {
						                                               MvbaContactPerson = "b"
					                                               }
				                                });
				var saleTract = new SaleTract
				                {
					                Tract = tract
				                };
				sale.Tracts.Add(saleTract);
				var templateData = new TemplateData
				                   {
					                   Sale = sale
				                   };
				converter.MapTo(target, templateData, null);
				target.MvbaContact.ContactPerson.ShouldBeEqualTo("b"); // contact person of the 1st active tract
			}
		}
	}
}