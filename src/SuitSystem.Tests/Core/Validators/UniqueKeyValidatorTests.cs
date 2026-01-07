using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service.Mediator;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using State = SuitSystem.Core.Common.Constants.State;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Tests.Core.Validators
{
	[UsedImplicitly]
	public class UniqueKeyValidatorTests
	{
		[TestFixture]
		[Ignore("manual")]
		public class When_asked_if_a_business_object_with_a_component_natural_key_already_exists_in_the_repository
		{
			private Defendant _businessObject;
			private Notification _notification;
			private IRepository _repository;
			private IUniqueKeyValidator _uniqueKeyValidator;
			private IUnitOfWork _unitOfWork;
			private IMediator _mediator;

			[SetUp]
			public void BeforeEachTest()
			{
				_repository = IoCUtility.GetInstance<IRepository>();
				_mediator = IoCUtility.GetInstance<IMediator>();
				_uniqueKeyValidator = IoCUtility.GetInstance<IUniqueKeyValidator>();
				_unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
			}

			[Test][Retry(2)]
			[Ignore("manual")]
			public void Given_a_business_object_with_a_component_natural_key()
			{
				Test.Given(_uniqueKeyValidator)
				    .When(lookup_is_called)
				    .With(a_business_object_that_has_a_component_natural_key)
				    .Should(return_an_invalid_notification)
				    .Verify();
			}

			private static void CopyKeyValues(IEnumerable<PropertyInfo> naturalKeys, DomainEntity source, DomainEntity destination)
			{
				foreach (var naturalKey in naturalKeys)
				{
					var value = naturalKey.GetValue(source, null);
					naturalKey.SetValue(destination, value, null);
				}
			}

			private Defendant GetOrCreateDefendant()
			{
				var defendant = _repository.GetAll<Defendant>().FirstOrDefault();
				if (defendant is null)
				{
					defendant = new Defendant
						            {
							            ServiceAddress = new AddressWithCountryAndCounty
								                             {
									                             Street = "700 Jeffrey Way",
									                             City = "Round Rock",
									                             State = State.Texas,
									                             ZipCode = "78665"
								                             }
						            };
					_mediator.SaveToSqlServer(defendant);
					_unitOfWork.Commit();
				}
				return defendant;
			}

			private void a_business_object_that_has_a_component_natural_key()
			{
				_businessObject = new Defendant();
				var naturalKeys = _businessObject.GetNaturalKeys().ToList();

				var userTypeNaturalKeys = naturalKeys.Where(x => Reflection.IsUserType(x.PropertyType));

				var hasOnlyComponentNaturalKeys = userTypeNaturalKeys.Any(x => typeof(Component).IsAssignableFrom(x.PropertyType));

				hasOnlyComponentNaturalKeys.ShouldBeTrue("If this breaks you need to find a different business object that has only component natural keys (non-user-type natural keys are ignored) and is stored in the database");

				var defendant = GetOrCreateDefendant();
				CopyKeyValues(naturalKeys, defendant, _businessObject);
			}

			private void lookup_is_called()
			{
				_notification = _uniqueKeyValidator.VerifyIsUnique(_businessObject);
			}

			private void return_an_invalid_notification()
			{
				_notification.IsValid.ShouldBeFalse(_notification.ToString());
			}
		}

		[TestFixture]
		[Ignore("manual")]
		public class When_asked_if_a_business_object_with_named_constant_natural_key_already_exists_in_the_repository
		{
			private CaseFee _businessObject;
			private Notification _notification;
			private IRepository _repository;
			private IUniqueKeyValidator _uniqueKeyValidator;
			private IUnitOfWork _unitOfWork;
			private IMediator _mediator;

			[SetUp]
			public void BeforeEachTest()
			{
				_repository = IoCUtility.GetInstance<IRepository>();
				_uniqueKeyValidator = IoCUtility.GetInstance<IUniqueKeyValidator>();
				_unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
				_mediator = IoCUtility.GetInstance<IMediator>();
			}

			[Test][Retry(2)]
			public void Given_a_business_object_with_a_named_constant_natural_key()
			{
				Test.Given(_uniqueKeyValidator)
				    .When(lookup_is_called)
				    .With(a_business_object_that_has_a_named_constant_natural_key)
				    .Should(return_an_invalid_notification)
				    .Verify();
			}

			private static void CopyKeyValues(IEnumerable<PropertyInfo> naturalKeys, DomainEntity source, DomainEntity destination)
			{
				foreach (var naturalKey in naturalKeys)
				{
					var value = naturalKey.GetValue(source, null);
					naturalKey.SetValue(destination, value, null);
				}
			}

			private Case GetOrCreateCase()
			{
				var @case = _repository.GetAll<Case>().FirstOrDefault();
				if (@case is null)
				{
					@case = new Case
						        {
							        LegalAssistant = _mediator.Send(new GetAllLegalAssistantsResolveAliases.Request()).Result.First()
						        };
					var alert = _mediator.SaveToSqlServer(@case);
					alert.IsSuccess().ShouldBeTrue(alert.Text);
					_unitOfWork.Commit();
				}
				return @case;
			}

			private CaseFee GetOrCreateCaseFee()
			{
				var caseFee = _repository.GetAll<CaseFee>().FirstOrDefault();
				if (caseFee is null)
				{
					var @case = GetOrCreateCase();
					caseFee = new CaseFee
						          {
							          Case = @case,
							          Type = SuitCaseFeeType.TitleResearchFee
						          };
					_mediator.SaveToSqlServer(caseFee);
					_unitOfWork.Commit();
				}
				return caseFee;
			}

			private void a_business_object_that_has_a_named_constant_natural_key()
			{
				_businessObject = new CaseFee();
				var naturalKeys = _businessObject.GetNaturalKeys().ToList();

				var userTypeNaturalKeys = naturalKeys.Where(x => Reflection.IsUserType(x.PropertyType));

				var hasNamedConstantNaturalKeys = userTypeNaturalKeys.Any(x => typeof(NamedConstant).IsAssignableFrom(x.PropertyType));

				hasNamedConstantNaturalKeys.ShouldBeTrue("If this breaks you need to find a different business object that has named constant type natural keys and is stored in the database");

				var caseFee = GetOrCreateCaseFee();
				CopyKeyValues(naturalKeys, caseFee, _businessObject);
			}

			private void lookup_is_called()
			{
				_notification = _uniqueKeyValidator.VerifyIsUnique(_businessObject);
			}

			private void return_an_invalid_notification()
			{
				_notification.IsValid.ShouldBeFalse(_notification.ToString());
			}
		}

		[TestFixture]
		[Ignore("manual")]
		public class When_asked_if_a_business_object_with_only_non_user_type_natural_key_already_exists_in_the_repository
		{
			private Jurisdiction _businessObject;
			private Notification _notification;
			private IMediator _mediator;
			private ISaveService _saveService;
			private IUniqueKeyValidator _uniqueKeyValidator;
			private IUnitOfWork _unitOfWork;

			[SetUp]
			public void BeforeEachTest()
			{
				_mediator = IoCUtility.GetInstance<IMediator>();
				_saveService = IoCUtility.GetInstance<ISaveService>();
				_uniqueKeyValidator = IoCUtility.GetInstance<IUniqueKeyValidator>();
				_unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
			}

			[Test][Retry(2)]
			public void Given_a_business_object_with_only_non_user_type_natural_keys()
			{
				Test.Given(_uniqueKeyValidator)
				    .When(lookup_is_called)
				    .With(a_business_object_that_has_only_non_user_type_natural_keys)
				    .Should(return_an_invalid_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_business_object_with_only_non_user_type_natural_keys_that_are_null()
			{
				Test.Given(_uniqueKeyValidator)
				    .When(lookup_is_called)
				    .With(a_business_object_that_has_only_non_user_type_natural_keys_that_are_null)
				    .Should(return_an_invalid_notification)
				    .Verify();
			}

			private static void CopyKeyValues(IEnumerable<PropertyInfo> naturalKeys, DomainEntity source, DomainEntity destination)
			{
				foreach (var naturalKey in naturalKeys)
				{
					var value = naturalKey.GetValue(source, null);
					naturalKey.SetValue(destination, value, null);
				}
			}

			private Jurisdiction GetOrCreateJurisdiction(string jurisdictionCode)
			{
				var jurisdiction = _mediator.GetAllJurisdictions().FirstOrDefault();

				if (jurisdiction is null)
				{
					jurisdiction = new Jurisdiction
						               {
							               JurisdictionCode = jurisdictionCode,
                                           ContractLongName = jurisdictionCode + " long name"
						               };
					_saveService.Save(jurisdiction);
					_unitOfWork.Commit();
				}
				return jurisdiction;
			}

			private void SetUpJurisdictionForTest(string jurisdictionCode)
			{
				_businessObject = new Jurisdiction();
				var naturalKeys = _businessObject.GetNaturalKeys().ToList();

				var hasOnlyNonUserTypeNaturalKeys = !naturalKeys.Any(x => Reflection.IsUserType(x.PropertyType));

				hasOnlyNonUserTypeNaturalKeys.ShouldBeTrue("If this breaks you need to find a different business object that has only one non-user-type natural key and is stored in the database");

				var jurisdiction = GetOrCreateJurisdiction(jurisdictionCode);
				CopyKeyValues(naturalKeys, jurisdiction, _businessObject);
			}

			private void a_business_object_that_has_only_non_user_type_natural_keys()
			{
				SetUpJurisdictionForTest("Test");
			}

			private void a_business_object_that_has_only_non_user_type_natural_keys_that_are_null()
			{
				SetUpJurisdictionForTest(null);
			}

			private void lookup_is_called()
			{
				_notification = _uniqueKeyValidator.VerifyIsUnique(_businessObject);
			}

			private void return_an_invalid_notification()
			{
				_notification.IsValid.ShouldBeFalse(_notification.ToString());
			}
		}

		[TestFixture]
		[Ignore("manual")]
		public class When_asked_if_a_business_object_with_reference_type_natural_key_already_exists_in_the_repository
		{
			private Subjurisdiction _businessObject;
			private Notification _notification;
			private ISaveService _saveService;
			private IUniqueKeyValidator _uniqueKeyValidator;
			private IUnitOfWork _unitOfWork;
			private IMediator _mediator;

			[SetUp]
			public void BeforeEachTest()
			{
				_saveService = IoCUtility.GetInstance<ISaveService>();
				_uniqueKeyValidator = IoCUtility.GetInstance<IUniqueKeyValidator>();
				_unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
				_mediator = IoCUtility.GetInstance<IMediator>();
			}

			[Test][Retry(2)]
			public void Given_a_business_object_with_a_reference_type_natural_key()
			{
				Test.Given(_uniqueKeyValidator)
				    .When(lookup_is_called)
				    .With(a_business_object_that_has_a_reference_type_natural_key)
				    .Should(return_an_invalid_notification)
				    .Verify();
			}

			private static void CopyKeyValues(IEnumerable<PropertyInfo> naturalKeys, DomainEntity source, DomainEntity destination)
			{
				foreach (var naturalKey in naturalKeys)
				{
					var value = naturalKey.GetValue(source, null);
					naturalKey.SetValue(destination, value, null);
				}
			}

			private Jurisdiction GetOrCreateJurisdiction(string jurisdictionCode)
			{
				var jurisdiction = _mediator.GetAllJurisdictions().FirstOrDefault();

				if (jurisdiction is null)
				{
					jurisdiction = new Jurisdiction
						               {
							               JurisdictionCode = jurisdictionCode
						               };
					_saveService.Save(jurisdiction);
					_unitOfWork.Commit();
				}
				return jurisdiction;
			}

			private Subjurisdiction GetOrCreateSubjurisdiction()
			{
				var subjurisdiction = _mediator.GetAllSubjurisdictions().FirstOrDefault();
				if (subjurisdiction is null)
				{
					var jurisdiction = GetOrCreateJurisdiction("Test");
					subjurisdiction = new Subjurisdiction
						                  {
							                  SubjurisdictionCode = "Test",
							                  Jurisdiction = jurisdiction
						                  };
					_saveService.Save(subjurisdiction);
					_unitOfWork.Commit();
				}
				return subjurisdiction;
			}

			private void a_business_object_that_has_a_reference_type_natural_key()
			{
				_businessObject = new Subjurisdiction();
				var naturalKeys = _businessObject.GetNaturalKeys().ToList();

				var userTypeNaturalKeys = naturalKeys.Where(x => Reflection.IsUserType(x.PropertyType));

				var hasOnlyReferenceNaturalKeys = userTypeNaturalKeys.All(x => typeof(DomainEntity).IsAssignableFrom(x.PropertyType));

				hasOnlyReferenceNaturalKeys.ShouldBeTrue("If this breaks you need to find a different business object that has only reference type natural keys (non-user-type natural keys are ignored) and is stored in the database");

				var subjurisdiction = GetOrCreateSubjurisdiction();
				CopyKeyValues(naturalKeys, subjurisdiction, _businessObject);
			}

			private void lookup_is_called()
			{
				_notification = _uniqueKeyValidator.VerifyIsUnique(_businessObject);
			}

			private void return_an_invalid_notification()
			{
				_notification.IsValid.ShouldBeFalse(_notification.ToString());
			}
		}
	}
}