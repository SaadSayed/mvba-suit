using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Persistence.Validation.Validators;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

using TypeGen.Core.TypeAnnotations;

using CreditsForCase = SuitSystem.Core.Web.Models.JSON.CreditsForCase;

namespace SuitSystem.Core.Web
{
    public static class FieldValidation
    {

        private static readonly ILog developerErrorLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool IsValidRavenObject<TRaven>([NotNull] this IAmValidatable model, [CanBeNull] out Alert alert)
            where TRaven : IHaveStringId
        {
            var domainEntityPropertyLookup = typeof(TRaven).GetProperties().ToDictionary(x => x.Name);
            return IsValid(model, out alert, domainEntityPropertyLookup);
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool IsValidComponent<TDomain>([NotNull] this IAmValidatable model, [CanBeNull] out Alert alert) where TDomain: Component<TDomain>
        {
            var domainEntityPropertyLookup = typeof(TDomain).GetProperties().ToDictionary(x => x.Name);
            return IsValid(model, out alert, domainEntityPropertyLookup);
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool IsValid<TDomain>([NotNull] this IAmValidatable model, [CanBeNull] out Alert alert) where TDomain:DomainEntity
        {
            var domainEntityPropertyLookup = typeof(TDomain).GetProperties().ToDictionary(x => x.Name);
            return IsValid(model, out alert, domainEntityPropertyLookup);
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool IsValidRequest([NotNull] this IBaseRequest model, [CanBeNull] out Alert alert)
        {
            var modelType = model.GetType();
            var modelProperties = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy);

            if (!ValidateModelProperties(model, modelProperties, out alert))
            {
                ReportFieldValidationError(JsonReaderWriter.SerializeForComparison(model), alert, modelType);
                IoCUtility.GetInstance<IUnitOfWork>().UpdateTouchedEntities = false;
                return false;
            }

            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool IsValidRequestComponent([NotNull] this IAmValidatable model, [CanBeNull] out Alert alert)
        {
            var modelType = model.GetType();
            var modelProperties = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy);

            if (!ValidateModelProperties(model, modelProperties, out alert))
            {
                if (alert.StatusCode == 404)
                {
                    alert.StatusCode = 422; // this is not the primary key for the request but a field on a component
                }
                ReportFieldValidationError(JsonReaderWriter.SerializeForComparison(model), alert, modelType);
                IoCUtility.GetInstance<IUnitOfWork>().UpdateTouchedEntities = false;
                return false;
            }

            return true;
        }

        private static void ReportFieldValidationError([NotNull]string serializedModel, [NotNull] Alert alert, [NotNull] Type modelType)
        {
            if (alert.IsWarning()) // warning was to prevent developer reporting, still an error for the user
            {
                alert.Type = Alert.Failure(alert.Text, alert.StatusCode).Type;
                return;
            }

            developerErrorLogger.Error(nameof(FieldValidation) + " - " + modelType.FullName + " gets " + alert.Text + " using " + serializedModel);
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValid([NotNull] IAmValidatable model, [CanBeNull] out Alert alert, [NotNull] IReadOnlyDictionary<string, PropertyInfo> domainEntityPropertyLookup)
        {
            var modelType = model.GetType();
            var modelProperties = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy);

            if (!ValidateModelProperties(model, modelProperties, out alert))
            {
                if (alert.IsWarning()) // warning was to prevent developer reporting, still an error for the user
                {
                    alert.Type = Alert.Failure(alert.Text, alert.StatusCode).Type;
                }
                IoCUtility.GetInstance<IUnitOfWork>().UpdateTouchedEntities = false;
                return false;
            }

            if (!ValidateModelPropertiesThatHaveMatchingDomainProperty(model, modelProperties, domainEntityPropertyLookup, modelType, out alert))
            {
                if (alert.IsWarning()) // warning was to prevent developer reporting, still an error for the user
                {
                    alert.Type = Alert.Failure(alert.Text, alert.StatusCode).Type;
                }

                IoCUtility.GetInstance<IUnitOfWork>().UpdateTouchedEntities = false;
                return false;
            }

            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool ValidateModelPropertiesThatHaveMatchingDomainProperty([NotNull] IAmValidatable model, [NotNull] IList<PropertyInfo> modelProperties, [NotNull] IReadOnlyDictionary<string, PropertyInfo> domainEntityPropertyLookup, [NotNull] Type modelType, [CanBeNull] out Alert alert)
        {
            VerifyMatchingAttributes(modelProperties, domainEntityPropertyLookup, modelType);

            foreach (var property in modelProperties)
            {
                if (property.PropertyType == typeof(bool) ||
                    property.PropertyType == typeof(int) ||
                    property.PropertyType == typeof(int?) ||
                    property.PropertyType == typeof(decimal) ||
                    property.PropertyType == typeof(decimal?))
                {
                    continue;
                }
                if (!TryGetCorrespondingDomainProperty(property, domainEntityPropertyLookup, out var domainEntityProperty))
                {
                    continue;
                }
                var content = GetPropertyContent(model, property);
                if (content is string stringContent)
                {
                    if (!ValidateNumericProperty(property, domainEntityProperty, stringContent, out alert))
                    {
                        return false;
                    }

                    if (!ValidateStringProperty(property, domainEntityProperty, stringContent, out alert))
                    {
                        return false;
                    }
                    continue;
                }

                // not a string value
                if (!ValidateObjectProperty(property, domainEntityProperty, content, out alert))
                {
                    return false;
                }
            }

            alert = null;
            return true;
        }

        [CanBeNull]
        private static object GetPropertyContent<T>([NotNull] T model, [NotNull] PropertyInfo property)
        {
            // -------------- single item types

            if (property.PropertyType == typeof(bool))
            {
                return property.GetValue(model);
            }

            if (property.PropertyType == typeof(string))
            {
                return property.GetValue(model);
            }

            if (property.PropertyType == typeof(SelectedValueWithKey))
            {
                var selectedValueWithKey = (SelectedValueWithKey)property.GetValue(model);
                return selectedValueWithKey?.Key;
            }

            if (property.PropertyType == typeof(SelectedValueWithKeyAndSelected))
            {
                var selectedValueWithKey = (SelectedValueWithKeyAndSelected)property.GetValue(model);
                if (selectedValueWithKey is null)
                {
                    // ReSharper disable once ConstantConditionalAccessQualifier
                    // ReSharper disable once ExpressionIsAlwaysNull
                    return selectedValueWithKey?.Key;
                }

                if (!selectedValueWithKey.Selected)
                {
                    // ReSharper disable once RedundantCast
                    return (string)null;
                }
                return selectedValueWithKey.Key;
            }

            if (property.PropertyType == typeof(ModelWithIntId))
            {
                var selectedValueWithId = (ModelWithIntId)property.GetValue(model);
                return selectedValueWithId?.Id;
            }

            if (property.PropertyType == typeof(SelectedValueWithId))
            {
                var selectedValueWithId = (SelectedValueWithId)property.GetValue(model);
                return selectedValueWithId?.Id;
            }

            if (property.PropertyType == typeof(SelectedValueWithIdOrKey))
            {
                var selectedValueWithIdOrKey = (SelectedValueWithIdOrKey)property.GetValue(model);
                if (selectedValueWithIdOrKey is null)
                {
                    // ReSharper disable once ConstantConditionalAccessQualifier
                    // ReSharper disable once ExpressionIsAlwaysNull
                    return selectedValueWithIdOrKey?.Key;
                }
                if (!(selectedValueWithIdOrKey.Key is null))
                {
                    return selectedValueWithIdOrKey.Key;
                }

                return selectedValueWithIdOrKey.Id;
            }

            if (property.PropertyType == typeof(DropDownListRequestModelHavingSelectedValueWithKey))
            {
                var selectedValueWithKey = ((DropDownListRequestModelHavingSelectedValueWithKey)property.GetValue(model))?.SelectedValue;
                return selectedValueWithKey?.Key;
            }

            if (property.PropertyType == typeof(DropDownListRequestModelHavingSelectedValueWithId))
            {
                var selectedValueWithId = ((DropDownListRequestModelHavingSelectedValueWithId)property.GetValue(model))?.SelectedValue;
                return selectedValueWithId?.Id;
            }

            if (property.PropertyType == typeof(DropDownListRequestModelHavingSelectedValueWithIdOrKey))
            {
                var selectedValueWithIdOrKey = ((DropDownListRequestModelHavingSelectedValueWithIdOrKey)property.GetValue(model))?.SelectedValue;
                if (selectedValueWithIdOrKey is null)
                {
                    // ReSharper disable once ConstantConditionalAccessQualifier
                    // ReSharper disable once ExpressionIsAlwaysNull
                    return selectedValueWithIdOrKey?.Key;
                }
                if (!(selectedValueWithIdOrKey.Key is null))
                {
                    return selectedValueWithIdOrKey.Key;
                }

                return selectedValueWithIdOrKey.Id;
            }

            if (property.PropertyType == typeof(RadioButtonListRequestModelHavingSelectedKey))
            {
                var content = ((RadioButtonListRequestModelHavingSelectedKey)property.GetValue(model))?.SelectedKey;
                return content;
            }

            // -------------- non-standard non-list types
            if (property.PropertyType == typeof(WorkingSetDetailsComponentModel))
            {
                var content = (WorkingSetDetailsComponentModel)property.GetValue(model);
                return content?.Id;
            }

            // -------------- list types
            
            if (property.PropertyType == typeof(IList<int>))
            {
                var listValues = (IList<int>)property.GetValue(model);
                return listValues;
            }

            if (property.PropertyType == typeof(IList<string>))
            {
                var listValues = (IList<string>)property.GetValue(model);
                return listValues;
            }

            if (property.PropertyType == typeof(IList<SelectedValueWithId>))
            {
                var selectedValues = (IList<SelectedValueWithId>)property.GetValue(model);
                if (selectedValues is null || selectedValues.Count == 0)
                {
                    return selectedValues;
                }

                IList<int> selectedValueKeys = selectedValues.Select(x => x.Id).ToList();
                return selectedValueKeys;
            }

            if (property.PropertyType == typeof(IList<SelectedValueWithKey>))
            {
                var selectedValues = (IList<SelectedValueWithKey>)property.GetValue(model);
                if (selectedValues is null || selectedValues.Count == 0)
                {
                    return selectedValues;
                }

                IList<string> selectedValueKeys = selectedValues.Select(x => x.Key).ToList();
                return selectedValueKeys;
            }

            if (property.PropertyType == typeof(IList<SelectedValueWithKeyAndSelected>))
            {
                var values = (IList<SelectedValueWithKeyAndSelected>)property.GetValue(model);
                if (values is null || values.Count == 0)
                {
                    return values;
                }
                IList<string> selectedValueKeys = values.Where(x => x.Selected).Select(x => x.Key).ToList();
                return selectedValueKeys;
            }

            if (property.PropertyType == typeof(IList<SelectedValueWithIdAndSelected>))
            {
                var values = (IList<SelectedValueWithIdAndSelected>)property.GetValue(model);
                if (values is null || values.Count == 0)
                {
                    return values;
                }
                IList<int> selectedValueIds = values.Where(x => x.Selected).Select(x => x.Id).ToList();
                return selectedValueIds;
            }

            if (property.PropertyType == typeof(MultiSelectRequestModelHavingSelectedValuesWithKey))
            {
                var selectedValues = ((MultiSelectRequestModelHavingSelectedValuesWithKey)property.GetValue(model))?.SelectedValues;
                if (selectedValues is null || selectedValues.Count == 0)
                {
                    return new SelectedValueWithKey[] {};
                }

                IList<string> selectedValueKeys = selectedValues.Select(x => x.Key).ToList();
                return selectedValueKeys;
            }

            if (property.PropertyType == typeof(IList<SelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber>))
            {
                var values = (IList<SelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber>)property.GetValue(model);
                if (values is null || values.Count == 0)
                {
                    return values;
                }
                IList<int> selectedValueIds = values.Select(x => x.Id).ToList();
                return selectedValueIds;
            }

            if (property.PropertyType == typeof(MultiSelectRequestModelHavingSelectedValuesWithId))
            {
                var selectedValues = ((MultiSelectRequestModelHavingSelectedValuesWithId)property.GetValue(model))?.SelectedValues;
                if (selectedValues is null || selectedValues.Count == 0)
                {
                    return selectedValues;
                }

                IList<int> selectedValueKeys = selectedValues.Select(x => x.Id).ToList();
                return selectedValueKeys;
            }

            // ---------- lists containing non-standard types

            if (property.PropertyType == typeof(IList<CaseSetListModel>))
            {
                var items = (IList<CaseSetListModel>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Select(x => x.Id).ToList();
                return ids;
            }

            if (property.PropertyType == typeof(IList<CauseListItemUpdateModel>))
            {
                var items = (IList<CauseListItemUpdateModel>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<string> ids = items.Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<CreditsForCase>))
            {
                var items = (IList<CreditsForCase>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Select(x => x.CaseId).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<JudgmentCase2>))
            {
                var items = (IList<JudgmentCase2>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<LetterAttorneyModel>))
            {
                var items = (IList<LetterAttorneyModel>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<LetterDefendantModel>))
            {
                var items = (IList<LetterDefendantModel>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Where(x=>x.Selected).Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<OrderedCaseModel>))
            {
                var items = (IList<OrderedCaseModel>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<PropertyAccountHoldComponentModel>))
            {
                var items = (IList<PropertyAccountHoldComponentModel>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<string> ids = items.Select(x => x.HoldKey).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<ReasonToRetainForCase>))
            {
                var items = (IList<ReasonToRetainForCase>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Select(x => x.CaseId).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<SettingCaseComponentModel>))
            {
                var items = (IList<SettingCaseComponentModel>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<string> ids = items.Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<SettingCaseModel2>))
            {
                var items = (IList<SettingCaseModel2>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<SettingIdAndStatusKey>))
            {
                var items = (IList<SettingIdAndStatusKey>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<TaxRecordAngularModel>))
            {
                var items = (IList<TaxRecordAngularModel>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<TractCoPlaintiffAmountModel2>))
            {
                var items = (IList<TractCoPlaintiffAmountModel2>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<int> ids = items.Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<Trinary>))
            {
                var items = (IList<Trinary>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<string> ids = items.Select(x => x.Key).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<SubjurisdictionCollectionFeeComponentModel>))
            {
                var items = (IList<SubjurisdictionCollectionFeeComponentModel>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<string> ids = items.Select(x => x.Id).ToList();
                return ids;
            }
            if (property.PropertyType == typeof(IList<SuitTaxUpdateComponentModel>))
            {
                var items = (IList<SuitTaxUpdateComponentModel>)property.GetValue(model);
                if (items is null || items.Count == 0)
                {
                    return items;
                }

                IList<string> ids = items.Select(x => x.Id).ToList();
                return ids;
            }

            // ---------- other types

            // if (EnvironmentExtensions.IsProgrammerBox())
            {
                // --------- normal
                if (property.PropertyType == typeof(int) || property.PropertyType == typeof(int?))
                {
                    return property.GetValue(model);
                }

                if (property.PropertyType == typeof(decimal) || property.PropertyType == typeof(decimal?))
                {
                    return property.GetValue(model);
                }

                if (property.PropertyType == typeof(DateTime) || property.PropertyType == typeof(DateTime?))
                {
                    return property.GetValue(model);
                }

                if (property.PropertyType == typeof(AngularPhoneModel) || 
                    property.PropertyType == typeof(ReactPhoneModel) || 
                    property.PropertyType == typeof(RequestPhoneModel))
                {
                    return property.GetValue(model);
                }
                if (property.PropertyType == typeof(AddressRequestModel) ||
                    property.PropertyType == typeof(AngularUsAddressModel) ||
                    property.PropertyType == typeof(FlatUsAddressModel) ||
                    property.PropertyType == typeof(ReactUsAddressModel) ||
                    property.PropertyType == typeof(RequestUsAddressModel) ||
                    property.PropertyType == typeof(RequestUsAddressModelWithCounty) ||
                    property.PropertyType == typeof(RequestGlobalAddressModel) ||
                    property.PropertyType == typeof(RequestGlobalAddressModelWithCounty))
                {
                    return property.GetValue(model);
                }
                if (property.PropertyType == typeof(AttorneyAngularModel) ||
                    property.PropertyType == typeof(CalculationDate) ||
                    property.PropertyType == typeof(CodeWithTypeModel) ||
                    property.PropertyType == typeof(DocumentGenerationRequestComponentModel) ||
                    property.PropertyType == typeof(DocumentSelectorComponentModel) ||
                    property.PropertyType == typeof(EFileTexasFilingRequestModel) ||
                    property.PropertyType == typeof(FileDownloadModel2) ||
                    property.PropertyType == typeof(IHttpPostedFileBaseWrapper) ||
                    property.PropertyType == typeof(NoticeOfTrialDocumentGenerationComponentModel) ||
                    property.PropertyType == typeof(SaleDocumentGenerationComponentModel) ||
                    property.PropertyType == typeof(SaleFilterComponentModel) ||
                    property.PropertyType == typeof(SettingFilterComponentModel) ||
                    property.PropertyType == typeof(StatisticRequestComponentModel) ||
                    property.PropertyType == typeof(SuitCaseEntityType) || // SetupSuitCasePartyModel+Request.PartyType 
                    property.PropertyType == typeof(WorkOrderFilterRequestModel) ||
                    property.PropertyType == typeof(WorkingSetNameModel))
                {
                    return property.GetValue(model);
                }


                // ------ need to convert or handle the following

                // -------- single objects

                if (property.PropertyType == typeof(BankruptcyTract) ||
                    property.PropertyType == typeof(DataloadNotificationRequest) ||
                    property.PropertyType == typeof(DocumentGenerationRequestModel) ||
                    property.PropertyType == typeof(DropDownListModel) ||
                    property.PropertyType == typeof(EFileTexasFilterModel) ||
                    property.PropertyType == typeof(EFilingConfigurationModel) ||
                    property.PropertyType == typeof(FileAngularModel) ||
                    property.PropertyType == typeof(JurisdictionDataloadMapperCodeComponentModel) ||
                    property.PropertyType == typeof(MobileHomeLienRequestModel) ||
                    property.PropertyType == typeof(NonMvbaClientTractAngularModel) ||
                    property.PropertyType == typeof(ParticipantRules) ||
                    property.PropertyType == typeof(RequestCalculationDate) ||
                    property.PropertyType == typeof(SelectedEFilingCodes)) 
                {
                    return property.GetValue(model);
                }

                if (property.PropertyType == typeof(Alert) || property.PropertyType == typeof(ValidationModel)) // todo convert the parent object AttorneyModel
                {
                    return property.GetValue(model);
                }

                // -------- lists of objects

                if (property.PropertyType == typeof(IList<CodeWithMappingOptionsModel>) ||
                    property.PropertyType == typeof(IList<DataloadLogEntry>) ||
                    property.PropertyType == typeof(IList<DateTime?>) ||
                    property.PropertyType == typeof(IList<EntityFileModel>) ||
                    property.PropertyType == typeof(IList<JurisdictionDataloadMapperCodeComponentModel>) ||
                    property.PropertyType == typeof(IList<KeyAndDescription>) ||
                    property.PropertyType == typeof(IList<PropertyAccountTaxRecordModel>) ||
                    property.PropertyType == typeof(IList<ReactOfficeAddress>) ||
                    property.PropertyType == typeof(IList<RequestAddTaxRecordModel>) ||
                    property.PropertyType == typeof(IList<RequestUpdateTaxRecordModel>) ||
                    property.PropertyType == typeof(IList<SimpleEFileTexasCodeModel>) ||
                    property.PropertyType == typeof(IList<StringPhoneWithType>) ||
                    property.PropertyType == typeof(IList<TeaEntryModel>))
                {
                    return property.GetValue(model);
                }

                // ---------- unknown type
                developerErrorLogger.Error(nameof(FieldValidation) + "."+ nameof(GetPropertyContent) + " - can't get content from property " + model.GetType().FullName + "." + property.Name + " with type " + property.PropertyType.FullName);

                if (EnvironmentExtensions.IsProgrammerBox())
                {
                    throw new ArgumentException("Don't know how to " + nameof(GetPropertyContent) + " from property " + model.GetType().FullName + "." + property.Name + " with type " + property.PropertyType.FullName);
                }
            }
            return property.GetValue(model);
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool ValidateModelProperties<T>([NotNull] T model, [NotNull, ItemNotNull] IList<PropertyInfo> modelProperties, [CanBeNull] out Alert alert)
        {
            foreach (var property in modelProperties)
            {
                if (property.PropertyType == typeof(bool) ||
                    property.PropertyType == typeof(int?) ||
                    property.PropertyType == typeof(decimal) ||
                    property.PropertyType == typeof(decimal?))
                {
                    continue;
                }
                var attributes = property.GetAllCustomAttributesIncludingFromInterfaces();
                var content = GetPropertyContent(model, property);

                if (content is null && attributes.Any(x => x is TsNullAttribute))
                {
                    continue;
                }

                if (attributes.Any(x => x is TsNotNullAttribute))
                {
                    if (content is null)
                    {
                        alert = Alert.Warning(GetFieldRequiredMessage(property, attributes), 422);

                        return false;
                    }
                }

                // ----- validate int and string field
                if (content is int intContent)
                {
                    if (attributes.Any(x => x is ValidationReplaceZeroValueWithNullAttribute) && 0 == intContent)
                    {
                        property.SetValue(model, null);
                        if (attributes.Any(x => x is TsNotNullAttribute)) // we just coerced it to null, see if that is valid
                        {
                            alert = Alert.Warning(GetFieldRequiredMessage(property, attributes), 422);

                            return false;
                        }

                        if (attributes.Any(x => x is TsNullAttribute))
                        {
                            continue;
                        }
                    }
                    if (!ValidatePropertyWithStringValue(property, intContent.ToString(), attributes, out alert))
                    {
                        return false;
                    }

                    continue;
                }

                if (content is string stringContent)
                {
                    if ("" == stringContent && attributes.Any(x => x is ValidationReplaceEmptyStringWithNullAttribute) ||
                        attributes.Any(x => x is ValidationReplaceZeroValueWithNullAttribute) && 
                        ("0" == stringContent || "0001-01-01T00:00:00" == stringContent))
                    {
                        stringContent = null;
                        property.SetValue(model, null); // might result in runtime error if the field is private-set, make it internal-set

                        if (attributes.Any(x => x is TsNotNullAttribute)) // we just coerced it to null, see if that is valid
                        {
                            alert = Alert.Warning(GetFieldRequiredMessage(property, attributes), 422);

                            return false;
                        }

                        if (attributes.Any(x => x is TsNullAttribute))
                        {
                            continue;
                        }
                    }

                    if (attributes.Any(x => x is ValidationRequireNonEmptyAttribute))
                    {
                        if (string.IsNullOrEmpty(stringContent))
                        {
                            if (attributes.Any(x => x is TsNullAttribute) && stringContent is null)
                            {
                                continue;
                            }
                            // RequireNonEmpty is only enforced on fields marked TsNull when the value is not null
                            alert = Alert.Warning(GetFieldRequiredMessage(property, attributes), 422);

                            return false;
                        }
                    }

                    if (!ValidatePropertyWithStringValue(property, stringContent, attributes, out alert))
                    {
                        return false;
                    }

                    continue;
                }

                // ---- validate list field
                if (content is IList<string> stringList)
                {
                    if (attributes.Any(x => x is ValidationReplaceZeroValueWithNullAttribute) && stringList.Any(x=>x == "0"))
                    {
                        stringList = stringList.Where(x => x != "0").ToList();
                        property.SetValue(model, null);
                    }
                    if (!ValidatePropertyWithStringListValue(property, stringList, out alert))
                    {
                        return false;
                    }

                    continue;
                }
                if (content is IList<int> intList)
                {
                    if (!ValidatePropertyWithIntListValue(property, intList, out alert))
                    {
                        return false;
                    }
                }

                if (content is IEnumerable e && !HasAnyElements(e))
                {
                    var requiresNonEmptyList = attributes.FirstOrDefault(x => x is ValidationRequireNonEmptyAttribute);
                    if (!(requiresNonEmptyList is null))
                    {
                        alert = Alert.Warning(GetFieldLabel(property, attributes).PrefixWithAOrAn().ToTitleCase() + " is required.", 422);
                        return false;
                    }
                }

            }

            alert = null;
            return true;
        }

        private static bool HasAnyElements(object content)
        {
            if (!(content is IEnumerable enumerable))
            {
                return false; // Content is not an IEnumerable
            }

            foreach (var _ in enumerable)
            {
                return true; // Found at least one element
            }

            return false; // No elements found
        }

        [ContractAnnotation("=> true, domainEntityProperty:notnull; => false, domainEntityProperty:null")]
        private static bool TryGetCorrespondingDomainProperty([NotNull] PropertyInfo modelProperty, [NotNull] IReadOnlyDictionary<string, PropertyInfo> domainEntityPropertyLookup, [CanBeNull] out PropertyInfo domainEntityProperty)
        {
            var propertyAttributes = modelProperty.GetAllCustomAttributesIncludingFromInterfaces();
            if (propertyAttributes.Any(x => x is ValidationMapsToDomainObjectFieldAttribute))
            {
                // examples:
                // request.CourtState => BankruptcyCase.Court
                var attribute = (ValidationMapsToDomainObjectFieldAttribute)propertyAttributes.First(x=>x is ValidationMapsToDomainObjectFieldAttribute);
                var fieldName = attribute.DomainObjectFieldName;
                if (domainEntityPropertyLookup.TryGetValue(fieldName, out domainEntityProperty))
                {
                    return true;
                }

                if (!EnvironmentExtensions.IsProgrammerBox())
                {
                    throw new ArgumentException("Property " + modelProperty.Name + " has ["+nameof(ValidationMapsToDomainObjectFieldAttribute)+ "] with invalid field name");
                }
            }

            if (domainEntityPropertyLookup.TryGetValue(modelProperty.Name, out domainEntityProperty))
            {
                return true;
            }

            foreach (var suffix in new[] { "Key", "Id", "Identifier" })
            {
                if (!modelProperty.Name.EndsWith(suffix))
                {
                    continue;
                }

                // examples:
                // officeModel.OfficeTypeKey => Office.OfficeType
                // CountyId => County
                // CaseId => Case
                var nameLengthWithoutSuffix = modelProperty.Name.Length - suffix.Length;
                if (nameLengthWithoutSuffix <= 0)
                {
                    continue;
                }

                var modifiedPropertyName = modelProperty.Name.Substring(0, nameLengthWithoutSuffix);
                if (domainEntityPropertyLookup.TryGetValue(modifiedPropertyName, out domainEntityProperty))
                {
                    return true;
                }
            }

            if (modelProperty.Name.StartsWith("Selected"))
            {
                var tempName = modelProperty.Name.Substring("Selected".Length);

                foreach (var suffix in new[] { "", "Key", "Keys" })
                {
                    if (!tempName.EndsWith(suffix))
                    {
                        continue;
                    }

                    // examples:
                    // officeModel.OfficeTypeKey => Office.OfficeType
                    // CountyId => County
                    // CaseId => Case
                    var nameLengthWithoutSuffix = tempName.Length - suffix.Length;
                    if (nameLengthWithoutSuffix <= 0)
                    {
                        continue;
                    }

                    var modifiedPropertyName = tempName.Substring(0, nameLengthWithoutSuffix);
                    if (domainEntityPropertyLookup.TryGetValue(modifiedPropertyName, out domainEntityProperty))
                    {
                        return true;
                    }
                }
            }

            return false;
        }


        [Conditional("DEBUG")]
        private static void VerifyMatchingAttributes([NotNull, ItemNotNull] IList<PropertyInfo> modelProperties, [NotNull]  IReadOnlyDictionary<string, PropertyInfo> domainEntityPropertyLookup, [NotNull]  Type modelType)
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return;
            }

            foreach (var property in modelProperties)
            {
                if (!TryGetCorrespondingDomainProperty(property, domainEntityPropertyLookup, out var domainEntityProperty))
                {
                    continue;
                }

                var propertyAttributes = property.GetAllCustomAttributesIncludingFromInterfaces();
                // ReSharper disable once AssignNullToNotNullAttribute
                var domainEntityAttributes = domainEntityProperty.GetAllCustomAttributesIncludingFromInterfaces();
                if (domainEntityAttributes.Any(x => x is RequiresNonNullValueForPersistenceAttribute) && 
                    !propertyAttributes.Any(x => x is TsNotNullAttribute) &&
                    !propertyAttributes.Any(ShouldIgnoreTsNotNullCheck))
                {
                    throw new ArgumentException("Property " + modelType.FullName + "." + property.Name + " should have [TsNotNull]"); //  b/c domain type [RequiresNonNullValueForPersistenceAttribute
                }

                if (domainEntityProperty.PropertyType == typeof(string) &&
                    !propertyAttributes.Any(ShouldIgnoreTsNotNullCheck))
                {
                    if (!domainEntityAttributes.Any(x => x is RequiresNonNullValueForPersistenceAttribute) && !propertyAttributes.Any(x => x is TsNullAttribute))
                    {
                        throw new ArgumentException("Property " + modelType.FullName + "." + property.Name + " should have [TsNull]"); //  b/c domain Type is string and not [RequiresNonNullValueForPersistence]
                    }
                }

                var interfacesHavingProperty = GetInterfacesHavingProperty(property);

                if (property.PropertyType == typeof(string))
                {
                    if (!propertyAttributes.Any(x => x is ValidationTypeAttribute))
                    {
                        if (typeof(NamedConstant).IsAssignableFrom(domainEntityProperty.PropertyType))
                        {
                            if (!propertyAttributes.Any(x => x is ValidationTypeAttribute attribute && attribute.ValidationType == PropertyValueValidatorType.GetFor(FieldValidationType.NamedConstant).ValidatorTypeKey && attribute.TypeAssemblyQualifiedName == domainEntityProperty.PropertyType.AssemblyQualifiedName) &&
                                !propertyAttributes.Any(ShouldIgnoreNamedConstantValueCheck))
                            {
                                if (interfacesHavingProperty.Any())
                                {
                                    // prefer ValidationType attributes on the interface so it works for all inheriting classes
                                    var firstInterface = interfacesHavingProperty.First();
                                    throw new ArgumentException("Property " + firstInterface.FullName + "." + property.Name + " should have [ValidationType(typeof(" + domainEntityProperty.PropertyType.Name + "))]");
                                }

                                throw new ArgumentException("Property " + modelType.FullName + "." + property.Name + " should have [ValidationType(typeof(" + domainEntityProperty.PropertyType.Name + "))]");
                            }
                        }

                        if (domainEntityProperty.PropertyType == typeof(DateTime) || domainEntityProperty.PropertyType == typeof(DateTime?))
                        {
                            if (!propertyAttributes.Any(x => x is ValidationTypeAttribute attribute && attribute.ValidationType == PropertyValueValidatorType.GetFor(FieldValidationType.Date).ValidatorTypeKey))
                            {
                                if (interfacesHavingProperty.Any())
                                {
                                    // prefer ValidationType attributes on the interface so it works for all inheriting classes
                                    var firstInterface = interfacesHavingProperty.First();
                                    throw new ArgumentException("Property " + firstInterface.FullName + "." + property.Name + " should have [ValidationType(" + nameof(FieldValidationType) + "." + nameof(FieldValidationType.Date) + ")]");
                                }

                                throw new ArgumentException("Property " + modelType.FullName + "." + property.Name + " should have [ValidationType(" + nameof(FieldValidationType) + "." + nameof(FieldValidationType.Date) + ")]");
                            }
                        }

                        if (domainEntityProperty.PropertyType == typeof(decimal) || domainEntityProperty.PropertyType == typeof(decimal?))
                        {
                            if (!propertyAttributes.Any(x => x is ValidationTypeAttribute attribute && attribute.ValidationType == PropertyValueValidatorType.GetFor(FieldValidationType.DollarAmount).ValidatorTypeKey))
                            {
                                if (interfacesHavingProperty.Any())
                                {
                                    // prefer ValidationType attributes on the interface so it works for all inheriting classes
                                    var firstInterface = interfacesHavingProperty.First();
                                    throw new ArgumentException("Property " + firstInterface.FullName + "." + property.Name + " should have [ValidationType(" + nameof(FieldValidationType) + "." + nameof(FieldValidationType.DollarAmount) + ")]");
                                }

                                throw new ArgumentException("Property " + modelType.FullName + "." + property.Name + " should have [ValidationType(" + nameof(FieldValidationType) + "." + nameof(FieldValidationType.DollarAmount) + ")]");
                            }
                        }

                        if (property.Name.EndsWith("Email"))
                        {
                            if (!propertyAttributes.Any(x => x is ValidationTypeAttribute attribute && attribute.ValidationType == PropertyValueValidatorType.GetFor(FieldValidationType.Email).ValidatorTypeKey))
                            {
                                if (interfacesHavingProperty.Any())
                                {
                                    // prefer ValidationType attributes on the interface so it works for all inheriting classes
                                    var firstInterface = interfacesHavingProperty.First();
                                    throw new ArgumentException("Property " + firstInterface.FullName + "." + property.Name + " should have [ValidationType(" + nameof(FieldValidationType) + "." + nameof(FieldValidationType.Email) + ")]");
                                }

                                throw new ArgumentException("Property " + modelType.FullName + "." + property.Name + " should have [ValidationType(" + nameof(FieldValidationType) + "." + nameof(FieldValidationType.Email) + ")]");
                            }
                        }
                    }

                    if (domainEntityProperty.PropertyType == typeof(DateTime?) ||
                        domainEntityProperty.PropertyType == typeof(int?) ||
                        domainEntityProperty.PropertyType == typeof(decimal?))
                    {
                        if (!propertyAttributes.Any(x => x is TsNullAttribute) && !domainEntityAttributes.Any(x => x is RequiresNonNullValueForPersistenceAttribute))
                        {
                            throw new ArgumentException("Property " + modelType.FullName + "." + property.Name + " should have [TsNull]"); //  b/c domain Type is nullable
                        }
                    }
                }

                if ((property.PropertyType == typeof(string) || domainEntityProperty.PropertyType == typeof(int) || domainEntityProperty.PropertyType == typeof(int?)) && property.Name.EndsWith("Year"))
                {
                    if (!propertyAttributes.Any(x => x is ValidationTypeAttribute attribute && attribute.ValidationType == PropertyValueValidatorType.GetFor(FieldValidationType.Year).ValidatorTypeKey))
                    {
                        if (interfacesHavingProperty.Any())
                        {
                            // prefer ValidationType attributes on the interface so it works for all inheriting classes
                            var firstInterface = interfacesHavingProperty.First();
                            throw new ArgumentException("Property " + firstInterface.FullName + "." + property.Name + " should have [ValidationType(" + nameof(FieldValidationType) + "." + nameof(FieldValidationType.Year) + ")]");
                        }

                        throw new ArgumentException("Property " + modelType.FullName + "." + property.Name + " should have [ValidationType(" + nameof(FieldValidationType) + "." + nameof(FieldValidationType.Year) + ")]");
                    }
                }
            }
        }

        private static bool ShouldIgnoreTsNotNullCheck([CanBeNull] object x)
        {
            return (x as ValidationMapsToDomainObjectFieldAttribute)?.IgnoreShouldHaveTsNotNullCheck ?? false;
        }

        private static bool ShouldIgnoreNamedConstantValueCheck([CanBeNull] object x)
        {
            return (x as ValidationMapsToDomainObjectFieldAttribute)?.IgnoreNamedConstantValueCheck ?? false;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool ValidateNumericProperty([NotNull] PropertyInfo property, [NotNull] PropertyInfo domainEntityProperty, [CanBeNull] string content, [CanBeNull] out Alert alert)
        {
            if (content is null)
            {
                alert = null;
                return true; // not really numeric
            }

            var domainEntityAttributes = domainEntityProperty.GetAllCustomAttributesIncludingFromInterfaces();
            var attributes = property.GetAllCustomAttributesIncludingFromInterfaces();
            var requiresValueInRangeForPersistenceAttributes = domainEntityAttributes.Where(x => x is RequiresValueInRangeForPersistenceAttribute).Cast<RequiresValueInRangeForPersistenceAttribute>().ToList();
            if (!requiresValueInRangeForPersistenceAttributes.Any())
            {
                alert = null;
                return true; // no numeric validation
            }
            if (!int.TryParse(content, out var value))
            {
                alert = Alert.Failure("Cannot convert '" + content + "' to int.", 400);
                return false;
            }
            foreach (var rangeAttribute in requiresValueInRangeForPersistenceAttributes)
            {
                var minValue = rangeAttribute.MinValue;
                var maxValue = rangeAttribute.MaxValue;
                if (value >= minValue && value <= maxValue)
                {
                    continue;
                }
                    
                alert = Alert.Failure(GetFieldLabel(property, attributes) + " must be in the range " + minValue + "-" + maxValue + ".", 422);
                return false;
            }

            alert = null;
            return true;
        }

        [NotNull]
        private static string GetFieldRequiredMessage([NotNull] PropertyInfo property, [NotNull, ItemNotNull]  IList<Attribute> attributes)
        {
            if (attributes.FirstOrDefault(x => x is ValidationFieldRequiredMessageAttribute) is ValidationFieldRequiredMessageAttribute requiredMessageAttribute)
            {
                return requiredMessageAttribute.Message;
            }

            return GetFieldLabel(property, attributes) + " is required.";
        }

        [NotNull]
        private static string GetFieldLabel([NotNull] PropertyInfo property, [NotNull, ItemNotNull]  IList<Attribute> attributes)
        {
            if (attributes.FirstOrDefault(x => x is ValidationFieldLabelAttribute) is ValidationFieldLabelAttribute fieldLabelAttribute)
            {
                return fieldLabelAttribute.Label;
            }

            if (!property.Name.Substring(1).Any(char.IsUpper))
            {
                return property.Name;
            }

            var label = property.Name;
            foreach (var suffix in new[] { "Id", "Identifier", "Key", "Ids", "Keys" })
            {
                if (!label.EndsWith(suffix))
                {
                    continue;
                }

                label = label.Substring(0, label.Length - suffix.Length);
                break;
            }

            if (!label.Substring(1).Any(char.IsUpper))
            {
                return label;
            }

            // still has multiple words, i.e. DeadlineDate, TaxCodeYear
            // insert spaces before capital letters

            var firstChar = new []{label[0]};
            var restOfLabel = label.Skip(1)
                .SelectMany(GetNextLetter);
            return new string(firstChar.Concat(restOfLabel).ToArray());

            char[] GetNextLetter(char c)
            {
                return char.IsUpper(c) 
                        ? new [] {' ', c} 
                        : new [] { c };
            }
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool ValidateObjectProperty([NotNull] PropertyInfo property, [NotNull]  PropertyInfo domainEntityProperty, [CanBeNull] object content, [CanBeNull] out Alert alert)
        {
            var domainEntityAttributes = domainEntityProperty.GetAllCustomAttributesIncludingFromInterfaces();
            var attributes = property.GetAllCustomAttributesIncludingFromInterfaces();
            var hasTsNull = attributes.Any(x => x is TsNullAttribute);
            var hasIgnoreShouldHaveTsNotNullCheck = attributes.Any(ShouldIgnoreTsNotNullCheck);
            var hasRequiresNonNullForPersistence = domainEntityAttributes.Any(x => x is RequiresNonNullValueForPersistenceAttribute);
            var canBeNull = hasTsNull && (!hasRequiresNonNullForPersistence || hasIgnoreShouldHaveTsNotNullCheck);
            if (!canBeNull)
            {
                if (content is null)
                {
                    alert = Alert.Warning(GetFieldRequiredMessage(property, attributes), 422);
                    return false;
                }
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool ValidateStringProperty([NotNull] PropertyInfo property, [NotNull] PropertyInfo domainEntityProperty, [CanBeNull] string content, [CanBeNull] out Alert alert)
        {
            var attributes = property.GetAllCustomAttributesIncludingFromInterfaces();
            var canBeNull = attributes.Any(x => x is TsNullAttribute);
            if (!canBeNull)
            {
                if (content.IsNullOrEmpty(true))
                {
                    alert = Alert.Warning(GetFieldRequiredMessage(property, attributes), 422);
                    return false;
                }
            }

            var domainEntityAttributes = domainEntityProperty.GetAllCustomAttributesIncludingFromInterfaces();

            foreach (var minLengthAttribute in domainEntityAttributes.Where(x => x is TrimmedValueMinLengthAttribute).Cast<TrimmedValueMinLengthAttribute>())
            {
                var minLength = minLengthAttribute.MinLength;
                if (content is null || content.Length >= minLength)
                {
                    continue;
                }

                alert = Alert.Failure(GetFieldLabel(property, attributes) + " must be at least " + minLength + " characters long.", 422);
                return false;
            }

            foreach (var maxLengthAttribute in domainEntityAttributes.Where(x => x is TrimmedValueMaxLengthAttribute).Cast<TrimmedValueMaxLengthAttribute>())
            {
                var maxLength = maxLengthAttribute.MaxLength;
                if (content is null || content.Length <= maxLength)
                {
                    continue;
                }

                alert = Alert.Failure(GetFieldLabel(property, attributes) + " cannot be longer than " + maxLength + " characters.", 422);
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool ValidatePropertyWithStringValue([NotNull] PropertyInfo property, [CanBeNull] string content, [NotNull, ItemNotNull]  IList<Attribute> attributes, [CanBeNull] out Alert alert)
        {
            {
                var fieldLabel = GetFieldLabel(property, attributes);
                foreach (var validationTypeAttribute in attributes.Where(x => x is ValidationTypeAttribute).Cast<ValidationTypeAttribute>())
                {
                    var validationType = PropertyValueValidatorType.GetFor(validationTypeAttribute.ValidationType);
                    var namedConstantTypeName = validationTypeAttribute.TypeAssemblyQualifiedName;
                    if (!validationType.IsValid(content, namedConstantTypeName, fieldLabel, out alert))
                    {
                        if (alert.StatusCode == 404 && attributes.Any(x => x is ValidationIsNotPrimaryKeyForThisRequestAttribute))
                        {
                            alert.StatusCode = 422;
                        }
                        else if (alert.StatusCode == 422 && attributes.Any(x => x is ValidationIsPrimaryKeyForThisRequestAttribute))
                        {
                            alert.StatusCode = 404;
                        }
                        return false;
                    }
                }
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool ValidatePropertyWithIntListValue([NotNull] PropertyInfo property, [CanBeNull]  IList<int> listValues, [CanBeNull] out Alert alert)
        {
            var attributes = property.GetAllCustomAttributesIncludingFromInterfaces();
            var canBeNull = attributes.Any(x => x is TsNullAttribute);
            if (listValues is null)
            {
                if (!canBeNull)
                {
                    alert = Alert.Warning(GetFieldRequiredMessage(property, attributes), 422);
                    return false;
                }
            }
            else
            {
                var requiresNonEmptyList = attributes.FirstOrDefault(x => x is ValidationRequireNonEmptyAttribute);
                var fieldLabel = GetFieldLabel(property, attributes);
                if (listValues.Count == 0 && !(requiresNonEmptyList is null))
                {
                    alert = Alert.Warning("Select "+fieldLabel.PrefixWithAOrAn() + ".", 422);
                    return false;
                }

                foreach (var validationTypeAttribute in attributes.Where(x => x is ValidationTypeAttribute).Cast<ValidationTypeAttribute>())
                {
                    var validationType = PropertyValueValidatorType.GetFor(validationTypeAttribute.ValidationType);
                    var namedConstantTypeName = validationTypeAttribute.TypeAssemblyQualifiedName;
                    foreach (var listValue in listValues)
                    {
                        if (!validationType.IsValid(listValue.ToString(), namedConstantTypeName, fieldLabel, out alert))
                        {
                            return false;
                        }
                    }
                }
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool ValidatePropertyWithStringListValue([NotNull] PropertyInfo property, [CanBeNull, ItemCanBeNull] IList<string> listValues, [CanBeNull] out Alert alert)
        {
            var attributes = property.GetAllCustomAttributesIncludingFromInterfaces();
            var canBeNull = attributes.Any(x => x is TsNullAttribute);
            if (listValues is null)
            {
                if (!canBeNull)
                {
                    alert = Alert.Warning(GetFieldRequiredMessage(property, attributes), 422);
                    return false;
                }
            }
            else
            {
                var requiresNonEmptyList = attributes.FirstOrDefault(x => x is ValidationRequireNonEmptyAttribute);
                if (listValues.Count == 0 && !(requiresNonEmptyList is null))
                {
                    alert = Alert.Warning("Select "+GetFieldLabel(property, attributes).PrefixWithAOrAn() + ".", 422);
                    return false;
                }

                foreach (var validationTypeAttribute in attributes.Where(x => x is ValidationTypeAttribute).Cast<ValidationTypeAttribute>())
                {
                    var validationType = PropertyValueValidatorType.GetFor(validationTypeAttribute.ValidationType);
                    var namedConstantTypeName = validationTypeAttribute.TypeAssemblyQualifiedName;
                    foreach (var listValue in listValues)
                    {
                        if (listValue is null)
                        {
                            if (!canBeNull)
                            {
                                alert = Alert.Failure(GetFieldLabel(property, attributes) + " cannot contain null.", 422);
                                return false;
                            }
                            continue;
                        }

                        if (!validationType.IsValid(listValue, namedConstantTypeName, GetFieldLabel(property, attributes), out alert))
                        {
                            alert.StatusCode = 422; // invalid content instead of 404 because it is in a list
                            return false;
                        }
                    }
                }
            }

            alert = null;
            return true;
        }

        [NotNull]
        // ReSharper disable once ReturnTypeCanBeEnumerable.Local
        private static IList<Type> GetInterfacesHavingProperty([CanBeNull] PropertyInfo property)
        {
            if (property is null)
            {
                throw new ArgumentNullException(nameof(property));
            }

            var declaringType = property.DeclaringType;
            if (declaringType is null)
            {
                return new List<Type>();
            }
            var interfaces = declaringType.GetInterfaces().ToList();
            var matchingInterfaces = interfaces
                .Where(x => null != x.GetProperty(property.Name))
                .ToList();
            return matchingInterfaces;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool HasValidHoldKeys([CanBeNull, ItemNotNull] this IList<string> keys, [NotNull]  string fieldDescription, [CanBeNull] out Alert alert)
        {
            alert = null;
            if (keys is null)
            {
                return true;
            }
            var lookup = IoCUtility.GetInstance<IMediator>().Send(new GetUserSelectableHoldsOrderedByPriority.Request()).Result.ToDictionary(x => x.Key);
            foreach (var key in keys)
            {
                if (!lookup.ContainsKey(key))
                {
                    alert = Alert.Failure("'"+key+"' is not a valid "+ fieldDescription + ", options are: " + lookup.Keys.ToArray().CombineAsEnglishSentence(), 400);
                    return false;
                }
            }

            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool IsValidTime([CanBeNull] this string timeStr, [NotNull] string fieldDescription, [CanBeNull] out Alert alert)
        {
            alert = null;
            var result = timeStr.GetTime();
            if (!result.Item2.IsValid)
            {
                alert = Alert.Failure("'" + fieldDescription + "' is not a valid Time value - " + result.Item2.Errors, 422);
                return false;
            }

            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool IsValidYear([CanBeNull] this string yearStr, [NotNull] string fieldDescription, [CanBeNull] out Alert alert)
        {
            alert = null;
            var (year, yearAlert) = yearStr.TryGetYearOrAlert(fieldDescription);
            if (year is null)
            {
                alert = yearAlert;
                return false;
            }

            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool IsValidMonth([CanBeNull] this string monthStr, [NotNull]  string fieldDescription, [CanBeNull] out Alert alert)
        {
            alert = null;
            var (month, monthAlert) = monthStr.TryGetMonthOrAlert(fieldDescription);
            if (month is null)
            {
                alert = monthAlert;
                return false;
            }

            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool IsValidYearRange([CanBeNull] this string beginYearStr, [NotNull]  string beginYearFieldDescription, [CanBeNull] string endYearStr, [NotNull]  string endYearFieldDescription, [CanBeNull] out Alert alert)
        {
            alert = null;
            var startYear = beginYearStr.TryGetYear();
            if (startYear.HasValue)
            {
                var endYear = endYearStr.TryGetYear();
                if (endYear < startYear)
                {
                    alert = Alert.Failure(endYearFieldDescription + " cannot be before " + beginYearFieldDescription, 422);
                    return false;
                }
            }

            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool IsValidNamedConstantKey<T>([CanBeNull] this string key, [NotNull]  string fieldDescription, [CanBeNull] out Alert alert)
            where T : NamedConstant<T>
        {
            alert = null;
            if (!(NamedConstant<T>.GetFor(key) is null))
            {
                return true;
            }
            alert = Alert.GetIdInvalidForEnumAlert<T>(key??"", fieldDescription);
            return false;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public static bool HasValidNamedConstantKeys<T>([CanBeNull, ItemCanBeNull] this IList<string> keys, [NotNull]  string fieldDescription, [CanBeNull] out Alert alert)
            where T : NamedConstant<T>
        {
            alert = null;
            if (keys is null)
            {
                return true;
            }
            foreach (var key in keys)
            {
                if (!key.IsValidNamedConstantKey<T>(fieldDescription, out alert))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
