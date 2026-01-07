using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Tests
{
    [TestFixture]
    public class When_a_controller_action_has_a_MediatR_request_object_as_parameter
    {
        [Test][Retry(2)]
        public void Given_the_object_has_Array_properties__Should_initialize_the_properties_when_constructed()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var actionsWithParameters = controller.GetMethods().Where(x => x.GetParameters().Length == 1).ToList();
                var actionsWithMediatRParameters = actionsWithParameters.Where(x => x.GetParameters().Any(y => typeof(IBaseRequest).IsAssignableFrom(y.ParameterType))).ToList();
                foreach (var action in actionsWithMediatRParameters)
                {
                    var parameterType = action.GetParameters()[0].ParameterType;
                    var properties = parameterType.GetProperties();
                    var listProperties = new List<PropertyInfo>();
                    foreach (var property in properties)
                    {
                        var propertyType = property.PropertyType;
                        var isArray = propertyType.IsArray;
                        if (isArray)
                        {
                            listProperties.Add(property);
                        }
                    }

                    if (listProperties.Count == 0)
                    {
                        continue;
                    }
                    // make sure the list properties are initialized when the object is constructed
                    var instance = Activator.CreateInstance(parameterType);
                    foreach (var property in from property in listProperties let value = property.GetValue(instance) where value is null select property)
                    {
                        errors.AppendLine(parameterType.FullName+"."+ property.Name + " must be initialized in the constructor");
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }  
        
        [Test][Retry(2)]
        public void Given_the_object_has_List_properties_marked_TsNotNull__Should_initialize_the_list_properties_when_constructed()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var actionsWithParameters = controller.GetMethods().Where(x => x.GetParameters().Length == 1).ToList();
                var actionsWithMediatRParameters = actionsWithParameters.Where(x => x.GetParameters().Any(y => typeof(IBaseRequest).IsAssignableFrom(y.ParameterType))).ToList();
                foreach (var action in actionsWithMediatRParameters)
                {
                    var parameterType = action.GetParameters()[0].ParameterType;
                    var properties = parameterType.GetProperties();
                    var listProperties = (from property in properties let propertyType = property.PropertyType where propertyType.IsGenericType && (propertyType.GetGenericTypeDefinition() == typeof(IList<>) || propertyType.GetGenericTypeDefinition() == typeof(List<>)) select property).ToList();
                    if (listProperties.Count == 0)
                    {
                        continue;
                    }
                    // make sure the list properties are initialized when the object is constructed
                    var instance = Activator.CreateInstance(parameterType);
                    foreach (var property in from property in listProperties let value = property.GetValue(instance) where value is null select property)
                    {
                        var attributes = property.GetAllCustomAttributesIncludingFromInterfaces();
                        if (!attributes.Any(x => x is TsNotNullAttribute))
                        {
                            continue;
                        }
                        errors.AppendLine(parameterType.FullName+"."+ property.Name + " must be initialized in the constructor");
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }
        
        [Test][Retry(2)]
        public void Given_the_object_has_List_properties_marked_TsNull__Should_NOT_initialize_the_list_properties_when_constructed()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var actionsWithParameters = controller.GetMethods().Where(x => x.GetParameters().Length == 1).ToList();
                var actionsWithMediatRParameters = actionsWithParameters.Where(x => x.GetParameters().Any(y => typeof(IBaseRequest).IsAssignableFrom(y.ParameterType))).ToList();
                foreach (var action in actionsWithMediatRParameters)
                {
                    var parameterType = action.GetParameters()[0].ParameterType;
                    var properties = parameterType.GetProperties();
                    var listProperties = (from property in properties let propertyType = property.PropertyType where propertyType.IsGenericType && (propertyType.GetGenericTypeDefinition() == typeof(IList<>) || propertyType.GetGenericTypeDefinition() == typeof(List<>)) select property).ToList();
                    if (listProperties.Count == 0)
                    {
                        continue;
                    }
                    // make sure the list properties are initialized when the object is constructed
                    var instance = Activator.CreateInstance(parameterType);
                    foreach (var property in from property in listProperties let value = property.GetValue(instance) where !(value is null) select property)
                    {
                        var attributes = property.GetAllCustomAttributesIncludingFromInterfaces();
                        if (attributes.Any(x => x is TsNullAttribute))
                        {
                            errors.AppendLine(parameterType.FullName + "." + property.Name + " must NOT be initialized in the constructor");
                        }
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        [Test][Retry(2)]
        public void Given_the_object_has_SemanticDropDownListModel_properties__Should_replace_them_with_DropDownListRequestModelHavingSelectedValueWithKey()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var actionsWithParameters = controller.GetMethods().Where(x => x.GetParameters().Length == 1).ToList();
                var actionsWithMediatRParameters = actionsWithParameters.Where(x => x.GetParameters().Any(y => typeof(IBaseRequest).IsAssignableFrom(y.ParameterType))).ToList();
                foreach (var action in actionsWithMediatRParameters)
                {
                    var parameterType = action.GetParameters()[0].ParameterType;
                    var properties = parameterType.GetProperties();
                    var semanticDdlModelProperties = (from property in properties let propertyType = property.PropertyType where propertyType == typeof(SemanticDropDownListModel) select property).ToList();
                    if (semanticDdlModelProperties.Count == 0)
                    {
                        continue;
                    }
                    // semantic ddls should use a JSON compatible RequestModel since we only need the SelectedValue
                    foreach (var property in semanticDdlModelProperties)
                    {
                        errors.AppendLine(parameterType.FullName + "." + property.Name + " should be changed to type "+nameof(DropDownListRequestModelHavingSelectedValueWithKey));
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        [Test][Retry(2)]
        public void Given_the_object_has_DropDownListModel_properties__Should_replace_them_with_an_appropriate_RequestModel()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var actionsWithParameters = controller.GetMethods().Where(x => x.GetParameters().Length == 1).ToList();
                var actionsWithMediatRParameters = actionsWithParameters.Where(x => x.GetParameters().Any(y => typeof(IBaseRequest).IsAssignableFrom(y.ParameterType))).ToList();
                foreach (var action in actionsWithMediatRParameters)
                {
                    var parameterType = action.GetParameters()[0].ParameterType;
                    var properties = parameterType.GetProperties();
                    var ddlModelProperties = (from property in properties let propertyType = property.PropertyType where propertyType == typeof(DropDownListModel) select property).ToList();
                    if (ddlModelProperties.Count == 0)
                    {
                        continue;
                    }
                    // ddls should use a JSON compatible RequestModel since we only need the SelectedValue
                    foreach (var property in ddlModelProperties)
                    {
                        errors.AppendLine(parameterType.FullName + "." + property.Name + " should be changed to one of: "+nameof(DropDownListRequestModelHavingSelectedValueWithId)+", "+ nameof(DropDownListRequestModelHavingSelectedValueWithIdOrKey) + ", " + nameof(DropDownListRequestModelHavingSelectedValueWithKey) + ", OR " + nameof(DropDownListRequestModelHavingSelectedValueWithIdAndSelected));
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        [Test][Retry(2)]
        public void Given_the_object_has_KeyValue_properties__Should_replace_them_with_an_appropriate_SelectedValue_type()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var actionsWithParameters = controller.GetMethods().Where(x => x.GetParameters().Length == 1).ToList();
                var actionsWithMediatRParameters = actionsWithParameters.Where(x => x.GetParameters().Any(y => typeof(IBaseRequest).IsAssignableFrom(y.ParameterType))).ToList();
                foreach (var action in actionsWithMediatRParameters)
                {
                    var parameterType = action.GetParameters()[0].ParameterType;
                    var properties = parameterType.GetProperties();
                    var ddlModelProperties = (from property in properties let propertyType = property.PropertyType where propertyType == typeof(KeyValue) select property).ToList();
                    if (ddlModelProperties.Count == 0)
                    {
                        continue;
                    }
                    // KeyValue should use a JSON compatible SelectedValue type since we only need the id, key, an/or "Selected" properties
                    foreach (var property in ddlModelProperties)
                    {
                        errors.AppendLine(parameterType.FullName + "." + property.Name + " should be changed to one of: "+nameof(SelectedValueWithId) +", "+ nameof(SelectedValueWithIdOrKey) + ", " + nameof(SelectedValueWithKey) + ", OR " + nameof(SelectedValueWithIdAndSelected));
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        [Test][Retry(2)]
        public void Given_the_object_has_KeyValue_List_properties__Should_replace_them_with_an_appropriate_SelectedValue_type()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var actionsWithParameters = controller.GetMethods().Where(x => x.GetParameters().Length == 1).ToList();
                var actionsWithMediatRParameters = actionsWithParameters.Where(x => x.GetParameters().Any(y => typeof(IBaseRequest).IsAssignableFrom(y.ParameterType))).ToList();
                foreach (var action in actionsWithMediatRParameters)
                {
                    var parameterType = action.GetParameters()[0].ParameterType;
                    var properties = parameterType.GetProperties();
                    var ddlModelProperties = (from property in properties let propertyType = property.PropertyType where typeof(IList<KeyValue>).IsAssignableFrom(propertyType) select property).ToList();
                    if (ddlModelProperties.Count == 0)
                    {
                        continue;
                    }
                    // KeyValue list should use a JSON compatible SelectedValue type since we only need the id, key, an/or "Selected" properties
                    foreach (var property in ddlModelProperties)
                    {
                        errors.AppendLine(parameterType.FullName + "." + property.Name + " should be changed to List<> of one of: "+nameof(SelectedValueWithId) +", "+ nameof(SelectedValueWithIdOrKey) + ", " + nameof(SelectedValueWithKey) + ", OR " + nameof(SelectedValueWithIdAndSelected));
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

        [Test][Retry(2)]
        public void Given_the_object_has_SemanticRadioButtonListModel_properties__Should_replace_them_with_an_appropriate_RadioButtonListRequestModelHavingSelectedKey()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var actionsWithParameters = controller.GetMethods().Where(x => x.GetParameters().Length == 1).ToList();
                var actionsWithMediatRParameters = actionsWithParameters.Where(x => x.GetParameters().Any(y => typeof(IBaseRequest).IsAssignableFrom(y.ParameterType))).ToList();
                foreach (var action in actionsWithMediatRParameters)
                {
                    var parameterType = action.GetParameters()[0].ParameterType;
                    var properties = parameterType.GetProperties();
                    var ddlModelProperties = (from property in properties let propertyType = property.PropertyType where propertyType == typeof(SemanticRadioButtonListModel) select property).ToList();
                    if (ddlModelProperties.Count == 0)
                    {
                        continue;
                    }
                    // radio lists should be replaced with RadioButtonListRequestModelHavingSelectedKey since we only need the SelectedKey
                    foreach (var property in ddlModelProperties)
                    {
                        errors.AppendLine(parameterType.FullName + "." + property.Name + " should be changed to: " + nameof(RadioButtonListRequestModelHavingSelectedKey));
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }
        [Test][Retry(2)]
        public void Given_the_object_has_MultiSelectModel_properties__Should_replace_them_with_an_appropriate_RequestModel()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var actionsWithParameters = controller.GetMethods().Where(x => x.GetParameters().Length == 1).ToList();
                var actionsWithMediatRParameters = actionsWithParameters.Where(x => x.GetParameters().Any(y => typeof(IBaseRequest).IsAssignableFrom(y.ParameterType))).ToList();
                foreach (var action in actionsWithMediatRParameters)
                {
                    var parameterType = action.GetParameters()[0].ParameterType;
                    var properties = parameterType.GetProperties();
                    var ddlModelProperties = (from property in properties let propertyType = property.PropertyType where propertyType == typeof(MultiSelectModel) select property).ToList();
                    if (ddlModelProperties.Count == 0)
                    {
                        continue;
                    }
                    // should be replaced with appropriate RequestModel since we only need the SelectedKey or SelectedId
                    foreach (var property in ddlModelProperties)
                    {
                        errors.AppendLine(parameterType.FullName + "." + property.Name + " should be changed to one of: " + nameof(MultiSelectRequestModelHavingSelectedValuesWithId)+" or "+nameof(MultiSelectRequestModelHavingSelectedValuesWithKey));
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }
        [Test][Retry(2)]
        public void Given_the_object_has_Address2Model_properties__Should_replace_them_with_an_AddressRequestModel()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var actionsWithParameters = controller.GetMethods().Where(x => x.GetParameters().Length == 1).ToList();
                var actionsWithMediatRParameters = actionsWithParameters.Where(x => x.GetParameters().Any(y => typeof(IBaseRequest).IsAssignableFrom(y.ParameterType))).ToList();
                foreach (var action in actionsWithMediatRParameters)
                {
                    var parameterType = action.GetParameters()[0].ParameterType;
                    var properties = parameterType.GetProperties();
                    var ddlModelProperties = (from property in properties let propertyType = property.PropertyType where propertyType == typeof(AngularUsAddressModel) select property).ToList();
                    if (ddlModelProperties.Count == 0)
                    {
                        continue;
                    }
                    // should be replaced with an AddressRequestModel since we only need the SelectedKeys for state and country ddls
                    foreach (var property in ddlModelProperties)
                    {
                        errors.AppendLine(parameterType.FullName + "." + property.Name + " should be changed to: " + nameof(AddressRequestModel));
                    }
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }

    }
}