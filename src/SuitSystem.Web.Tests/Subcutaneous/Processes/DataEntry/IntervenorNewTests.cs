using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class IntervenorNewTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Add_minimal_mvba_client_should_save_the_Attorney()
		{
			var subjurisdiction = TestObjects.AnySubjurisdiction;
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.SetMvbaClient(subjurisdiction)
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.ClientSubjurisdiction.ShouldBeEqualTo(subjurisdiction);
		}

		[Test][Retry(2)]
		public void Add_minimal_non_mvba_client_should_save_the_Attorney()
		{
			const string name = "Bob";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
		}

		[Test][Retry(2)]
		public void Add_non_mvba_client_with_Attorney_address_care_of_only_should_save_the_address()
		{
			const string name = "Bob";
			const string careOf = "care of";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
                .Set(x =>
                {
                    Debug.Assert(x.Attorney.Address != null, "x.Attorney.Address != null");
                    x.Attorney.Address.CareOf = careOf;
                })
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
            Debug.Assert(!(intervenor.ExternalAttorney?.Address is null), "intervenor.ExternalAttorney.Address is not null");
            intervenor.ExternalAttorney.Address.CareOf.ShouldBeEqualTo(careOf);
		}

		[Test][Retry(2)]
		public void Add_non_mvba_client_with_Attorney_address_city_only_should_save_the_address()
		{
			const string name = "Bob";
			const string city = "Austin";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
                .Set(x =>
                {
                    Debug.Assert(x.Attorney.Address != null, "x.Attorney.Address != null");
                    x.Attorney.Address.City = city;
                })
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
            Debug.Assert(!(intervenor.ExternalAttorney?.Address is null), "intervenor.ExternalAttorney.Address is not null");
            intervenor.ExternalAttorney.Address.City.ShouldBeEqualTo(city);
		}

		[Test][Retry(2)]
		public void Add_non_mvba_client_with_Attorney_address_state_only_should_save_the_address()
		{
			const string name = "Bob";
			var state = new SemanticDropDownListModel
			{
				SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
			};
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
                .Set(x =>
                {
                    Debug.Assert(x.Attorney.Address != null, "x.Attorney.Address != null");
                    x.Attorney.Address.State = state;
                })
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
            Debug.Assert(!(intervenor.ExternalAttorney?.Address is null), "intervenor.ExternalAttorney.Address is not null");
            Debug.Assert(intervenor.ExternalAttorney.Address.State != null, "intervenor.ExternalAttorney.Address.State != null");
            intervenor.ExternalAttorney.Address.State.Key.ShouldBeEqualTo(state.SelectedValue.Key);
		}

		[Test][Retry(2)]
		public void Add_non_mvba_client_with_Attorney_address_street_only_should_save_the_address()
		{
			const string name = "Bob";
			const string street = "123 main st";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
                .Set(x =>
                {
                    Debug.Assert(x.Attorney.Address != null, "x.Attorney.Address != null");
                    x.Attorney.Address.Street = street;
                })
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
            Debug.Assert(!(intervenor.ExternalAttorney?.Address is null), "intervenor.ExternalAttorney.Address is not null");
            intervenor.ExternalAttorney.Address.Street.ShouldBeEqualTo(street);
		}

		[Test][Retry(2)]
		public void Add_non_mvba_client_with_Attorney_address_zip_code_only_should_save_the_address()
		{
			const string name = "Bob";
			const string zipCode = "78787";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
                .Set(x =>
                {
                    Debug.Assert(x.Attorney.Address != null, "x.Attorney.Address != null");
                    x.Attorney.Address.ZipCode = zipCode;
                })
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
            Debug.Assert(!(intervenor.ExternalAttorney?.Address is null), "intervenor.ExternalAttorney.Address is not null");
            intervenor.ExternalAttorney.Address.ZipCode.ShouldBeEqualTo(zipCode);
		}

		[Test][Retry(2)]
		public void Add_non_mvba_client_with_Attorney_address_zip_plus_only_should_save_the_address()
		{
			const string name = "Bob";
			const string zipPlus = "1232";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
                .Set(x =>
                {
                    Debug.Assert(x.Attorney.Address != null, "x.Attorney.Address != null");
                    x.Attorney.Address.ZipPlus = zipPlus;
                })
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
            Debug.Assert(!(intervenor.ExternalAttorney?.Address is null), "intervenor.ExternalAttorney.Address is not null");
            intervenor.ExternalAttorney.Address.ZipPlus.ShouldBeEqualTo(zipPlus);
		}

		[Test][Retry(2)]
		public void Add_non_mvba_client_with_Attorney_bar_number_should_save_the_Attorney()
		{
			const string name = "Bob";
			const string barNumber = "bar number";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
				.Set(x => x.Attorney.BarNumber = barNumber)
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
            Debug.Assert(!(intervenor.ExternalAttorney is null), "intervenor.ExternalAttorney is not null");
            intervenor.ExternalAttorney.BarNumber.ShouldBeEqualTo(barNumber);
		}

		[Test][Retry(2)]
		public void Add_non_mvba_client_with_Attorney_firm_name_should_save_the_Attorney()
		{
			const string name = "Bob";
			const string firmName = "firm";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
				.Set(x => x.Attorney.FirmName = firmName)
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
            Debug.Assert(!(intervenor.ExternalAttorney is null), "intervenor.ExternalAttorney is not null");
            intervenor.ExternalAttorney.FirmName.ShouldBeEqualTo(firmName);
		}

		[Test][Retry(2)]
		public void Add_non_mvba_client_with_Attorney_name_should_save_the_Attorney()
		{
			const string name = "Bob";
			const string attorneyName = "attorney name";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
				.Set(x => x.Attorney.Name = attorneyName)
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
            Debug.Assert(!(intervenor.ExternalAttorney is null), "intervenor.ExternalAttorney is not null");
            intervenor.ExternalAttorney.Name.ShouldBeEqualTo(attorneyName);
		}

		[Test][Retry(2)]
		public void Add_non_mvba_client_with_fully_populated_Attorney_and_address_should_save_all_inputs()
		{
			const string name = "Bob";
			const string barNumber = "abc123";
			const string attorneyName = "John Smith";
			const string firmName = "Mvba";
			const string careOf = "Mary";
			const string street = "123 Main st";
			const string city = "Austin";
			var state = new SemanticDropDownListModel
			{
				SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
			};
			
			const string zipCode = "78787";
			const string zipPlus = "1231";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Set(x => x.Name = name)
				.Set(x => x.Attorney.Name = attorneyName)
				.Set(x => x.Attorney.BarNumber = barNumber)
				.Set(x => x.Attorney.FirmName = firmName)
                // ReSharper disable PossibleNullReferenceException
                .Set(x => x.Attorney.Address.CareOf = careOf)
                .Set(x => x.Attorney.Address.Street = street)
				.Set(x => x.Attorney.Address.City = city)
				.Set(x => x.Attorney.Address.State = state)
				.Set(x => x.Attorney.Address.ZipCode = zipCode)
				.Set(x => x.Attorney.Address.ZipPlus = zipPlus)
                // ReSharper restore PossibleNullReferenceException
				.Save();

			var intervenors = Wrappers.Subcutaneous.Repository.GetAll<Party>()
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.ToList();

			intervenors.Count.ShouldBeEqualTo(1);
			var intervenor = intervenors.First();
			intervenor.Name.ShouldBeEqualTo(name);
            Debug.Assert(!(intervenor.ExternalAttorney is null), "intervenor.ExternalAttorney is not null");
            intervenor.ExternalAttorney.Name.ShouldBeEqualTo(attorneyName);
			intervenor.ExternalAttorney.BarNumber.ShouldBeEqualTo(barNumber);
			intervenor.ExternalAttorney.FirmName.ShouldBeEqualTo(firmName);
            Debug.Assert(!(intervenor.ExternalAttorney?.Address is null), "intervenor.ExternalAttorney.Address is not null");
			intervenor.ExternalAttorney.Address.CareOf.ShouldBeEqualTo(careOf);
			intervenor.ExternalAttorney.Address.Street.ShouldBeEqualTo(street);
			intervenor.ExternalAttorney.Address.City.ShouldBeEqualTo(city);
            Debug.Assert(intervenor.ExternalAttorney.Address.State != null, "intervenor.ExternalAttorney.Address.State != null");
            intervenor.ExternalAttorney.Address.State.Key.ShouldBeEqualTo(state.SelectedValue.Key);
			intervenor.ExternalAttorney.Address.ZipCode.ShouldBeEqualTo(zipCode);
			intervenor.ExternalAttorney.Address.ZipPlus.ShouldBeEqualTo(zipPlus);
		}
	}
}