using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class TractNewTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void When_the_Account_Number_has_leading_whitespace__should_trim_the_whitespace()
		{
			const string accountNumber = " \t\r\nAN12312";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Set(x => x.AccountNumber = accountNumber)
				.Save();

			var tract = Repository.GetAll<Tract>().Single();
			tract.AccountNumber.ShouldBeEqualTo("AN12312");
		}
	
		[Test][Retry(2)]
		public void When_the_Account_Number_has_trailing_whitespace__should_trim_the_whitespace()
		{
			const string accountNumber = "AN12312 \t\r\n";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Set(x => x.AccountNumber = accountNumber)
				.Save();

			var tract = Repository.GetAll<Tract>().Single();
			tract.AccountNumber.ShouldBeEqualTo("AN12312");
		}

		[Test][Retry(2)]
		public void Can_save_fully_populated_Tract_with_bidirectional_link_to_Defendant()
		{
			const string accountNumber = "AN12312";
			const string legalDescription = "legal goo";
			const string assessedName = "joe bob";
			const string deedReference = "book iii page 09812";
			var propertyType = GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Real) ;
			const string careOf = "Mary";
			const string street = "123 Main";
			const string city = "Austin";
			var state = State.Texas;
			const string zipCode = "78787";
			const string zipPlus = "1212";
			const decimal marketValue = 12312.22m;

			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewDefendant()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Set(x => x.AccountNumber = accountNumber)
				.Set(x => x.LegalDescription = legalDescription)
				.Set(x => x.AssessedName = assessedName)
				.Set(x => x.DeedReference = deedReference)
				.Set(x => x.MarketValue = marketValue)
				.Set(x => x.PropertyType.SelectedValue = propertyType)
				.Set(x => x.SitusAddress.CareOf = careOf)
				.Set(x => x.SitusAddress.Street = street)
				.Set(x => x.SitusAddress.City = city)
				.Set(x => x.SitusAddress.State = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state)
                })
				.Set(x => x.SitusAddress.ZipCode = zipCode)
				.Set(x => x.SitusAddress.ZipPlus = zipPlus)
				.Save();

			var tracts = Wrappers.Subcutaneous.Repository.GetAll<Tract>().ToList();

			tracts.Count.ShouldBeEqualTo(1);
			var tract = tracts.First();
			tract.AccountNumber.ShouldBeEqualTo(accountNumber);
			tract.LegalDescription.ShouldBeEqualTo(legalDescription);
			tract.AssessedName.ShouldBeEqualTo(assessedName);
			tract.DeedReference.ShouldBeEqualTo(deedReference);
			tract.MarketValue.ShouldBeEqualTo(marketValue);
			tract.AccountType.Key.ShouldBeEqualTo(propertyType.Key);
            Debug.Assert(tract.SitusAddress != null, "tract.SitusAddress != null");
            tract.SitusAddress.CareOf.ShouldBeEqualTo(careOf);
			tract.SitusAddress.Street.ShouldBeEqualTo(street);
			tract.SitusAddress.City.ShouldBeEqualTo(city);
			tract.SitusAddress.State.ShouldBeEqualTo(state);
			tract.SitusAddress.ZipCode.ShouldBeEqualTo(zipCode);
			tract.SitusAddress.ZipPlus.ShouldBeEqualTo(zipPlus);

			tract.Defendants.Count.ShouldBeEqualTo(1);
			var defendant = tract.Defendants.First();
			defendant.GetLinkedTracts().First().ShouldBeEqualTo(tract);
		}

		[Test][Retry(2)]
		public void Can_save_minimal_Tract()
		{
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save();

			var tracts = Wrappers.Subcutaneous.Repository.GetAll<Tract>().ToList();

			tracts.Count.ShouldBeEqualTo(1);
		}

		[Test][Retry(2)]
		public void Can_save_minimal_Tract_with_bidirectional_link_to_Defendant()
		{
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewDefendant()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save();

			var tracts = Wrappers.Subcutaneous.Repository.GetAll<Tract>().ToList();

			tracts.Count.ShouldBeEqualTo(1);
			var tract = tracts.First();
			tract.Defendants.Count.ShouldBeEqualTo(1);
			var defendant = tract.Defendants.First();
			defendant.GetLinkedTracts().First().ShouldBeEqualTo(tract);
		}
	}
}