using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit.Defendants
{
	[TestFixture]
	public class When_asked_to_Save : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Empty_Mailing_Address_with_HasMailingAddress_set_to_true_should_be_saved()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
				.NewDefendantWithIncompleteMailingAddress()
				.Save();
		}

		[Test][Retry(2)]
		public void Fully_populated_Mailing_Address_should_be_saved()
		{
			const string text = "pokas";

			const string careOf = "c/o Bob";
			const string city = "Austin";
			var state = State.Texas;
			const string zipCode = "78787";
			const string zipPlus = "1231";
			var countryType = Country.UnitedStates;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
				.NewDefendantWithoutMailingAddress()
                .Set(x=>x.HasMailingAddress = true)
				.Set(x => x.MailingAddress.CareOf = careOf)
				.Set(x => x.MailingAddress.Street = text)
				.Set(x => x.MailingAddress.City = city)
				.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state)
                })
				.Set(x => x.MailingAddress.ZipCode = zipCode)
				.Set(x => x.MailingAddress.ZipPlus = zipPlus)
				.Set(x => x.MailingAddress.CountryType = countryType.Key)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.MailingAddress.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			defendant.MailingAddress.CareOf.ShouldBeEqualTo(careOf);
			defendant.MailingAddress.Street.ShouldBeEqualTo(text);
			defendant.MailingAddress.City.ShouldBeEqualTo(city);
			defendant.MailingAddress.State.ShouldBeEqualTo(state);
			defendant.MailingAddress.ZipCode.ShouldBeEqualTo(zipCode);
			defendant.MailingAddress.ZipPlus.ShouldBeEqualTo(zipPlus);
			defendant.MailingAddress.CountryType.ShouldBeEqualTo(countryType);
		}

		[Test][Retry(2)]
		public void Fully_populated_Service_Address_should_be_saved()
		{
			const string text = "pokas";

			const string careOf = "c/o Bob";
			const string city = "Austin";
			const string county = "Williamson";
			var state = State.Texas;
			var country = Country.UnitedStates;
			const string zipCode = "78787";
			const string zipPlus = "1231";
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceAddress.CareOf = careOf)
				.Set(x => x.ServiceAddress.Street = text)
				.Set(x => x.ServiceAddress.City = city)
				.Set(x => x.ServiceAddress.CountyName = county)
				.Set(x => x.ServiceAddress.State = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state)
                })
				.Set(x => x.ServiceAddress.CountryType = country.Key)
				.Set(x => x.ServiceAddress.ZipCode = zipCode)
				.Set(x => x.ServiceAddress.ZipPlus = zipPlus)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceAddress.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			defendant.ServiceAddress.CareOf.ShouldBeEqualTo(careOf);
			defendant.ServiceAddress.Street.ShouldBeEqualTo(text);
			defendant.ServiceAddress.City.ShouldBeEqualTo(city);
			defendant.ServiceAddress.County.ShouldBeEqualTo(county);
			defendant.ServiceAddress.State.ShouldBeEqualTo(state);
			defendant.ServiceAddress.CountryType.ShouldBeEqualTo(country);
			defendant.ServiceAddress.ZipCode.ShouldBeEqualTo(zipCode);
			defendant.ServiceAddress.ZipPlus.ShouldBeEqualTo(zipPlus);
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Federal_Government_with_a_non_null_Alias_should_not_save_the_Alias()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.FederalGovernment)
				})
				.Set(x => x.Alias = "adsa2")
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.Alias.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Federal_Government_with_a_non_null_Business_Incorporation_States_should_not_save_the_Business_Incorporation_State()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.FederalGovernment)
                })
				.Set(x => x.BusinessIncorporationState = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Tennessee)
                })
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.BusinessState.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Federal_Government_with_a_non_null_Business_Status_should_not_save_the_Business_Status()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.FederalGovernment)
                })
				.Set(x => x.BusinessStatus = new SemanticDropDownListModel
				{
					SelectedValue = GetBusinessStatusesDropDownList.GetItem(BusinessStatus.Active)
				})
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.BusinessStatus.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Federal_Government_with_a_non_null_Mailing_Address_Street_should_not_save_the_Mailing_Address()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.FederalGovernment)
				})
				.Set(x => x.MailingAddress.Street = "adsa2")
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.MailingAddress.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			defendant.MailingAddress.Street.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Federal_Government_with_a_non_null_Phone_Extension_should_not_save_the_Phone_Extension()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.FederalGovernment)
				})
				.Set(x => x.Phone.Extension = "512 555 1212")
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
            Debug.Assert(!(defendant.Phone is null), "defendant.Phone should not be null");
            defendant.Phone.Extension.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Federal_Government_with_a_non_null_Phone_Number_should_not_save_the_Phone_Number()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.FederalGovernment)
				})
				.Set(x => x.Phone.Number = "512 555 1212")
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
            Debug.Assert(!(defendant.Phone is null), "defendant.Phone should not be null");
            defendant.Phone.Number.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Federal_Government_with_a_non_null_Service_Party_Type_should_not_save_the_Service_Party_Type()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.FederalGovernment)
				})
				.Set(x => x.ServicePartyType = new SemanticDropDownListModel
				{
					SelectedValue = GetServicePartyTypesDropDownList.GetItem(ServicePartyType.LegalCounsel)
				})
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServicePartyType.ShouldBeEqualTo(ServicePartyType.None);
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Federal_Government_with_a_non_null_Service_Party_should_not_save_the_Service_Party()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.FederalGovernment)
				})
				.Set(x => x.ServiceParty = "Bob")
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceParty.ShouldBeEqualTo(null);
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Federal_Government_with_a_non_null_Service_Type_should_save_Personal_Service_Type()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.FederalGovernment)
				})
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
				})
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceType.ShouldBeEqualTo(ServiceType.PersonalService);
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Generic_Business_with_a_non_null_Business_Incorporation_States_should_not_save_the_Business_Incorporation_State()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.GenericBusiness)
                })
				.Set(x => x.BusinessIncorporationState = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Tennessee)
                })
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.BusinessState.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Generic_Business_with_a_non_null_Business_Status_should_not_save_the_Business_Status()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.GenericBusiness)
                })
				.Set(x => x.BusinessStatus = new SemanticDropDownListModel
				{
					SelectedValue = GetBusinessStatusesDropDownList.GetItem(BusinessStatus.Active)
                })
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.BusinessStatus.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Individual_with_a_non_null_Business_Incorporation_States_should_not_save_the_Business_Incorporation_State()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Individual)
                })
				.Set(x => x.BusinessIncorporationState = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Tennessee)
                })
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.BusinessState.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Individual_with_a_non_null_Business_Status_should_not_save_the_Business_Status()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Individual)
                })
				.Set(x => x.BusinessStatus = new SemanticDropDownListModel
				{
					SelectedValue = GetBusinessStatusesDropDownList.GetItem(BusinessStatus.Active)
                })
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.BusinessStatus.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Individual_with_a_non_null_Service_Party_Type_should_not_save_the_Service_Party_Type()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Individual)
                })
				.Set(x => x.ServicePartyType = new SemanticDropDownListModel
				{
					SelectedValue = GetServicePartyTypesDropDownList.GetItem(ServicePartyType.LegalCounsel)
				})
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServicePartyType.ShouldBeEqualTo(ServicePartyType.None);
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_Individual_with_a_non_null_Service_Party_should_not_save_the_Service_Party()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Individual)
                })
				.Set(x => x.ServiceParty = "Bob")
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceParty.ShouldBeEqualTo(null);
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_State_of_Texas_with_a_non_null_Business_Incorporation_States_should_not_save_the_Business_Incorporation_State()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.StateOfTexas)
                })
				.Set(x => x.BusinessIncorporationState = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Tennessee)
                })
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.BusinessState.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Defendant_Type_State_of_Texas_with_a_non_null_Business_Status_should_not_save_the_Business_Status()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.StateOfTexas)
                })
				.Set(x => x.BusinessStatus = new SemanticDropDownListModel
				{
					SelectedValue = GetBusinessStatusesDropDownList.GetItem(BusinessStatus.Active)
                })
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.BusinessStatus.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_Service_Type_Secretary_of_State_and_Texas_SOS_type_and_non_Texas_Business_Incorporation_State_should_not_save_the_Defendant()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Corporation)
                })
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.SecretaryOfState)
				})
				.Set(x => x.SecretaryOfStateType = new SemanticDropDownListModel
				{
					SelectedValue = GetSecretaryOfStateTypesDropDownList.GetItem(SecretaryOfStateType.TexasCorpNotAppointed)
				})
				.Set(x => x.BusinessStatus = new SemanticDropDownListModel
				{
					SelectedValue = GetBusinessStatusesDropDownList.GetItem(BusinessStatus.Active)
                })
				.Set(x => x.BusinessIncorporationState = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Tennessee)
                })
				.Save("Defendant Business State must be Texas when Secretary of State Type is Texas", false);
		}

		[Test][Retry(2)]
		public void Given_Service_Type_Secretary_of_State_and_out_of_state_SOS_type_and_Texas_Business_Incorporation_State_should_not_save_the_Defendant()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Corporation)
                })
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.SecretaryOfState)
				})
				.Set(x => x.SecretaryOfStateType = new SemanticDropDownListModel
				{
					SelectedValue = GetSecretaryOfStateTypesDropDownList.GetItem(SecretaryOfStateType.OosCorpInactive)
				})
				.Set(x => x.BusinessStatus = new SemanticDropDownListModel
				{
					SelectedValue = GetBusinessStatusesDropDownList.GetItem(BusinessStatus.Active)
                })
				.Set(x => x.BusinessIncorporationState = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                })
				.Save("Defendant Business State cannot be Texas when Secretary of State Type is Out of State", false);
		}

		[Test][Retry(2)]
		public void Given_Service_Type_set_to_No_Service_and_null_Secretary_of_State_Type_should_save_the_Defendant()
		{
			var serviceType = ServiceType.NoService;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(serviceType)
				})
				.Set(x => x.SecretaryOfStateType = null)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceType.ShouldBeEqualTo(serviceType);
		}

		[Test][Retry(2)]
		public void Given_Service_Type_set_to_Secretary_of_State_and_non_null_Secretary_of_State_Type_should_save_the_Defendant()
		{
			var serviceType = ServiceType.SecretaryOfState;
			var secretaryOfStateType = SecretaryOfStateType.TexasCorpNotFound;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Corporation)
                })
				.Set(x => x.BusinessStatus = new SemanticDropDownListModel
				{
					SelectedValue = GetBusinessStatusesDropDownList.GetItem(BusinessStatus.Active)
                })
				.Set(x => x.BusinessIncorporationState = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                })
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(serviceType)
				})
				.Set(x => x.SecretaryOfStateType = new SemanticDropDownListModel
				{
					SelectedValue = GetSecretaryOfStateTypesDropDownList.GetItem(secretaryOfStateType)
                })
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceType.ShouldBeEqualTo(serviceType);
			defendant.SecretaryOfStateType.ShouldBeEqualTo(secretaryOfStateType);
		}

		[Test][Retry(2)]
		public void Given_capacity_JudgmentLienHolder_and_non_null_Lien_Reference_should_save_the_Lien_Reference()
		{
			const string lienReference = "poakspdo";
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Capacity = new SemanticDropDownListModel
                {
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.JudgmentLienholder)
                })
				.Set(x => x.LienReference = lienReference)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.LienReference.ShouldBeEqualTo(lienReference);
		}

		[Test][Retry(2)]
		public void Given_capacity_LienHolder_and_non_null_Lien_Reference_should_save_the_Lien_Reference()
		{
			const string lienReference = "poakspdo";
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Capacity = new SemanticDropDownListModel
                {
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
				})
				.Set(x => x.LienReference = lienReference)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.LienReference.ShouldBeEqualTo(lienReference);
		}

		[Test][Retry(2)]
		public void Given_capacity_PersonalLiability_and_Service_Type_Citation_by_Posting_should_not_save_the_Defendant()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Capacity = new SemanticDropDownListModel
				{
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
				})
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
				})
				.Save("Defendant with Personal Liability cannot have Service Type of Citation by Posting", false);
		}

		[Test][Retry(2)]
		public void Given_capacity_PersonalLiability_and_Service_Type_Citation_by_Publication_should_not_save_the_Defendant()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Capacity = new SemanticDropDownListModel
				{
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
				})
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPublication)
				})
				.Save("Defendant with Personal Liability cannot have Service Type of Citation by Publication", false);
		}

		[Test][Retry(2)]
		public void Given_Service_Type_set_to_No_Service_and_non_null_Secretary_of_State_Type_should_not_save_the_Defendant()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.NoService)
				})
				.Set(x => x.SecretaryOfStateType = new SemanticDropDownListModel
				{
					SelectedValue = GetSecretaryOfStateTypesDropDownList.GetItem(SecretaryOfStateType.TexasCorpNotFound)
				})
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.SecretaryOfStateType.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_capacity_NoPersonalLiability_and_non_null_Lien_Reference_should_not_save_the_Defendant()
		{
			const string lienReference = "poakspdo";
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Capacity = new SemanticDropDownListModel
				{
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.NoPersonalLiability)
				})
				.Set(x => x.LienReference = lienReference)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.LienReference.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_capacity_PersonalLiability_and_non_null_Lien_Reference_should_not_save_the_Defendant()
		{
			const string lienReference = "poakspdo";
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Capacity = new SemanticDropDownListModel
				{
					SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability)
				})
				.Set(x => x.LienReference = lienReference)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.LienReference.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_only_a_Name___should_be_able_to_save()
		{
			const string name = "Bob";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Name = name)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.Name.ShouldBeEqualTo(name);
		}

		[Test][Retry(2)]
		public void Mailing_address_with_only_Care_Of_populated_should_be_saved()
		{
			const string text = "pokas";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewDefendantWithIncompleteMailingAddress()
				.Set(x => x.MailingAddress.CareOf = text)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.MailingAddress.ShouldNotBeNull();
			// ReSharper disable once PossibleNullReferenceException
			defendant.MailingAddress.CareOf.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Mailing_address_with_only_City_populated_should_not_be_saved()
		{
			const string text = "pokas";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewDefendantWithIncompleteMailingAddress()
				.Set(x => x.MailingAddress.City = text)
				.ValidationFailOnSave();
		}

		[Test][Retry(2)]
		public void Mailing_address_with_only_State_and_US_Country_populated_should_not_be_saved()
		{
			var state = State.Texas;
			var countryType = Country.UnitedStates;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewDefendantWithIncompleteMailingAddress()
				.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state)
                })
				.Set(x => x.MailingAddress.CountryType = countryType.Key)
				.ValidationFailOnSave();
		}

		[Test][Retry(2)]
		public void Mailing_address_with_address_populated_should_be_saved()
		{
			const string text = "pokas";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
                .Set(x=>x.HasMailingAddress = true)
				.Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
				{
					SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
                })
				.Set(x => x.MailingAddress.Street = text)
				.Set(x => x.MailingAddress.City = text)
				.Set(x => x.MailingAddress.State = new SemanticDropDownListModel
					{
						SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                })
				.Set(x => x.MailingAddress.City = text)
				.Set(x => x.MailingAddress.ZipCode = "78665")
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.MailingAddress.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			defendant.MailingAddress.Street.ShouldBeEqualTo(text);
		}

		[Test][Retry(2)]
		public void Mailing_address_with_only_ZipCode_populated_should_not_be_saved()
		{
			const string text = "78787";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewDefendantWithIncompleteMailingAddress()
				.Set(x => x.MailingAddress.ZipCode = text)
				.ValidationFailOnSave();
		}

		[Test][Retry(2)]
		public void Mailing_address_with_only_ZipPlus_populated_should_not_be_saved()
		{
			const string text = "1231";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewDefendantWithIncompleteMailingAddress()
				.Set(x => x.MailingAddress.ZipPlus = text)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.MailingAddress.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			defendant.MailingAddress.ZipPlus.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Populated_Mailing_Address_with_HasMailingAddress_set_to_false_should_be_saved()
		{
			const string text = "pokas";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.HasMailingAddress = false)
				.Set(x => x.MailingAddress.Street = text)
				.Set(x => x.MailingAddress.City = text)
				.Save();
		}

		[Test][Retry(2)]
		public void Service_address_with_only_Care_Of_populated_should_be_saved()
		{
			const string text = "pokas";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceAddress.CareOf = text)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceAddress.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			defendant.ServiceAddress.CareOf.ShouldBeEqualTo(text);
		}

		[Test][Retry(2)]
		public void Service_address_with_only_City_populated_should_be_saved()
		{
			const string text = "pokas";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceAddress.City = text)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceAddress.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			defendant.ServiceAddress.City.ShouldBeEqualTo(text);
		}

		[Test][Retry(2)]
		public void Service_address_with_only_County_populated_and_Country_US_should_be_saved()
		{
			const string text = "pokas";
			var country = Country.UnitedStates;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceAddress.CountyName = text)
				.Set(x => x.ServiceAddress.CountryType = country.Key)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceAddress.ShouldNotBeNull();
// ReSharper disable PossibleNullReferenceException
			defendant.ServiceAddress.County.ShouldBeEqualTo(text);
			defendant.ServiceAddress.CountryType.ShouldBeEqualTo(country);
// ReSharper restore PossibleNullReferenceException
		}

		[Test][Retry(2)]
		public void Service_address_with_only_County_populated_and_Country_non_US_should_not_save_the_County()
		{
			const string text = "pokas";
			var country = Country.Canada;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceAddress.CountyName = text)
				.Set(x => x.ServiceAddress.Country.SelectedValue = CountriesDropDownList.GetItem(country))
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceAddress.ShouldNotBeNull();
// ReSharper disable PossibleNullReferenceException
			defendant.ServiceAddress.County.ShouldBeNull();
			defendant.ServiceAddress.CountryType.ShouldBeEqualTo(country);
// ReSharper restore PossibleNullReferenceException
		}

		[Test][Retry(2)]
		public void Service_address_with_only_State_and_Country_populated_should_be_saved()
		{
			var state = State.Texas;
			var country = Country.UnitedStates;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceAddress.State = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state)
                })
				.Set(x =>x.ServiceAddress.CountryType = country.Key)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceAddress.ShouldNotBeNull();
// ReSharper disable PossibleNullReferenceException
			defendant.ServiceAddress.State.ShouldBeEqualTo(state);
			defendant.ServiceAddress.CountryType.ShouldBeEqualTo(country);
// ReSharper restore PossibleNullReferenceException
		}

		[Test][Retry(2)]
		public void Service_address_with_only_Street_populated_should_be_saved()
		{
			const string text = "pokas";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceAddress.Street = text)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceAddress.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			defendant.ServiceAddress.Street.ShouldBeEqualTo(text);
		}

		[Test][Retry(2)]
		public void Service_address_with_only_ZipCode_populated_should_be_saved()
		{
			const string text = "78787";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceAddress.ZipCode = text)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceAddress.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			defendant.ServiceAddress.ZipCode.ShouldBeEqualTo(text);
		}

		[Test][Retry(2)]
		public void Service_address_with_only_ZipPlus_populated_should_be_saved()
		{
			const string text = "1231";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.ServiceAddress.ZipPlus = text)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.ServiceAddress.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			defendant.ServiceAddress.ZipPlus.ShouldBeEqualTo(text);
		}

		[Test][Retry(2)]
		public void Should_be_able_to_save_Capacity_Personal_Liability()
		{
			var capacity = Capacity.PersonalLiability;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Capacity = new SemanticDropDownListModel
				{
					SelectedValue = GetCapacitiesDropDownList.GetItem(capacity)
				})
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.Capacity.ShouldBeEqualTo(capacity);
		}

		[Test][Retry(2)]
		public void Should_be_able_to_save_Comments()
		{
			const string comments = "opkasopkdpao";

			DefendantAngularModel defendantModel = null;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Save()
				.SaveComment(comments)
				.GetModel(m => defendantModel = m);

			var defendant = Repository.GetAll<Defendant>().Single();
			var comment = defendant.Case.CaseHistory.Single(x => x.ReferenceId == defendantModel.Id);
			comment.Details.ShouldBeEqualTo(comments);
			comment.Document.ShouldNotBeNull("Defendant comment should save DocumentType.None not null");
		}

		[Test][Retry(2)]
		public void Should_be_able_to_save_Defendant_Type_Individual()
		{
			var defendantType = SuitDefendantType.Individual;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(defendantType)
				})
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.DefendantType.ShouldBeEqualTo(defendantType);
		}

		[Test][Retry(2)]
		public void Should_be_able_to_save_Phone_Extension_without_Phone_Number()
		{
			const string extension = "4544";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Phone.Extension = extension)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
            Debug.Assert(!(defendant.Phone is null), "defendant.Phone should not be null");
            defendant.Phone.Extension.ShouldBeEqualTo(extension);
		}

		[Test][Retry(2)]
		public void Should_be_able_to_save_Phone_Number_with_Extension()
		{
			const string number = "512 555 1212";
			const string extension = "4544";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Phone.Number = number)
				.Set(x => x.Phone.Extension = extension)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
            Debug.Assert(!(defendant.Phone is null), "defendant.Phone should not be null");
            defendant.Phone.Number.ShouldBeEqualTo(number.Replace(" ", ""));
			defendant.Phone.Extension.ShouldBeEqualTo(extension);
		}

		[Test][Retry(2)]
		public void Should_be_able_to_save_Phone_Number_without_Extension()
		{
			const string number = "512 555 1212";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Phone.Number = number)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
            Debug.Assert(!(defendant.Phone is null), "defendant.Phone should not be null null");
            defendant.Phone.Number.ShouldBeEqualTo(number.Replace(" ", ""));
		}

		[Test][Retry(2)]
		public void Should_be_able_to_save_the_Additional_Defendant_Information()
		{
			const string info = "Bob";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Information = info)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.Information.ShouldBeEqualTo(info);
		}

		[Test][Retry(2)]
		public void Should_be_able_to_save_the_Alias()
		{
			const string alias = "Bob";

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
				.ReturnToCase()
				.NewDefendantWithoutMailingAddress()
				.Set(x => x.Alias = alias)
				.Save();

			var defendant = Repository.GetAll<Defendant>().Single();
			defendant.Alias.ShouldBeEqualTo(alias);
		}
	}
}