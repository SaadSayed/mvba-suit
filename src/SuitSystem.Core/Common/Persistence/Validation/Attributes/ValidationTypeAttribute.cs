using System;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Common.Persistence.Validation.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
	public sealed class ValidationTypeAttribute : Attribute
	{
		public ValidationTypeAttribute(FieldValidationType fieldValidationType)
        {
            // ReSharper disable once PossibleNullReferenceException
            ValidationType = PropertyValueValidatorType.GetFor(fieldValidationType).ValidatorTypeKey;
        }

        public ValidationTypeAttribute(Type type)
        {
            if (typeof(NamedConstant).IsAssignableFrom(type))
            {
                ValidationType = PropertyValueValidatorType.NamedConstant.ValidatorTypeKey;
                TypeAssemblyQualifiedName = type.AssemblyQualifiedName;
            }
            else if (typeof(DomainEntity).IsAssignableFrom(type))
            {
                ValidationType = PropertyValueValidatorType.GetFor(FieldValidationType.DomainTypeId).ValidatorTypeKey;
                TypeAssemblyQualifiedName = type.AssemblyQualifiedName;
            }
            else
            {
                throw new ArgumentException("Don't know how to setup " + nameof(ValidationFieldLabelAttribute) + " for type " + type.AssemblyQualifiedName);
            }
        }

        public ValidationTypeAttribute(Type type, FieldValidationType domainEntityFieldValidationType = FieldValidationType.DomainTypeId)
        {
            if (typeof(NamedConstant).IsAssignableFrom(type))
            {
                ValidationType = PropertyValueValidatorType.NamedConstant.ValidatorTypeKey;
                TypeAssemblyQualifiedName = type.AssemblyQualifiedName;
            }
            else if (typeof(DomainEntity).IsAssignableFrom(type))
            {
                if (domainEntityFieldValidationType != FieldValidationType.DomainTypeId)
                {
#if DEBUG
                    if (EnvironmentExtensions.IsProgrammerBox())
                    {
                        if (domainEntityFieldValidationType != FieldValidationType.DomainTypeKey && domainEntityFieldValidationType != FieldValidationType.DomainTypeIdOrKey)
                        {
                            throw new ArgumentOutOfRangeException(nameof(domainEntityFieldValidationType), "Can only be DomainTypeKey or DomainTypeId or DomainTypeIdOrKey");
                        }
                    }
#endif

                    if (!typeof(IHaveKey).IsAssignableFrom(type))
                    {
                        // can't possibly be a semantic Key
#if DEBUG
                        if (EnvironmentExtensions.IsProgrammerBox())
                        {
                            if (domainEntityFieldValidationType != FieldValidationType.DomainTypeKey)
                            {
                                if (type != typeof(Case)) // Case doesn't implement IHaveKey, but can be looked up by control number and cause number
                                {
                                    throw new ArgumentOutOfRangeException(nameof(domainEntityFieldValidationType), "Can only be DomainTypeId");
                                }
                            }
                        }
#endif
                    }
                }
                ValidationType = PropertyValueValidatorType.GetFor(domainEntityFieldValidationType).ValidatorTypeKey;
                TypeAssemblyQualifiedName = type.AssemblyQualifiedName;
            }
            else
            {
                throw new ArgumentException("Don't know how to setup " + nameof(ValidationFieldLabelAttribute) + " for type " + type.AssemblyQualifiedName);
            }
        }


		public string ValidationType { get; }
        public string TypeAssemblyQualifiedName { get;  }
    }


    // ReSharper disable once ClassNeverInstantiated.Global
    public enum FieldValidationType // used by PropertyValueValidatorType
    {
        CommonClaimsAgent,
        Date,
        Digits,
        DollarAmount,
        DomainTypeId,
        DomainTypeIdOrKey,
        DomainTypeKey,
        Email,
        EnterprisePropertyAccount,
        Month,
        NamedConstant,
        None,
        NonNegativeDollarAmount,
        NonNegativeRate,
        OneBasedIntegerRange,
        Time,
        Url,
        WorkOrder,
        Year,
        ZeroBasedIntegerRange,
    }
}