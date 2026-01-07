using System;
using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Extensions
{
    public static class IEnumerableExtensions
    {
        public static IEnumerable<SuitCaseModel> KeepWhere(this IEnumerable<SuitCaseModel> caseModels, Func<TractModel, bool> condition)
        {
            foreach (var caseModel in caseModels)
            {
                var tracts = caseModel.Tracts.ToList();
                caseModel.Tracts.Clear();
                caseModel.Tracts.AddRange(tracts.Where(condition));
                if (caseModel.Tracts.Any())
                {
                    yield return caseModel;
                }
            }
        }

        public static IEnumerable<Subjurisdiction> ThatAreActiveClients(this IEnumerable<Subjurisdiction> subjurisdictions)
        {
            return subjurisdictions.Where(x => x.Active && x.IsClient && x.IsSelectForProcessing);
        }

        public static IEnumerable<Country> ThatAreSupportedByEfileTexas(this IEnumerable<Country> countries)
        {
            return countries.Where(x => x.IsSupportedByEFileTexas);
        }

        public static IEnumerable<KeyValue> ToKeyValue(this IEnumerable<DropDownListItemModel> items, bool selected = false, Func<DropDownListItemModel, bool> isSelected = null)
        {
            return items.Select(x => x.ToKeyValue(isSelected?.Invoke(x) ?? selected));
        }

        public static KeyValue ToKeyValue(this DropDownListItemModel item, bool selected = false, params Action<KeyValue>[] actions)
        {
            var keyValue = new KeyValue(item.Key, item.Value, selected);
            foreach (var action in actions)
            {
                action(keyValue);
            }

            return keyValue;
        }

        public static IEnumerable<KeyValue> ToKeyValue(this IEnumerable<RadioButtonListItemModel> items)
        {
            return items.Select(x => x.ToKeyValue(false));
        }

        public static IEnumerable<KeyValue> ToKeyValue(this IEnumerable<RadioButtonListItemModel> items, Func<RadioButtonListItemModel, bool> isSelected)
        {
            return items.Select(x => x.ToKeyValue(isSelected(x)));
        }

        private static KeyValue ToKeyValue(this RadioButtonListItemModel item, bool selected = false, params Action<KeyValue>[] actions)
        {
            var keyValue = new KeyValue(item.Key, item.Value, selected);
            foreach (var action in actions)
            {
                action(keyValue);
            }

            return keyValue;
        }

        public static IEnumerable<KeyValue> ToKeyValue(this IEnumerable<Subjurisdiction> subjurisdictions, bool includeCode = false)
        {
            return subjurisdictions.Select(x => new KeyValue(x.Id, x.Key, x.ContractSortName + (includeCode ? " (" + x.SubjurisdictionCode + ")" : "")));
        }

        public static IEnumerable<KeyValue> ToKeyValue(this IEnumerable<JurisdictionBTotalsBucketPriority> jurisdictionBTotalsBucketPriorities)
        {
            return jurisdictionBTotalsBucketPriorities.Select(x => new KeyValue(x.BTotalsBucketType.Key, x.BTotalsBucketType.Description));
        }

        public static IEnumerable<KeyValue> ToKeyValue(this IEnumerable<BankruptcyCourt> bankruptcyCourts)
        {
            return bankruptcyCourts
                .Select(x => x.District.ToDropDownListValue())
                .Distinct()
                .Select(x => new KeyValue(x, x));
        }

        public static IEnumerable<KeyValue> ToKeyValue(this IEnumerable<BatchListItemModel> batches)
        {
            return batches.Select(x => new KeyValue(x.Id, x.Name));
        }

        public static IEnumerable<KeyValue> ToKeyValue(this IEnumerable<PropertyAccountType> propertyAccountTypes, params string[] selectedKeys)
        {
            return propertyAccountTypes.Select(GetPropertyAccountTypesDropDownList.GetItem).Select(x => new KeyValue(x.Key, x.Value, selectedKeys.Contains(x.Key)));
        }

        public static IEnumerable<KeyValue> ToKeyValue(this IEnumerable<StateCourtForDropDownList> stateCourts)
        {
            return stateCourts.Select(x => new KeyValue(x.Id, x.Key, x.CourtDescription));
        }

        public static IEnumerable<KeyValue> ToKeyValue(this IEnumerable<RavenLetterTemplate> letterTemplates)
        {
            return letterTemplates.Select(x => new KeyValue(x.ControlNumber, x.Name));
        }

        private static KeyValue ToKeyValueMarkInactive(this RavenLetterTemplate ravenLetterTemplate)
        {
            return new KeyValue(ravenLetterTemplate.ControlNumber, ravenLetterTemplate.Name + (ravenLetterTemplate.Active ? "" : " (inactive)"));
        }

        public static IEnumerable<KeyValue> ToKeyValuesMarkInactive(this IEnumerable<RavenLetterTemplate> letterTemplates)
        {
            return letterTemplates.Select(ToKeyValueMarkInactive);
        }
    }
}