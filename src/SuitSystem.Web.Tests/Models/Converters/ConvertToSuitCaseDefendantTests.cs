using System.Diagnostics;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToSuitCaseDefendantTests
	{
		[TestFixture]
		public class When_a_defendant_is_saved : SubcutaneousIntegrationTestBase
		{
			private Defendant _defendant;
			private CreateSuitCaseDefendantAngular.Request _defendantModel;
			private PopulateSuitCaseDefendant _converter;
            private Case _case;
            private const string GivenName = "John";
			private const string MiddleName = "James";
			private const string SurName = "Doe";

			protected override void Before_Each_Test()
			{
                base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<PopulateSuitCaseDefendant>();
                _case = new Case();
                var repository = IoCUtility.GetInstance<IRepository>();
                repository.Save(_case);
                _defendantModel = new CreateSuitCaseDefendantAngular.Request
                {
                    Name = "Bob",
                    Capacity =
                    {
                        SelectedValue = new SelectedValueWithKey
                        {
                            Key = Capacity.Lienholder.Key
                        }
                    },
                    ServiceType =
                    {
                        SelectedValue = new SelectedValueWithKey
                        {
                            Key = ServiceType.PersonalService.Key
                        }
                    },
                    CaseId = _case.Id.ToString()
                };
            }

            private void when_asked_to_convert_the_defendant()
            {
                _defendant = new Defendant();
				var alert = _converter.Populate(_defendantModel, _defendant, _case);
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }
			}

			private void with_defendant_type_individual()
			{
				_defendantModel.DefendantType.SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Individual);

				_defendantModel.GivenName = GivenName;
				_defendantModel.MiddleName = MiddleName;
				_defendantModel.Surname = SurName;

				_defendantModel.ServiceParty = "Service Party";
				_defendantModel.ServicePartyType = new SemanticDropDownListModel
				{
					SelectedValue = GetServicePartyTypesDropDownList.GetItem(ServicePartyType.Attorney)
				};
			}

			private void with_defendant_type_federal()
			{
				_defendantModel.DefendantType.SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.FederalGovernment);

				_defendantModel.ServiceParty = "Service Party";
				_defendantModel.ServicePartyType = new SemanticDropDownListModel
				{
					SelectedValue = GetServicePartyTypesDropDownList.GetItem(ServicePartyType.BranchManager)
				};
			}

			private void with_defendant_type_corporation()
			{
				_defendantModel.DefendantType.SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Corporation);

				_defendantModel.ServiceParty = "Service Party";
				_defendantModel.ServicePartyType = new SemanticDropDownListModel
				{
					SelectedValue = GetServicePartyTypesDropDownList.GetItem(ServicePartyType.Attorney)
				};
				_defendantModel.BusinessStatus = new SemanticDropDownListModel
                {
					SelectedValue = GetBusinessStatusesDropDownList.GetItem(BusinessStatus.Active)
				};
				_defendantModel.BusinessIncorporationState = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
				};
			}

			private void with_capacity_lienholder()
			{
				_defendantModel.DefendantType.SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Individual);
				_defendantModel.Capacity.SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder);

				_defendantModel.LienReference = "Lien Reference";
			}

			private void with_capacity_non_lienholder()
			{
				_defendantModel.DefendantType.SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Individual);
				_defendantModel.Capacity.SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.PersonalLiability);

				_defendantModel.LienReference = "Lien Reference";
			}

			private void with_secretary_of_state_service_type()
			{
				_defendantModel.DefendantType.SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Individual);
				_defendantModel.ServiceType.SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.SecretaryOfState);
                Debug.Assert(!(_defendantModel.SecretaryOfStateType is null));
                _defendantModel.SecretaryOfStateType.SelectedValue = GetSecretaryOfStateTypesDropDownList.GetItem(SecretaryOfStateType.OosIndividual);
			}

			private void with_non_secretary_of_state_service_type()
			{
				_defendantModel.DefendantType.SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Individual);
				_defendantModel.ServiceType.SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.PersonalService);
                Debug.Assert(!(_defendantModel.SecretaryOfStateType is null));
                _defendantModel.SecretaryOfStateType.SelectedValue = GetSecretaryOfStateTypesDropDownList.GetItem(SecretaryOfStateType.OosIndividual);
			}

			private void should_populate_name_fields()
			{
				_defendant.GivenName.ShouldBeEqualTo(GivenName);
				_defendant.MiddleName.ShouldBeEqualTo(MiddleName);
				_defendant.Surname.ShouldBeEqualTo(SurName);
			}

			private void should_set_service_party_fields_to_null()
			{
				_defendant.ServiceParty.ShouldBeNull();
				_defendant.ServicePartyType.ShouldBeEqualTo(ServicePartyType.None);
			}

			private void should_set_service_party_fields_to_non_null()
			{
				_defendant.ServiceParty.ShouldBeEqualTo(_defendantModel.ServiceParty);
                Debug.Assert(!(_defendant.ServicePartyType is null));
                Debug.Assert(!(_defendantModel.ServicePartyType is null));
                _defendant.ServicePartyType.Key.ShouldBeEqualTo(_defendantModel.ServicePartyType.SelectedValue?.Key);
			}

			private void should_set_lien_reference_fields_to_non_null()
			{
				_defendant.LienReference.ShouldBeEqualTo(_defendantModel.LienReference);
			}

			private void should_set_lien_reference_fields_to_null()
			{
				_defendant.LienReference.ShouldBeNull();
			}

			private void should_set_secretary_of_state_field_to_null()
			{
				_defendant.SecretaryOfStateType.ShouldBeNull();
			}

			private void should_set_corporate_information_fields_to_non_null()
			{
                // ReSharper disable once PossibleNullReferenceException
                _defendant.BusinessStatus?.Key.ShouldBeEqualTo(_defendantModel.BusinessStatus.SelectedValue?.Key);
                // ReSharper disable once PossibleNullReferenceException
                _defendant.BusinessState.Key.ShouldBeEqualTo(State.GetFor(_defendantModel.BusinessIncorporationState?.SelectedValue?.Key).Key);
			}

			private void should_set_secretary_of_state_field_to_non_null()
			{
                // ReSharper disable once PossibleNullReferenceException
                _defendant.SecretaryOfStateType?.Key.ShouldBeEqualTo(_defendantModel.SecretaryOfStateType.SelectedValue?.Key);
			}

			[Test][Retry(2)]
			public void Given_a_defendant_of_type_corporation_is_saved_set_corporate_information_fields_to_non_null()
			{
				Test.Verify(
					with_defendant_type_corporation,
					when_asked_to_convert_the_defendant,
					should_set_corporate_information_fields_to_non_null
				);
			}

			[Test][Retry(2)]
			public void Given_a_defendant_of_type_corporation_is_saved_set_service_party_fields_to_non_null()
			{
				Test.Verify(
					with_defendant_type_corporation,
					when_asked_to_convert_the_defendant,
					should_set_service_party_fields_to_non_null
				);
			}

			[Test][Retry(2)]
			public void Given_a_defendant_of_type_federal_is_saved_set_service_party_fields_to_null()
			{
				Test.Verify(
					with_defendant_type_federal,
					when_asked_to_convert_the_defendant,
					should_set_service_party_fields_to_null
				);
			}

			[Test][Retry(2)]
			public void Given_a_defendant_of_type_individual_is_saved_set_service_party_fields_to_null()
			{
				Test.Verify(
					with_defendant_type_individual,
					when_asked_to_convert_the_defendant,
					should_set_service_party_fields_to_null
				);
			}

			[Test][Retry(2)]
			public void Given_a_defendant_of_type_individual_is_saved_should_populate_name_fields()
			{
				Test.Verify(
					with_defendant_type_individual,
					when_asked_to_convert_the_defendant,
					should_populate_name_fields
				);
			}

			[Test][Retry(2)]
			public void Given_a_lienholder_capacity_is_saved_set_lienholder_reference_fields_to_non_null()
			{
				Test.Verify(
					with_capacity_lienholder,
					when_asked_to_convert_the_defendant,
					should_set_lien_reference_fields_to_non_null
				);
			}

			[Test][Retry(2)]
			public void Given_a_non_lienholder_capacity_is_saved_set_lienholder_reference_fields_to_null()
			{
				Test.Verify(
					with_capacity_non_lienholder,
					when_asked_to_convert_the_defendant,
					should_set_lien_reference_fields_to_null
				);
			}

			[Test][Retry(2)]
			public void Given_a_non_secretary_of_state_service_type_is_saved_set_secretary_of_state_field_to_null()
			{
				Test.Verify(
					with_secretary_of_state_service_type,
					when_asked_to_convert_the_defendant,
					should_set_secretary_of_state_field_to_non_null
				);
			}

			[Test][Retry(2)]
			public void Given_a_secretary_of_state_service_type_is_saved_set_secretary_of_state_field_to_non_null()
			{
				Test.Verify(
					with_non_secretary_of_state_service_type,
					when_asked_to_convert_the_defendant,
					should_set_secretary_of_state_field_to_null
				);
			}
		}


		[TestFixture]
		public class When_asked_to_convert_to_defendant : SubcutaneousIntegrationTestBase
		{
			private PopulateSuitCaseDefendant _converter;
			private UpdateSuitCaseDefendantAngular.Request _defendantModel;
			private Defendant _repositoryResult;
			private Defendant _result;
            private Case _case;

            protected override void Before_Each_Test()
			{
				_converter = IoCUtility.GetInstance<PopulateSuitCaseDefendant>();
                _case = new Case();
                var repository = IoCUtility.GetInstance<IRepository>();
                repository.Save(_case);
                _defendantModel = new UpdateSuitCaseDefendantAngular.Request
                {
					Name = "John Doe",
					DefendantType = new SemanticDropDownListModel
					{
						SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(SuitDefendantType.Individual)
                    },
				};
                _result = new Defendant
                {
                    Case = _case,
                    DisplayOrderNumber = 2
                };
            }

			private void when_asked_to_map_defendant_model_to_defendant()
			{
				_converter.Populate(_defendantModel, _result, _case);
			}

			private void should_return_defendant_without_changing_display_order_number()
			{
				_result.DisplayOrderNumber.ShouldBeEqualTo(_repositoryResult.DisplayOrderNumber);
			}

			private void with_an_id_that_exists_in_the_repository()
			{
                _repositoryResult = new Defendant
				{
                    Case = _case,
					Name = "John Moe",
					DefendantType = SuitDefendantType.Individual,
				};
				Repository.Save(_repositoryResult);
                _repositoryResult.DisplayOrderNumber = 2;
				_defendantModel.Id = _repositoryResult.Id.ToString();
			}

			[Test][Retry(2)]
			public void Given_an_existing_defendant_model__should_convert_to_defendant_without_changing_display_order_number()
			{
				Test.Verify(
					with_an_id_that_exists_in_the_repository,
					when_asked_to_map_defendant_model_to_defendant,
					should_return_defendant_without_changing_display_order_number
				);
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_business_status
		{
			[SetUp]
			public void BeforeEachTest()
			{
				_defendantModel = new CreateSuitCaseDefendantAngular.Request();
			}

			private BusinessStatus _businessStatus;
			private CreateSuitCaseDefendantAngular.Request _defendantModel;
			private BusinessStatus _result;

			private void should_return_the_business_status()
			{
				_result.ShouldBeSameInstanceAs(_businessStatus);
			}

			private void when_asked_to_get_the_business_status()
			{
				_result = PopulateSuitCaseDefendant.GetBusinessStatus(_defendantModel);
			}

			private void with_a_business_status_key()
			{
				_businessStatus = BusinessStatus.InActive;
				_defendantModel.BusinessStatus = new SemanticDropDownListModel
				{
					SelectedValue = GetBusinessStatusesDropDownList.GetItem(_businessStatus)
				};
			}

			[Test][Retry(2)]
			public void Given_a_business_status_key__should_return_the_BusinessStatus_for_that_key()
			{
				Test.Verify(
					with_a_business_status_key,
					when_asked_to_get_the_business_status,
					should_return_the_business_status
				);
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_capacity
		{
			[SetUp]
			public void BeforeEachTest()
			{
				_defendantModel = new CreateSuitCaseDefendantAngular.Request();
			}

			private Capacity _capacity;
			private CreateSuitCaseDefendantAngular.Request _defendantModel;
			private Capacity _result;

			private void should_return_the_capacity()
			{
				_result.ShouldBeSameInstanceAs(_capacity);
			}

			private void when_asked_to_get_the_capacity()
			{
				_result = PopulateSuitCaseDefendant.GetCapacity(_defendantModel);
			}

			private void with_a_capacity_key()
			{
				_capacity = Capacity.PersonalLiability;
				_defendantModel.Capacity = new SemanticDropDownListModel
                {
					SelectedValue = GetCapacitiesDropDownList.GetItem(_capacity)
				};
			}

			[Test][Retry(2)]
			public void Given_a_capacity_key__should_return_the_Capacity_for_that_key()
			{
				Test.Verify(
					with_a_capacity_key,
					when_asked_to_get_the_capacity,
					should_return_the_capacity
				);
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_defendant_type
		{
			[SetUp]
			public void BeforeEachTest()
			{
				_defendantModel = new CreateSuitCaseDefendantAngular.Request();
			}

			private CreateSuitCaseDefendantAngular.Request _defendantModel;
			private SuitDefendantType _defendantType;
			private SuitDefendantType _result;

			private void should_return_the_defendant_type()
			{
				_result.ShouldBeSameInstanceAs(_defendantType);
			}

			private void when_asked_to_get_the_defendant_type()
			{
				_result = PopulateSuitCaseDefendant.GetDefendantType(_defendantModel);
			}

			private void with_a_defendant_type_key()
			{
				_defendantType = SuitDefendantType.Partnership;
				_defendantModel.DefendantType = new SemanticDropDownListModel
				{
					SelectedValue = GetSuitDefendantTypesDropDownList.GetItem(_defendantType)
				};
			}

			[Test][Retry(2)]
			public void Given_a_defendant_type_key__should_return_the_DefendantType_for_that_key()
			{
				Test.Verify(
					with_a_defendant_type_key,
					when_asked_to_get_the_defendant_type,
					should_return_the_defendant_type
				);
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_secretary_of_state_type
		{
			[SetUp]
			public void BeforeEachTest()
			{
				_defendantModel = new CreateSuitCaseDefendantAngular.Request();
			}

			private CreateSuitCaseDefendantAngular.Request _defendantModel;
			private SecretaryOfStateType _result;
			private SecretaryOfStateType _secretaryOfStateType;

			private void should_return_the_secretary_of_state_type()
			{
				_result.ShouldBeSameInstanceAs(_secretaryOfStateType);
			}

			private void when_asked_to_get_the_secretary_of_state_type()
			{
				_result = PopulateSuitCaseDefendant.GetSecretaryOfStateType(_defendantModel);
			}

			private void with_a_secretary_of_state_type_key()
			{
				_secretaryOfStateType = SecretaryOfStateType.GetAll().First();
				_defendantModel.SecretaryOfStateType = new SemanticDropDownListModel
				{
					SelectedValue = GetSecretaryOfStateTypesDropDownList.GetItem(_secretaryOfStateType)
				};
			}

			[Test][Retry(2)]
			public void Given_a_secretary_of_state_type_key__should_return_the_SecretaryOfStateType_for_that_key()
			{
				Test.Verify(
					with_a_secretary_of_state_type_key,
					when_asked_to_get_the_secretary_of_state_type,
					should_return_the_secretary_of_state_type
				);
			}
		}

		[UsedImplicitly]
		public class When_asked_to_get_the_service_address
		{
			[TestFixture]
			public class Given_a_defendant_type_that_is_FederalGovernment_but_no_associated_us_attorney_exists : SubcutaneousIntegrationTestBase
			{
				protected override void Before_Each_Test()
				{
					base.Before_Each_Test();
					_converter = IoCUtility.GetInstance<PopulateSuitCaseDefendant>();
					_defendantModel = new CreateSuitCaseDefendantAngular.Request();
				}

				private PopulateSuitCaseDefendant _converter;
				private CreateSuitCaseDefendantAngular.Request _defendantModel;
				private SuitDefendantType _defendantType;
				private AddressWithCountryAndCounty _result;

				private void should_return_the_converted_service_address()
				{
					_result.ShouldNotBeNull();
				}

				private void when_asked_to_get_the_service_address()
				{
					_result = _converter.ConvertServiceAddress(_defendantModel, _defendantType, new Case());
				}

				private void with_a_FederalGovernment_defendant_type()
				{
					_defendantType = SuitDefendantType.FederalGovernment;
				}

				private void with_a_null_service_address()
				{
					_defendantModel.ServiceAddress = null;
				}

				[Test][Retry(2)]
				public void Given_a_null_service_address__should_return_the_converted_service_address()
				{
					Test.Verify(
						with_a_null_service_address,
						with_a_FederalGovernment_defendant_type,
						when_asked_to_get_the_service_address,
						should_return_the_converted_service_address
					);
				}
			}

			[TestFixture]
			public class Given_a_defendant_type_that_is_not_FederalGovernment : SubcutaneousIntegrationTestBase
			{
				protected override void Before_Each_Test()
				{
					base.Before_Each_Test();
					_serviceAddress = new AddressRequestModel
					{
						Street = "123 Main St."
					};
					_convertedServiceAddress = new AddressWithCountryAndCounty
					{
						Street = "123 Main St."
					};

					_converter = IoCUtility.GetInstance<PopulateSuitCaseDefendant>();
					_defendantModel = new CreateSuitCaseDefendantAngular.Request();
				}

				private AddressWithCountryAndCounty _convertedServiceAddress;
				private PopulateSuitCaseDefendant _converter;
				private CreateSuitCaseDefendantAngular.Request _defendantModel;
				private SuitDefendantType _defendantType;
				private AddressWithCountryAndCounty _result;
				private AddressRequestModel _serviceAddress;

				private void should_return_the_converted_service_address()
				{
					_result.ShouldBeEqualTo(_convertedServiceAddress);
				}

				private void when_asked_to_get_the_service_address()
				{
					_result = _converter.ConvertServiceAddress(_defendantModel, _defendantType, null);
				}

				private void with_a_non_FederalGovernment_defendant_type()
				{
					_defendantType = SuitDefendantType.Bank;
				}

				private void with_a_service_address()
				{
					_defendantModel.ServiceAddress = _serviceAddress;
				}

				[Test][Retry(2)]
				public void Given_a_service_address__should_return_the_converted_service_address()
				{
					Test.Verify(
						with_a_service_address,
						with_a_non_FederalGovernment_defendant_type,
						when_asked_to_get_the_service_address,
						should_return_the_converted_service_address
					);
				}
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_service_party_type : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_defendant_with_null_service_party_type__should_return_None()
			{
				var model = new CreateSuitCaseDefendantAngular.Request
                {
					ServicePartyType = new SemanticDropDownListModel()
				};
				var result = PopulateSuitCaseDefendant.GetServicePartyType(model);
				result.ShouldBeEqualTo(ServicePartyType.None);
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_service_type
		{
			[SetUp]
			public void BeforeEachTest()
			{
				_defendantModel = new CreateSuitCaseDefendantAngular.Request();
			}

			private CreateSuitCaseDefendantAngular.Request _defendantModel;
			private ServiceType _result;
			private ServiceType _serviceType;

			private void should_return_the_service_type()
			{
				_result.ShouldBeSameInstanceAs(_serviceType);
			}

			private void when_asked_to_get_the_service_type()
			{
				_result = PopulateSuitCaseDefendant.GetServiceType(_defendantModel);
			}

			private void with_a_service_type_key()
			{
				_serviceType = ServiceType.PersonalService;
				_defendantModel.ServiceType = new SemanticDropDownListModel
				{
					SelectedValue = GetServiceTypesDropDownList.GetItem(_serviceType)
				};
			}

			[Test][Retry(2)]
			public void Given_a_service_type_key__should_return_the_ServiceType_for_that_key()
			{
				Test.Verify(
					with_a_service_type_key,
					when_asked_to_get_the_service_type,
					should_return_the_service_type
				);
			}
		}
	}
}