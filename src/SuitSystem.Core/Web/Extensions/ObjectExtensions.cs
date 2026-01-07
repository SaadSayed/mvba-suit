using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Core.Web.Extensions
{
    public static class ObjectExtensions
    {
        public static T MapToRequest<T>(this object source)
            where T : class, new()
        {
            var mapped = source.Map()
                .WithCustomConversion((from, to) => from == typeof(SemanticDropDownListModel) && to == typeof(DropDownListRequestModelHavingSelectedValueWithKey), MapSemanticDropDownListModelToDropDownListRequestModelHavingSelectedValueWithKey)
                .WithCustomConversion((from, to) => from == typeof(DropDownListModel) && to == typeof(DropDownListRequestModelHavingSelectedValueWithId), MapDropDownListModelToDropDownListRequestModelHavingSelectedValueWithId)
                .WithCustomConversion((from, to) => from == typeof(DropDownListModel) && to == typeof(DropDownListRequestModelHavingSelectedValueWithKey), MapDropDownListModelToDropDownListRequestModelHavingSelectedValueWithKey)
                .WithCustomConversion((from, to) => from == typeof(DropDownListModel) && to == typeof(DropDownListRequestModelHavingSelectedValueWithIdOrKey), MapDropDownListModelToDropDownListRequestModelHavingSelectedValueWithIdOrKey)
                .WithCustomConversion((from, to) => typeof(ReactListItem[]).IsAssignableFrom(from) && typeof(string[]).IsAssignableFrom(to), MapListOfReactListItemToListOfString)
                .WithCustomConversion((from, to) => typeof(IList<KeyValue>).IsAssignableFrom(from) && typeof(IList<SelectedValueWithId>).IsAssignableFrom(to), MapListOfKeyValueToListOfSelectedValueWithId)
                .WithCustomConversion((from, to) => typeof(IList<KeyValue>).IsAssignableFrom(from) && typeof(IList<SelectedValueWithIdAndSelected>).IsAssignableFrom(to), MapListOfKeyValueToListOfSelectedValueWithIdAndSelected)
                .WithCustomConversion((from, to) => typeof(IList<KeyValue>).IsAssignableFrom(from) && typeof(IList<SelectedValueWithKeyAndSelected>).IsAssignableFrom(to), MapListOfKeyValueToListOfSelectedValueWithKeyAndSelected)
                .WithCustomConversion((from, to) => typeof(IList<KeyValue>).IsAssignableFrom(from) && typeof(IList<Trinary>).IsAssignableFrom(to), MapListOfKeyValueToListOfTrinary)
                .WithCustomConversion((from, to) => typeof(IList<int>).IsAssignableFrom(from) && typeof(IList<string>).IsAssignableFrom(to), MapListOfIntToListOfString)
                .WithCustomConversion((from, to) => from == typeof(KeyValue) && to == typeof(SelectedValueWithKey), MapKeyValueToSelectedValueWithKey)
                .WithCustomConversion((from, to) => from == typeof(KeyValue) && to == typeof(SelectedValueWithIdOrKey), MapKeyValueToSelectedValueWithIdOrKey)
                .WithCustomConversion((from, to) => from == typeof(KeyValue) && to == typeof(SelectedValueWithId), MapKeyValueToSelectedValueWithId)
                .WithCustomConversion((from, to) => from == typeof(KeyValue) && to == typeof(SelectedValueWithIdAndSelected), MapKeyValueToSelectedValueWithIdAndSelected)
                .WithCustomConversion((from, to) => from == typeof(KeyValue) && to == typeof(SelectedValueWithKeyAndSelected), MapKeyValueToSelectedValueWithKeyAndSelected)
                .WithCustomConversion((from, to) => from == typeof(KeyValue) && to == typeof(Trinary), MapKeyValueToTrinary)
                .WithCustomConversion((from, to) => from == typeof(WorkingSetDetailsModel) && to == typeof(WorkingSetDetailsComponentModel), MapWorkingSetDetailsModelToWorkingSetDetailsComponentModel)
                .WithCustomConversion((from, to) => from == typeof(WorkingSetDetailsModel) && to == typeof(WorkingSetNameModel), MapWorkingSetDetailsModelToWorkingSetNameModel)
                .WithCustomConversion((from, to) => from == typeof(WorkingSetDetailsModel) && to == typeof(WorkingSetIdModel), MapWorkingSetDetailsModelToWorkingSetIdModel)
                .WithCustomConversion((from, to) => from == typeof(SemanticRadioButtonListModel) && to == typeof(RadioButtonListRequestModelHavingSelectedKey), MapSemanticRadioButtonListModelToRadioButtonListRequestModelHavingSelectedKey)
                .WithCustomConversion((from, to) => from == typeof(RadioButtonListModel) && to == typeof(RadioButtonListRequestModelHavingSelectedKey), MapRadioButtonListModelToRadioButtonListRequestModelHavingSelectedKey)
                .WithCustomConversion((from, to) => from == typeof(MultiSelectModel) && to == typeof(MultiSelectRequestModelHavingSelectedValuesWithId), MapMultiSelectModelToMultiSelectRequestModelHavingSelectedValuesWithId)
                .WithCustomConversion((from, to) => from == typeof(MultiSelectModel) && to == typeof(MultiSelectRequestModelHavingSelectedValuesWithKey), MapMultiSelectModelToMultiSelectRequestModelHavingSelectedValuesWithKey)
                .WithCustomConversion((from, to) => from == typeof(AngularUsAddressModel) && to == typeof(AddressRequestModel), MapAngularUsAddressModelToAddressRequestModel)
                .WithCustomConversion((from, to) => from == typeof(ReactUsAddressModel) && to == typeof(RequestUsAddressModel), MapReactUsAddressModelToRequestUsAddressModel)
                .WithCustomConversion((from, to) => from == typeof(ReactUsAddressModelWithCounty) && to == typeof(RequestUsAddressModelWithCounty), MapReactUsAddressModelWithCountyToRequestUsAddressModelWithCounty)
                .WithCustomConversion((from, to) => from == typeof(ReactGlobalAddressModel) && to == typeof(RequestGlobalAddressModel), MapReactGlobalAddressModelToRequestGlobalAddressModel)
                .WithCustomConversion((from, to) => from == typeof(ReactGlobalAddressModelWithCounty) && to == typeof(RequestGlobalAddressModelWithCounty), MapReactGlobalAddressModelWithCountyToRequestGlobalAddressModelWithCounty)
                .WithCustomConversion((from, to) => from == typeof(AddressResponseModel) && to == typeof(ReactUsAddressModel), MapAddressResponseModelToReactUsAddressModel)
                .WithCustomConversion((from, to) => from == typeof(ReactPhoneModel) && to == typeof(RequestPhoneModel), MapReactPhoneModelToRequestPhoneModel)
                .WithCustomConversion((from, to) => from == typeof(MobileHomeLienAngularModel) && to == typeof(MobileHomeLienRequestModel), MapMobileHomeLienModelToMobileHomeLienRequestModel)
                .WithCustomConversion((from, to) => from == typeof(ListItem) && to == typeof(string), MapListItemToString)
                .WithCustomConversion((from, to) => from == typeof(int) && to == typeof(string), MapIntToString)
                .WithCustomConversion((from, to) => from == typeof(int?) && to == typeof(string), MapNullableIntToString)
                .WithCustomConversion((from, to) => from == typeof(decimal) && to == typeof(string), MapDecimalToString)
                .WithCustomConversion((from, to) => from == typeof(decimal?) && to == typeof(string), MapNullableDecimalToString)
                .WithCustomConversion((from, to) => from == typeof(DateTime) && to == typeof(string), MapDateTimeToString)
                .WithCustomConversion((from, to) => from == typeof(DateTime?) && to == typeof(string), MapNullableDateTimeToString)
                .WithCustomConversion((from, to) => from == typeof(DocumentGenerationAngularModel) && to == typeof(DocumentGenerationRequestComponentModel), MapDocumentGenerationModel2ToDocumentGenerationRequestComponentModel)
                .WithCustomConversion((from, to) => from == typeof(SettingCase2) && to == typeof(SettingCaseComponentModel), MapSettingCase2ToSettingCaseComponentModel)
                .WithCustomConversion((from, to) => from == typeof(SettingFilterModel) && to == typeof(SettingFilterComponentModel), MapSettingFilterModelToSettingFilterComponentModel)
                .WithCustomConversion((from, to) => from == typeof(SaleFilterModel) && to == typeof(SaleFilterComponentModel), MapSaleFilterModelToSaleFilterComponentModel)
                .WithCustomConversion((from, to) => from == typeof(JudgmentCase2) && to == typeof(SelectedValueWithId), MapJudgmentCase2ToSelectedValueWithId)
                .WithCustomConversion((from, to) => from == typeof(KeyAndDescriptionReactModel) && to == typeof(string), MapKeyAndDescriptionReactModelToString)
                .WithCustomConversion((from, to) => typeof(IList<OrderedCaseModel>).IsAssignableFrom(from) && typeof(IList<SelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber>).IsAssignableFrom(to), MapListOfOrderedCaseModelToListOfSelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber)
                .WithCustomConversion((from, to) => typeof(IList<LetterDefendantModel>).IsAssignableFrom(from) && typeof(IList<SelectedValueWithIdAndSelected>).IsAssignableFrom(to), MapListOfLetterDefendantModelToListOfSelectedValueWithIdAndSelected)
                .WithCustomConversion((from, to) => typeof(IList<SettingCase2>).IsAssignableFrom(from) && typeof(IList<SettingCaseComponentModel>).IsAssignableFrom(to), MapListOfSettingCase2ToListOfSettingCaseComponentModel)
                .WithCustomConversion((from, to) => typeof(IList<JudgmentCase2>).IsAssignableFrom(from) && typeof(IList<SelectedValueWithId>).IsAssignableFrom(to), MapListOfJudgmentCase2ToListOfSelectedValueWithId)
                .WithCustomConversion((from, to) => typeof(IList<KeyAndDescriptionReactModel>).IsAssignableFrom(from) && typeof(IList<string>).IsAssignableFrom(to), MapListOfKeyAndDescriptionReactModelToListOfString)
                .To<T>();
            return mapped;
        }

        private static DropDownListRequestModelHavingSelectedValueWithKey MapSemanticDropDownListModelToDropDownListRequestModelHavingSelectedValueWithKey([CanBeNull] object value)
        {
            var result = new DropDownListRequestModelHavingSelectedValueWithKey();
            if (value is null)
            {
                return result;
            }

            var semanticDropDownListModel = (SemanticDropDownListModel)value;
            result.SelectedValue = semanticDropDownListModel.SelectedValue;
            return result;
        }

        private static DropDownListRequestModelHavingSelectedValueWithId MapDropDownListModelToDropDownListRequestModelHavingSelectedValueWithId([CanBeNull] object value)
        {
            var result = new DropDownListRequestModelHavingSelectedValueWithId();
            if (value is null)
            {
                return result;
            }

            var dropDownListModel = (DropDownListModel)value;
            if (!(dropDownListModel.SelectedValue is null))
            {
                result.SelectedValue = new SelectedValueWithId { Id = dropDownListModel.SelectedValue.Id };
            }

            return result;
        }

        private static DropDownListRequestModelHavingSelectedValueWithIdOrKey MapDropDownListModelToDropDownListRequestModelHavingSelectedValueWithIdOrKey([CanBeNull] object value)
        {
            var result = new DropDownListRequestModelHavingSelectedValueWithIdOrKey();
            if (value is null)
            {
                return result;
            }

            var dropDownListModel = (DropDownListModel)value;
            if (!(dropDownListModel.SelectedValue is null))
            {
                result.SelectedValue = new SelectedValueWithIdOrKey
                {
                    Id = dropDownListModel.SelectedValue.Id,
                    Key = dropDownListModel.SelectedValue.Key
                };
            }

            return result;
        }

        private static DropDownListRequestModelHavingSelectedValueWithKey MapDropDownListModelToDropDownListRequestModelHavingSelectedValueWithKey([CanBeNull] object value)
        {
            var result = new DropDownListRequestModelHavingSelectedValueWithKey();
            if (value is null)
            {
                return result;
            }

            var dropDownListModel = (DropDownListModel)value;
            if (!(dropDownListModel.SelectedValue is null))
            {
                result.SelectedValue = new SelectedValueWithKey { Key = dropDownListModel.SelectedValue.Key };
            }

            return result;
        }

        private static string[] MapListOfReactListItemToListOfString([CanBeNull] object value)
        {
            if (value is null)
            {
                return Array.Empty<string>();
            }

            var result = new List<string>();
            var keyValues = (ReactListItem[])value;
            result.AddRange(keyValues.Select(MapReactListItemToString));
            return result.ToArray();
        }

        private static List<SelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber> MapListOfOrderedCaseModelToListOfSelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber([CanBeNull] object value)
        {
            var result = new List<SelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber>();
            if (value is null)
            {
                return result;
            }

            var orderedCaseModels = (IList<OrderedCaseModel>)value;
            result.AddRange(orderedCaseModels.Select(MapOrderedCaseModelToSelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber));
            return result;
        }

        private static List<SelectedValueWithIdAndSelected> MapListOfLetterDefendantModelToListOfSelectedValueWithIdAndSelected([CanBeNull] object value)
        {
            var result = new List<SelectedValueWithIdAndSelected>();
            if (value is null)
            {
                return result;
            }

            var letterDefendantModels = (IList<LetterDefendantModel>)value;
            result.AddRange(letterDefendantModels.Select(MapLetterDefendantModelToSelectedValueWithIdAndSelected));
            return result;
        }

        private static List<SettingCaseComponentModel> MapListOfSettingCase2ToListOfSettingCaseComponentModel([CanBeNull] object value)
        {
            var result = new List<SettingCaseComponentModel>();
            if (value is null)
            {
                return result;
            }

            var letterDefendantModels = (IList<SettingCase2>)value;
            result.AddRange(letterDefendantModels.Select(MapSettingCase2ToSettingCaseComponentModel));
            return result;
        }
        private static List<SelectedValueWithId> MapListOfJudgmentCase2ToListOfSelectedValueWithId([CanBeNull] object value)
        {
            var result = new List<SelectedValueWithId>();
            if (value is null)
            {
                return result;
            }

            var letterDefendantModels = (IList<JudgmentCase2>)value;
            result.AddRange(letterDefendantModels.Select(MapJudgmentCase2ToSelectedValueWithId));
            return result;
        }
        private static List<string> MapListOfKeyAndDescriptionReactModelToListOfString([CanBeNull] object value)
        {
            var result = new List<string>();
            if (value is null)
            {
                return result;
            }

            var models = (IList<KeyAndDescriptionReactModel>)value;
            result.AddRange(models.Select(MapKeyAndDescriptionReactModelToString));
            return result;
        }
        
        private static List<SelectedValueWithId> MapListOfKeyValueToListOfSelectedValueWithId([CanBeNull] object value)
        {
            var result = new List<SelectedValueWithId>();
            if (value is null)
            {
                return result;
            }

            var keyValues = (IList<KeyValue>)value;
            result.AddRange(keyValues.Select(MapKeyValueToSelectedValueWithId));
            return result;
        }

        private static List<SelectedValueWithKey> MapListOfKeyValueToListOfSelectedValueWithKey([CanBeNull] object value)
        {
            var result = new List<SelectedValueWithKey>();
            if (value is null)
            {
                return result;
            }

            var keyValues = (IList<KeyValue>)value;
            result.AddRange(keyValues.Select(MapKeyValueToSelectedValueWithKey));
            return result;
        }

        private static SelectedValueWithId MapKeyValueToSelectedValueWithId([CanBeNull] object value)
        {
            var result = new SelectedValueWithId();
            if (value is null)
            {
                return result;
            }

            var keyValue = (KeyValue)value;
            result.Id = keyValue.Id;
            return result;
        }

        private static SelectedValueWithId MapJudgmentCase2ToSelectedValueWithId([CanBeNull] object value)
        {
            var result = new SelectedValueWithId();
            if (value is null)
            {
                return result;
            }

            var keyValue = (JudgmentCase2)value;
            result.Id = keyValue.Id;
            return result;
        }

        [CanBeNull]
        public static string MapKeyAndDescriptionReactModelToString([CanBeNull] object value)
        {
            if (value is null)
            {
                return null;
            }

            var keyValue = (KeyAndDescriptionReactModel)value;
            var result = keyValue.Key.EmptyToNull();
            return result;
        }

        private static SelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber MapOrderedCaseModelToSelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber([CanBeNull] object value)
        {
            var result = new SelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber();
            if (value is null)
            {
                return result;
            }

            var orderedCaseModel = (OrderedCaseModel)value;
            result.Id = orderedCaseModel.Id;
            result.InterventionAmendNumber = orderedCaseModel.InterventionAmendNumber;
            result.PetitionAmendNumber = orderedCaseModel.PetitionAmendNumber;
            return result;
        }

        private static SelectedValueWithIdAndSelected MapLetterDefendantModelToSelectedValueWithIdAndSelected([CanBeNull] object value)
        {
            var result = new SelectedValueWithIdAndSelected();
            if (value is null)
            {
                return result;
            }

            var letterDefendantModel = (LetterDefendantModel)value;
            result.Id = letterDefendantModel.Id;
            result.Selected = letterDefendantModel.Selected;
            return result;
        }

        private static string MapReactListItemToString([CanBeNull] object value)
        {
            var result = "";
            if (value is null)
            {
                return result;
            }

            var keyValue = (ReactListItem)value;
            result = keyValue.Id;
            return result;
        }

        private static SelectedValueWithIdOrKey MapKeyValueToSelectedValueWithIdOrKey([CanBeNull] object value)
        {
            var result = new SelectedValueWithIdOrKey();
            if (value is null)
            {
                return result;
            }

            var keyValue = (KeyValue)value;
            result.Id = keyValue.Id;
            result.Key = keyValue.Key;
            return result;
        }

        private static SelectedValueWithKey MapKeyValueToSelectedValueWithKey([CanBeNull] object value)
        {
            var result = new SelectedValueWithKey();
            if (value is null)
            {
                return result;
            }

            var keyValue = (KeyValue)value;
            result.Key = keyValue.Key;
            return result;
        }

        private static List<Trinary> MapListOfKeyValueToListOfTrinary([CanBeNull] object value)
        {
            var result = new List<Trinary>();
            if (value is null)
            {
                return result;
            }

            var keyValues = (List<KeyValue>)value;
            result.AddRange(keyValues.Select(MapKeyValueToTrinary));
            return result;
        }

        private static List<string> MapListOfIntToListOfString([CanBeNull] object value)
        {
            var result = new List<string>();
            if (value is null)
            {
                return result;
            }

            var ids = (List<int>)value;
            result.AddRange(ids.Select(x=>x.ToString()));
            return result;
        }

        private static List<SelectedValueWithKeyAndSelected> MapListOfKeyValueToListOfSelectedValueWithKeyAndSelected([CanBeNull] object value)
        {
            var result = new List<SelectedValueWithKeyAndSelected>();
            if (value is null)
            {
                return result;
            }

            var keyValues = (List<KeyValue>)value;
            result.AddRange(keyValues.Select(MapKeyValueToSelectedValueWithKeyAndSelected));
            return result;
        }

        private static List<SelectedValueWithIdAndSelected> MapListOfKeyValueToListOfSelectedValueWithIdAndSelected([CanBeNull] object value)
        {
            var result = new List<SelectedValueWithIdAndSelected>();
            if (value is null)
            {
                return result;
            }

            var keyValues = (List<KeyValue>)value;
            result.AddRange(keyValues.Select(MapKeyValueToSelectedValueWithIdAndSelected));
            return result;
        }

        private static SelectedValueWithIdAndSelected MapKeyValueToSelectedValueWithIdAndSelected([CanBeNull] object value)
        {
            var result = new SelectedValueWithIdAndSelected();
            if (value is null)
            {
                return result;
            }

            var keyValue = (KeyValue)value;
            result.Id = keyValue.Id;
            result.Selected = keyValue.Selected;
            return result;
        }

        private static SelectedValueWithKeyAndSelected MapKeyValueToSelectedValueWithKeyAndSelected([CanBeNull] object value)
        {
            var result = new SelectedValueWithKeyAndSelected();
            if (value is null)
            {
                return result;
            }

            var keyValue = (KeyValue)value;
            result.Key = keyValue.Key;
            result.Selected = keyValue.Selected;
            return result;
        }

        private static Trinary MapKeyValueToTrinary([CanBeNull] object value)
        {
            var result = new Trinary();
            if (value is null)
            {
                return result;
            }

            var keyValue = (KeyValue)value;
            result.Key = keyValue.Key;
            result.Selected = keyValue.Selected;
            result.Disabled = keyValue.Disabled;
            return result;
        }

        private static string MapIntToString([NotNull] object value)
        {
            var intId = (int)value;
            return intId.ToString();
        }

        private static string MapNullableIntToString([CanBeNull] object value)
        {
            var intId = (int?)value;
            if (!intId.HasValue)
            {
                return null;
            }
            return intId.ToString();
        }

        private static string MapDecimalToString([NotNull] object value)
        {
            var intId = (decimal)value;
            return intId.ToString();
        }

        private static string MapNullableDecimalToString([CanBeNull] object value)
        {
            var intId = (decimal?)value;
            if (!intId.HasValue)
            {
                return null;
            }
            return intId.ToString();
        }

        private static string MapDateTimeToString([NotNull] object value)
        {
            var dateTime = (DateTime)value;
            return dateTime.ToString();
        }

        private static string MapNullableDateTimeToString([CanBeNull] object value)
        {
            var dateTime = (DateTime?)value;
            if (!dateTime.HasValue)
            {
                return null;
            }
            return dateTime.ToString();
        }

        private static DocumentGenerationRequestComponentModel MapDocumentGenerationModel2ToDocumentGenerationRequestComponentModel([CanBeNull] object value)
        {
            if (value is null)
            {
                return new DocumentGenerationRequestComponentModel();
            }
            var source = (DocumentGenerationAngularModel)value;

            var mapped = source.MapTo<DocumentGenerationRequestComponentModel>();
            return mapped;
        }

        private static SettingCaseComponentModel MapSettingCase2ToSettingCaseComponentModel([CanBeNull] object value)
        {
            if (value is null)
            {
                return new SettingCaseComponentModel();
            }
            var source = (SettingCase2)value;

            var mapped = source.MapTo<SettingCaseComponentModel>();
            mapped.Id = source.Id.ToString();
            return mapped;
        }

        private static SettingFilterComponentModel MapSettingFilterModelToSettingFilterComponentModel([CanBeNull] object value)
        {
            if (value is null)
            {
                return new SettingFilterComponentModel();
            }
            var source = (SettingFilterModel)value;

            var mapped = source.MapTo<SettingFilterComponentModel>();
            return mapped;
        }
        private static SaleFilterComponentModel MapSaleFilterModelToSaleFilterComponentModel([CanBeNull] object value)
        {
            if (value is null)
            {
                return new SaleFilterComponentModel();
            }
            var source = (SaleFilterModel)value;

            var mapped = source.MapTo<SaleFilterComponentModel>();
            return mapped;
        }

        private static WorkingSetNameModel MapWorkingSetDetailsModelToWorkingSetNameModel([CanBeNull] object value)
        {
            var result = new WorkingSetNameModel();
            if (value is null)
            {
                return result;
            }

            var source = (WorkingSetDetailsModel)value;
            result.WorkingSetName = source.WorkingSetName;
            return result;
        }

        private static WorkingSetDetailsComponentModel MapWorkingSetDetailsModelToWorkingSetDetailsComponentModel([CanBeNull] object value)
        {
            var result = new WorkingSetDetailsComponentModel();
            if (value is null)
            {
                return result;
            }

            var source = (WorkingSetDetailsModel)value;
            result.WorkingSetName = source.WorkingSetName ?? "";
            result.IsInMyWorkingSet = source.IsInMyWorkingSet;
            result.Id = source.Id.ToString();
            return result;
        }

        private static WorkingSetIdModel MapWorkingSetDetailsModelToWorkingSetIdModel([CanBeNull] object value)
        {
            var result = new WorkingSetIdModel();
            if (value is null)
            {
                return result;
            }

            var source = (WorkingSetDetailsModel)value;
            result.Id = source.Id;
            return result;
        }

        private static RadioButtonListRequestModelHavingSelectedKey MapSemanticRadioButtonListModelToRadioButtonListRequestModelHavingSelectedKey([CanBeNull] object value)
        {
            var result = new RadioButtonListRequestModelHavingSelectedKey();
            if (value is null)
            {
                return result;
            }

            var source = (SemanticRadioButtonListModel)value;
            result.SelectedKey = source.SelectedKey;
            return result;
        }

        private static RadioButtonListRequestModelHavingSelectedKey MapRadioButtonListModelToRadioButtonListRequestModelHavingSelectedKey([CanBeNull] object value)
        {
            var result = new RadioButtonListRequestModelHavingSelectedKey();
            if (value is null)
            {
                return result;
            }

            var source = (RadioButtonListModel)value;
            result.SelectedKey = source.SelectedKey;
            return result;
        }

        private static MultiSelectRequestModelHavingSelectedValuesWithKey MapMultiSelectModelToMultiSelectRequestModelHavingSelectedValuesWithKey([CanBeNull] object value)
        {
            var result = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            if (value is null)
            {
                return result;
            }

            var source = (MultiSelectModel)value;
            result.SelectedValues = MapListOfKeyValueToListOfSelectedValueWithKey(source.SelectedValues);
            return result;
        }

        private static MultiSelectRequestModelHavingSelectedValuesWithId MapMultiSelectModelToMultiSelectRequestModelHavingSelectedValuesWithId([CanBeNull] object value)
        {
            var result = new MultiSelectRequestModelHavingSelectedValuesWithId();
            if (value is null)
            {
                return result;
            }

            var source = (MultiSelectModel)value;
            result.SelectedValues = MapListOfKeyValueToListOfSelectedValueWithId(source.SelectedValues);
            return result;
        }

        private static AddressRequestModel MapAngularUsAddressModelToAddressRequestModel([CanBeNull] object value)
        {
            var result = new AddressRequestModel();
            if (value is null)
            {
                return result;
            }

            var source = (AngularUsAddressModel)value;
            result = source.MapToRequest<AddressRequestModel>();
            return result;
        }

        private static RequestUsAddressModel MapReactUsAddressModelToRequestUsAddressModel([CanBeNull] object value)
        {
            var result = new RequestUsAddressModel();
            if (value is null)
            {
                return result;
            }

            var source = (ReactUsAddressModel)value;
            result = new RequestUsAddressModel
            {
                CareOf = source.CareOf,
                Street = source.Street,
                City = source.City,
                StateKey = source.State.Key,
                ZipCode = source.ZipCode,
                ZipPlus = source.ZipPlus
            };
            return result;
        }

        private static RequestUsAddressModelWithCounty MapReactUsAddressModelWithCountyToRequestUsAddressModelWithCounty([CanBeNull] object value)
        {
            var result = new RequestUsAddressModelWithCounty();
            if (value is null)
            {
                return result;
            }

            var source = (ReactUsAddressModelWithCounty)value;
            result = new RequestUsAddressModelWithCounty
            {
                CareOf = source.CareOf,
                Street = source.Street,
                City = source.City,
                StateKey = source.State.Key,
                ZipCode = source.ZipCode,
                ZipPlus = source.ZipPlus,
                CountyName = source.CountyName
            };
            return result;
        }

        private static RequestGlobalAddressModel MapReactGlobalAddressModelToRequestGlobalAddressModel([CanBeNull] object value)
        {
            var result = new RequestGlobalAddressModel();
            if (value is null)
            {
                return result;
            }

            var source = (ReactGlobalAddressModel)value;
            result = new RequestGlobalAddressModel
            {
                CareOf = source.CareOf,
                Street = source.Street,
                City = source.City,
                StateKey = source.State.Key,
                ZipCode = source.ZipCode,
                ZipPlus = source.ZipPlus,
                CountryKey = source.Country.Key,
                CountryName = source.CountryName,
                PostalCode = source.PostalCode,
            };
            return result;
        }

        private static RequestGlobalAddressModelWithCounty MapReactGlobalAddressModelWithCountyToRequestGlobalAddressModelWithCounty([CanBeNull] object value)
        {
            var result = new RequestGlobalAddressModelWithCounty();
            if (value is null)
            {
                return result;
            }

            var source = (ReactGlobalAddressModelWithCounty)value;
            result = new RequestGlobalAddressModelWithCounty
            {
                CareOf = source.CareOf,
                Street = source.Street,
                City = source.City,
                StateKey = source.State.Key,
                ZipCode = source.ZipCode,
                ZipPlus = source.ZipPlus,
                CountryKey = source.Country.Key,
                CountryName = source.CountryName,
                PostalCode = source.PostalCode,
                CountyName = source.CountyName
            };
            return result;
        }

        private static ReactUsAddressModel MapAddressResponseModelToReactUsAddressModel([CanBeNull] object value)
        {
            var result = new ReactUsAddressModel();
            if (value is null)
            {
                return result;
            }

            var source = (AddressResponseModel)value;
            result = source.MapToRequest<ReactUsAddressModel>();
            result.State = new KeyAndDescriptionReactModel(State.GetFor(source.SelectedState));
            return result;
        }

        private static RequestPhoneModel MapReactPhoneModelToRequestPhoneModel([CanBeNull] object value)
        {
            var result = new RequestPhoneModel();
            if (value is null)
            {
                return result;
            }

            var source = (ReactPhoneModel)value;
            result = new RequestPhoneModel
            {
                Number = source.Number,
                Extension = source.Extension
            };
            return result;
        }

        private static MobileHomeLienRequestModel MapMobileHomeLienModelToMobileHomeLienRequestModel([CanBeNull] object value)
        {
            var result = new MobileHomeLienRequestModel();
            if (value is null)
            {
                return result;
            }

            var source = (MobileHomeLienAngularModel)value;
            result = source.MapToRequest<MobileHomeLienRequestModel>();
            return result;
        }

        private static string MapListItemToString([CanBeNull] object value)
        {
            if (value is null)
            {
                return null;
            }

            var source = (ListItem)value;
            var result = source.Identifier;
            return result;
        }
    }
}