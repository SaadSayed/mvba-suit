using System;
using System.Collections.Generic;
using System.Linq;

using MvbaCore.Interfaces;

namespace SuitSystem.Core.Common.Persistence.Validation.Validators
{
	public class DomainValidatorFactory
	{
		private static readonly List<DomainValidator> Validators = new List<DomainValidator>
		                                                           {
			                                                           new DomainValidator(m => m.ReturnType == typeof(int), () => new InRangePropertyValueValidator()),
			                                                           new DomainValidator(m => m.ReturnType == typeof(string), () => new MinLengthPropertyValueValidator()),
			                                                           new DomainValidator(m => m.ReturnType == typeof(string), () => new MaxLengthPropertyValueValidator()),
			                                                           new DomainValidator(m => !m.ReturnType.IsValueType || m.ReturnType.IsGenericType, () => new NotNullPropertyValueValidator())
		                                                           };

		public static IEnumerable<IPropertyValueValidator> GetFor(IPropertyMetaData metaData)
		{
			return Validators.Where(validator => validator.ValidatorApplies(metaData)).Select(validator => validator.CreateValidator());
		}

		private class DomainValidator
		{
			public readonly Func<IPropertyValueValidator> CreateValidator;
			public readonly Func<IPropertyMetaData, bool> ValidatorApplies;

			public DomainValidator(Func<IPropertyMetaData, bool> validatorApplies, Func<IPropertyValueValidator> createValidator)
			{
				CreateValidator = createValidator;
				ValidatorApplies = validatorApplies;
			}
		}
	}
}