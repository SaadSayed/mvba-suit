using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Service.Mediator
{
    [UsedImplicitly]
    public class DataloadVerifyMappingTools : IDataloadVerifyMappingTools
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DataloadVerifyMappingTools(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public void MapMissingOtherCodes(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, List<ConvertedClientFileInfo.MissingCode> missingCodes, IHaveOtherUnhandledCodes model, ClientSharedFields clientSharedFields)
        {
            MapMissingCodesThatShareAFieldInTheClientFile(jurisdictionDataloadMappingCodes, missingCodes, model, clientSharedFields);
            foreach (var mappingCodeType in new[] { MappingCodeType.BankruptcyMappingCode, MappingCodeType.CancelIndicatorMappingCode, MappingCodeType.PaidIndicatorMappingCode, MappingCodeType.CommentMappingCode, MappingCodeType.HoldMappingCode, MappingCodeType.SuitCauseMappingCode })
            {
                if (clientSharedFields.CodeTypesThatComeFromTheSameClientField.Contains(mappingCodeType))
                {
                    continue; // already handled
                }

                MapMissingCodesForSpecificType(mappingCodeType, missingCodes, model, jurisdictionDataloadMappingCodes);
            }
        }

        public void MapMissingPropertyTypeCodes(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, List<ConvertedClientFileInfo.MissingCode> missingCodes, IHaveMissingPropertyTypeCodes model)
        {
            var missing = GetMatchingMissing(missingCodes, new[] { MappingCodeType.PropertyTypeMappingCode }, jurisdictionDataloadMappingCodes);

            var dropDownListModel = new DropDownListModel
            {
                Values = PropertyAccountType.GetAll()
                    .OrderBy(y => y.Description)
                    .ToKeyValue()
                    .ToList()
            };

            model.MissingPropertyTypeCodes = missing
                .Select(x => new CodeWithMappingOptionsModel
                {
                    Code = x.Key.EmptyToNull(true) ?? Constants.Dataload.EmptyCodeMarker,
                    Options = dropDownListModel,
                    AccountNumber = x.First().AccountNumber + (x.Count() > 1 ? " and " + (x.Count() - 1) + " other" + (x.Count() > 2 ? "s" : "") : "")
                })
                .ToList();
        }

        public void MapMissingSubjurisdictionCodes(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, List<ConvertedClientFileInfo.MissingCode> missingCodes, IHaveMissingSubjurisdictionCodes model, Jurisdiction jurisdiction)
        {
            var missing = GetMatchingMissing(missingCodes, new[] { MappingCodeType.SubjurisdictionMappingCode }, jurisdictionDataloadMappingCodes);

            var dropDownListModel = new DropDownListModel
            {
                Values = _mediator
                    .GetSubjurisdictionsInJurisdictionOrderedByContractSortName(jurisdiction?.JurisdictionCode)
                    .ToKeyValue(true)
                    .ToList()
            };

            model.MissingSubjurisdictionCodes = missing
                .Select(x => new CodeWithMappingOptionsModel
                {
                    Code = x.Key.EmptyToNull(true) ?? Constants.Dataload.EmptyCodeMarker,
                    Options = dropDownListModel,
                    AccountNumber = x.First().AccountNumber + (x.Count() > 1 ? " and " + (x.Count() - 1) + " other" + (x.Count() > 2 ? "s" : "") : "")
                })
                .ToList();
        }

        public void PopulateCommonModelFields(IDataloadVerifyModel model, Jurisdiction jurisdiction, ClientSoftwareType clientSoftwareType)
        {
            model.Jurisdiction = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request(jurisdiction, clientSoftwareType:clientSoftwareType)).Result;
            model.JurisdictionKey = jurisdiction?.Key;
            model.ClientSoftwareType = clientSoftwareType.Key;
            model.MappingCode = new DropDownListModel
            {
                Values = clientSoftwareType.GetMappingCodes.Select(x => new KeyValue(x.Key, x.Description)).ToList()
            };
        }

        private void MapMissingCodesThatShareAFieldInTheClientFile(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, IEnumerable<ConvertedClientFileInfo.MissingCode> missingCodes, IHaveOtherUnhandledCodes model, ClientSharedFields clientSharedFields)
        {
            var codeTypesThatComeFromASingleClientField = clientSharedFields.CodeTypesThatComeFromTheSameClientField;
            if (!codeTypesThatComeFromASingleClientField.Any())
            {
                return;
            }

            var missing = GetMatchingMissing(missingCodes, codeTypesThatComeFromASingleClientField, jurisdictionDataloadMappingCodes)
                .ToList();

            model.OtherUnhandledCodes.AddRange(missing
                .Select(x => new CodeWithMappingOptionsModel
                {
                    Code = x.Key.EmptyToNull(true) ?? Constants.Dataload.EmptyCodeMarker,
                    Options = new DropDownListModel
                    {
                        Values = x.Select(y => y.CodeType.Description).Distinct()
                            .OrderBy(y => y)
                            .Select(y => new KeyValue(y, y))
                            .ToList()
                    },
                    CancelIndicatorOptions = x.All(y => y.CodeType != MappingCodeType.CancelIndicatorMappingCode)
                        ? null
                        : _mediator.Send(new GetCancelIndicatorTypesDropDownList.Request()).Result,
                    HoldOptions = x.All(y => y.CodeType != MappingCodeType.HoldMappingCode)
                        ? null
                        : _mediator.Send(new GetHoldsDropDownList.Request()).Result,
                    PaidIndicatorOptions = x.All(y => y.CodeType != MappingCodeType.PaidIndicatorMappingCode)
                        ? null
                        : _mediator.Send(new GetPaidIndicatorTypesDropDownList.Request()).Result,
                    AccountNumber = x.First().AccountNumber + (x.Count() > 1 ? " and " + (x.Count() - 1) + " other" + (x.Count() > 2 ? "s" : "") : "")
                })
                .ToList());
            foreach (var item in model.OtherUnhandledCodes.Where(x => x.Options.Values.Count == 1))
            {
                // no choice so just select it
                item.Options.SelectedValue = item.Options.Values.First();
            }
        }

        private void MapMissingCodesForSpecificType(MappingCodeType mappingCodeType, IEnumerable<ConvertedClientFileInfo.MissingCode> missingCodes, IHaveOtherUnhandledCodes model, JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes)
        {
            var missing = GetMatchingMissing(missingCodes, new[] { mappingCodeType }, jurisdictionDataloadMappingCodes);

            var codeTypesDdl = new DropDownListModel
            {
                Values = new[] { mappingCodeType.Description }
                    .Select(x => new KeyValue(x, x))
                    .ToList()
            };
            codeTypesDdl.SelectedValue = codeTypesDdl.Values.First();

            model.OtherUnhandledCodes.AddRange(missing
                .Select(x => new CodeWithMappingOptionsModel
                {
                    Code = x.Key.EmptyToNull(true) ?? Constants.Dataload.EmptyCodeMarker,
                    Options = codeTypesDdl,
                    CancelIndicatorOptions = mappingCodeType != MappingCodeType.CancelIndicatorMappingCode
                        ? null
                        : _mediator.Send(new GetCancelIndicatorTypesDropDownList.Request()).Result,
                    HoldOptions = mappingCodeType != MappingCodeType.HoldMappingCode
                        ? null
                        : _mediator.Send(new GetHoldsDropDownList.Request()).Result,
                    PaidIndicatorOptions = mappingCodeType != MappingCodeType.PaidIndicatorMappingCode
                        ? null
                        : _mediator.Send(new GetPaidIndicatorTypesDropDownList.Request()).Result,
                    AccountNumber = x.First().AccountNumber + (x.Count() > 1 ? " and " + (x.Count() - 1) + " other" + (x.Count() > 2 ? "s" : "") : "")
                })
                .ToList());
        }

        private static IEnumerable<IGrouping<string, ConvertedClientFileInfo.MissingCode>> GetMatchingMissing(IEnumerable<ConvertedClientFileInfo.MissingCode> missingCodes, IEnumerable<MappingCodeType> mappingCodeTypes, JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes)
        {
            var codeMapLookup = mappingCodeTypes
                .ToDictionary(mappingCodeType => mappingCodeType, mappingCodeType => new DataloadMappingCodeGroup(mappingCodeType.GetDataMappingCodes(jurisdictionDataloadMappingCodes)));
            var missing = missingCodes
                .Where(x => codeMapLookup.ContainsKey(x.CodeType))
                .GroupBy(x => x.TheirCode)
                .Where(x => !x.Key.Trim().IsNullOrEmpty())
                .Where(x => !codeMapLookup[x.First().CodeType].IgnoredCodes.Contains(x.Key))
                .OrderBy(x => x.Key)
                .ToList();
            return missing;
        }
    }
}