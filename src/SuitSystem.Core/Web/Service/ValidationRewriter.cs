using System;
using System.Collections.Generic;
using System.Linq.Expressions;

using MvbaCore;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Service
{
    public class ValidationRewriter<TSource, TDestination>
    {
        private readonly IDictionary<string, string> _map = new Dictionary<string, string>();
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ValidationRewriter(
            IValidationService validationService)
        {
            _validationService = validationService;
        }

        public List<PropertyValidationModel> GetValidations(IHaveValidation value)
        {
            var validations = _validationService.GetValidations<TSource>(value);
            foreach (var validation in validations)
            {
                if (_map.TryGetValue(validation.Property, out var newName))
                {
                    validation.Property = newName;
                }
            }

            return validations;
        }

        public ValidationRewriter<TSource, TDestination> Rename(Expression<Func<TSource, object>> from, Expression<Func<TDestination, object>> to)
        {
            _map.Add(Reflection.GetPropertyName(from), Reflection.GetPropertyName(to));
            return this;
        }
    }
}