using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class CreateJurisdictionDataloadMapperCodeAngular : RequestHandler<CreateJurisdictionDataloadMapperCodeAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateJurisdictionDataloadMapperCodeAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Save(string dataloadCodeKeyJurisdictionKey, MappingCodeType dataloadCodeKeyMappingCodeType, Request request)
        {
            var mappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(dataloadCodeKeyJurisdictionKey);
            var dataloadMappingCodes = dataloadCodeKeyMappingCodeType.GetDataMappingCodes(mappingCodes);

            if ((string.IsNullOrEmpty(request.Item.OurCode) && !request.Item.Ignore) || request.Item.TheirCode is null)
            {
                return Alert.Failure("OurCode or new TheirCode cannot be blank.");
            }

            if (string.IsNullOrEmpty(request.Item.StringMatchType.Key))
            {
                return Alert.Failure("String Match Type cannot be blank.");
            }

            ClientSoftwareType clientSoftwareType = null;
            if (!string.IsNullOrEmpty(request.ClientSoftwareType))
            {
                clientSoftwareType = ClientSoftwareType.GetFor(request.ClientSoftwareType);
                if (clientSoftwareType is null)
                {
                    return Alert.GetIdInvalidForEnumAlert<ClientSoftwareType>(request.ClientSoftwareType??"", "Client Software type");
                }
            }

            DataloadMappingCode mappingCode;
            if (clientSoftwareType == ClientSoftwareType.TrueAutomation)
            {
                if (dataloadCodeKeyMappingCodeType == MappingCodeType.SubjurisdictionMappingCode || dataloadCodeKeyMappingCodeType == MappingCodeType.PropertyTypeMappingCode)
                {
                    mappingCode = dataloadMappingCodes
                        .FirstOrDefault(x => x.JurisdictionKey == dataloadCodeKeyJurisdictionKey && x.OurCode == request.Item.OurCode && x.TheirCode == request.Item.TheirCode);
                }
                else
                {
                    var combinedMappingCodes = MappingCodeType.BankruptcyMappingCode.GetDataMappingCodes(mappingCodes)
                        .Concat(MappingCodeType.HoldMappingCode.GetDataMappingCodes(mappingCodes))
                        .Concat(MappingCodeType.CommentMappingCode.GetDataMappingCodes(mappingCodes))
                        .Concat(MappingCodeType.PaidIndicatorMappingCode.GetDataMappingCodes(mappingCodes))
                        .Concat(MappingCodeType.CancelIndicatorMappingCode.GetDataMappingCodes(mappingCodes));

                    mappingCode = combinedMappingCodes
                        .FirstOrDefault(x => x.JurisdictionKey == dataloadCodeKeyJurisdictionKey && x.OurCode == request.Item.OurCode && x.TheirCode == request.Item.TheirCode);
                }
            }
            else
            {
                mappingCode = dataloadMappingCodes
                    .FirstOrDefault(x => x.JurisdictionKey == dataloadCodeKeyJurisdictionKey && x.OurCode == request.Item.OurCode && x.TheirCode == request.Item.TheirCode);
            }

            if (!(mappingCode is null))
            {
                return Alert.Failure($"The mapping code with Our Code: {request.Item.OurCode} and Their Code: {request.Item.TheirCode} already exists in the system.");
            }

            mappingCode = new DataloadMappingCode
            {
                JurisdictionKey = dataloadCodeKeyJurisdictionKey,
                OurCode = request.Item.OurCode,
                OurOtherCode = request.Item.OurOtherCode,
                MatchType = StringMatchType.GetFor(request.Item.StringMatchType.Key),
                TheirCode = request.Item.TheirCode,
                Ignore = request.Item.Ignore,
                Comment = request.Item.Comment
            };
            dataloadMappingCodes.Add(mappingCode);

            _ravenDbSaveService.Save(mappingCodes);
            return Alert.Success("Successfully saved the dataload mapping codes");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var dataloadCodeKey = _mediator.Send(new GetJurisdictionDataloadCodeKey.Request(request.Id)).Result;
            var (jurisdiction, jurisdictionAlert) = _mediator.TryGetJurisdictionOrAlert(dataloadCodeKey.JurisdictionKey); // not checked
            if (jurisdiction is null)
            {
                return jurisdictionAlert;
            }

            if (dataloadCodeKey.MappingCodeType is null)
            {
                return Alert.Failure("Could not get the Mapping Code Type from '" + request.Id + "'");
            }

            if (!request.Item.IsValidRequestComponent(out var componentAlert))
            {
                return componentAlert;
            }
            return Save(jurisdiction.Key, dataloadCodeKey.MappingCodeType, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public JurisdictionDataloadMapperCodeComponentModel Item { get; set; } = new JurisdictionDataloadMapperCodeComponentModel();
            [TsNull, CanBeNull, ValidationType(typeof(ClientSoftwareType))]
            public string ClientSoftwareType { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Id { get; set; } = "";
        }
    }
}