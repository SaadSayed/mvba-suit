using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using MvbaCore.Interfaces;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Service
{
    public interface IValidationService
    {
        ValidationRewriter<TSource, TDestination> For<TSource, TDestination>();
        ValidationRewriter<T> For<T>();
        List<PropertyValidationModel> GetValidations<T>(IHaveValidation value);
    }

    [UsedImplicitly]
    public class ValidationService : IValidationService
    {
        private readonly IBusinessObjectPropertyMetaDataFactory _propertyMetaDataFactory;

        [System.Diagnostics.DebuggerStepThrough]
        public ValidationService(
            IBusinessObjectPropertyMetaDataFactory propertyMetaDataFactory)
        {
            _propertyMetaDataFactory = propertyMetaDataFactory;
        }

        public List<PropertyValidationModel> GetValidations<T>(IHaveValidation value)
        {
            var propertyMetaDataList = _propertyMetaDataFactory.GetProperties<T>();
            const string propertyName = nameof(IHaveValidation.ClassName);
            var type = value.GetType();
            var propertyInfo = type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
            var className = type.Name;
            propertyInfo?.SetValue(value, className);

            var list = new List<PropertyValidationModel>();
            foreach (var propertyMetaData in propertyMetaDataList.Where(x=>x.IsRequired || x.MaxLength.HasValue || x.MaxValue.HasValue || x.MinLength.HasValue || x.MinValue.HasValue || !string.IsNullOrEmpty(x.ValidationType)))
            {
                var propertyValidationRulesModel = new RulesModel
                {
                    DependsOnProperty = propertyMetaData.DependsOnProperty,
                    IsRequired = propertyMetaData.IsRequired,
                    MaxLength = propertyMetaData.MaxLength,
                    MaxValue = propertyMetaData.MaxValue,
                    MinLength = propertyMetaData.MinLength,
                    MinValue = propertyMetaData.MinValue,
                    ValidationType = propertyMetaData.ValidationType
                };
                var propertyValidationModel = new PropertyValidationModel(className, propertyMetaData.Name, propertyValidationRulesModel);
                list.Add(propertyValidationModel);
            }

            return list;
        }

        public ValidationRewriter<TSource, TDestination> For<TSource, TDestination>()
        {
            return new ValidationRewriter<TSource, TDestination>(this);
        }

        public ValidationRewriter<T> For<T>()
        {
            return new ValidationRewriter<T>(this);
        }
    }

    public class ValidationRewriter<T>
    {
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ValidationRewriter(
            IValidationService validationService)
        {
            _validationService = validationService;
        }

        public List<PropertyValidationModel> GetValidations(IHaveValidation value)
        {
            return _validationService.GetValidations<T>(value);
        }
    }
}