using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class ListJurisdictionDataloadMapperCodesAngular : RequestHandler<ListJurisdictionDataloadMapperCodesAngular.Request, JurisdictionDataloadMapperCodeListModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ListJurisdictionDataloadMapperCodesAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private JurisdictionDataloadMapperCodeListModel List(Jurisdiction jurisdiction, ClientSoftwareType clientSoftwareMappingType, MappingCodeType selectedMappingCode)
        {

            var model = new JurisdictionDataloadMapperCodeListModel
            {
                Jurisdiction = $"{jurisdiction.JurisdictionCode}: {jurisdiction.ContractSortName}",
                JurisdictionId = jurisdiction.Id,
                JurisdictionKey = jurisdiction.Key,
                Id = $"{jurisdiction.Key}_{selectedMappingCode.Key}",
                MappingCode = new DropDownListModel
                {
                    Values = clientSoftwareMappingType.GetMappingCodes.Select(x => new KeyValue(x.Key, x.Description)).ToList(),
                    SelectedValue = new KeyValue(selectedMappingCode.Key, selectedMappingCode.Description)
                },
                StringMatchType = _mediator.Send(new GetStringMatchTypesDropDownList.Request()).Result,
                HasStringMatchType = clientSoftwareMappingType.HasStringMatchType,
                ClientSoftwareType = clientSoftwareMappingType.Key,
                NewItem = new JurisdictionDataloadMapperCodeNewItemModel()
            };
            var validations = _validationService.For<JurisdictionDataloadMapperCodeEditItemModel>().GetValidations(model.NewItem);
            model.NewItem.Validation = new ValidationModel(validations);

            if (selectedMappingCode == MappingCodeType.PropertyTypeMappingCode)
            {
                foreach (var property in model.NewItem.Validation.Properties)
                {
                    if (property.Property == Reflection.GetPropertyName((JurisdictionDataloadMapperCodeEditItemModel x) => x.TheirCode))
                    {
                        property.Rules.MaxLength = 5;
                    }
                }
            }

            var ourCodeOptions = selectedMappingCode.GetOurCodeOptions(_mediator, jurisdiction.Key);
            if (!(ourCodeOptions is null))
            {
                model.OurCodeOptions = new DropDownListModel
                {
                    Values = ourCodeOptions
                };
                model.HasOurCodeOptions = true;
                if (selectedMappingCode == MappingCodeType.SubjurisdictionMappingCode)
                {
                    model.OurOtherCodeOptions = new DropDownListModel
                    {
                        Values = ourCodeOptions
                    };
                }
            }

            if (!model.HasOurCodeOptions)
            {
                model.NewItem.Validation.Properties = model.NewItem.Validation.Properties.Where(x => x.Property != Reflection.GetPropertyName((JurisdictionDataloadMapperCodeEditItemModel y) => y.OurCodeOption)).ToList();
            }

            if (!clientSoftwareMappingType.HasStringMatchType)
            {
                model.NewItem.StringMatchType = GetStringMatchTypesDropDownList.GetItem(StringMatchType.Is);
            }

            var mappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(jurisdiction.Key);
            model.Items = selectedMappingCode.GetDataMappingCodes(mappingCodes)
                .Select(x =>
                {
                    // due to a previous bug, the stored "code" could actually be the description with code
                    // if so, replace it with the code
                    var ourCode = ourCodeOptions?.FirstOrDefault(y => y.Value == x.OurCode || y.Key == x.OurCode);
                    var ourOtherCode = ourCodeOptions?.FirstOrDefault(y => y.Value == x.OurOtherCode || y.Key == x.OurOtherCode);

                    var listItemModel = new JurisdictionDataloadMapperCodeListItemModel
                    {
                        Id = DataloadMappingCode.GetDataloadMappingCodeId(jurisdiction.Key, selectedMappingCode.Key, x.OurCode, x.TheirCode),
                        Comment = x.Comment,
                        OurCode = ourCode,
                        OurOtherCode = ourOtherCode,
                        Ignored = x.Ignore ? "Yes" : "",
                        TheirCode = x.TheirCode,
                        OriginalTheirCode = x.TheirCode,
                        StringMatchType = x.MatchType.Description,
                        LastUsed = x.LastUsed.DisplayAs_9_23_1976()
                    };
                    return listItemModel;
                })
                .OrderBy(x => x.TheirCode)
                .ToList();

            model.EditItems = selectedMappingCode.GetDataMappingCodes(mappingCodes)
                .Select(x =>
                {
                    var ourCode = x.OurCode;
                    {
                        // due to a previous bug, the stored "code" could actually be the description with code
                        // if so, replace it with the code
                        var match = ourCodeOptions?.FirstOrDefault(y => y.Value == x.OurCode);
                        if (!(match is null))
                        {
                            ourCode = match.Key;
                        }
                    }
                    var ourOtherCode = x.OurOtherCode;
                    {
                        // due to a previous bug, the stored "code" could actually be the description with code
                        // if so, replace it with the code
                        var match = ourCodeOptions?.FirstOrDefault(y => y.Value == x.OurOtherCode);
                        if (!(match is null))
                        {
                            ourOtherCode = match.Key;
                        }
                    }

                    var editModel = new JurisdictionDataloadMapperCodeEditItemModel();
                    editModel.Id = DataloadMappingCode.GetDataloadMappingCodeId(jurisdiction.Key, selectedMappingCode.Key, x.OurCode, x.TheirCode);
                    editModel.Comment = x.Comment;
                    editModel.OurCode = ourCode;
                    editModel.OurOtherCode = ourOtherCode;
                    editModel.Ignore = x.Ignore;
                    editModel.OurCodeOption = !(model.OurCodeOptions is null) ? model.OurCodeOptions.Values.FirstOrDefault(y => y.Key == ourCode) : new KeyValue();
                    editModel.OurOtherCodeOption = !(model.OurOtherCodeOptions is null) ? model.OurOtherCodeOptions.Values.FirstOrDefault(y => y.Key == ourOtherCode) : new KeyValue();
                    editModel.StringMatchType = model.StringMatchType.Values.FirstOrDefault(y => y.Key == x.MatchType.Key);
                    editModel.TheirCode = x.TheirCode;
                    editModel.OriginalTheirCode = x.TheirCode;
                    editModel.LastUsed = x.LastUsed.DisplayAs_9_23_1976();
                    validations = _validationService.For<JurisdictionDataloadMapperCodeEditItemModel>().GetValidations(editModel);
                    if (!model.HasOurCodeOptions)
                    {
                        validations = validations.Where(y => y.Property != Reflection.GetPropertyName((JurisdictionDataloadMapperCodeEditItemModel z) => z.OurCodeOption)).ToList();
                    }

                    editModel.Validation = new ValidationModel(validations);
                    return editModel;
                })
                .OrderBy(x => x.TheirCode)
                .ToList();

            return model;
        }

        protected override JurisdictionDataloadMapperCodeListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new JurisdictionDataloadMapperCodeListModel
                {
                    Alert = alert
                };
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.JurisdictionKey); // checked

            var clientSoftwareMappingType = ClientSoftwareType.GetFor(request.ClientSoftwareType); // checked

            MappingCodeType selectedMappingCode;
            if (!string.IsNullOrEmpty(request.MappingCode))
            {
                selectedMappingCode = MappingCodeType.GetFor(request.MappingCode); // checked
            }
            else
            {
                selectedMappingCode = MappingCodeType.GetDefault();
            }
            return List(jurisdiction, clientSoftwareMappingType, selectedMappingCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<JurisdictionDataloadMapperCodeListModel>
        {
            public Request(string jurisdictionKey, string clientSoftwareType)
            {
                JurisdictionKey = jurisdictionKey;
                ClientSoftwareType = clientSoftwareType;
            }

            public Request(string jurisdictionKey, string clientSoftwareType, string mappingCode = null)
            {
                JurisdictionKey = jurisdictionKey;
                ClientSoftwareType = clientSoftwareType;
                MappingCode = mappingCode;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
            [TsNotNull, NotNull, ValidationType(typeof(ClientSoftwareType))]
            public string ClientSoftwareType { get; }
            [TsNull, CanBeNull, ValidationType(typeof(MappingCodeType))]
            public string MappingCode { get; }
        }
    }
}