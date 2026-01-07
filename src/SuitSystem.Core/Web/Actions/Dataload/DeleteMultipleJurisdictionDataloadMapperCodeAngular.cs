using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class DeleteMultipleJurisdictionDataloadMapperCodeAngular : RequestHandler<DeleteMultipleJurisdictionDataloadMapperCodeAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleJurisdictionDataloadMapperCodeAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        // ReSharper disable once ParameterTypeCanBeEnumerable.Local
        private Alert Delete(string jurisdictionKey, IList<string> keys)
        {
            var mappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(jurisdictionKey);
            var notification = Notification.Empty;

            foreach (var key in keys)
            {
                var dataloadCodeKey = _mediator.Send(new GetJurisdictionDataloadCodeKey.Request(key)).Result;
                {
                    var (jurisdiction, jurisdictionAlert) = _mediator.TryGetJurisdictionOrAlert(dataloadCodeKey.JurisdictionKey); // not checked
                    if (jurisdiction is null)
                    {
                        return jurisdictionAlert;
                    }
                }
                if (dataloadCodeKey.MappingCodeType is null)
                {
                    return Alert.Failure("Could not get the Mapping Code Type from '" + key + "'");
                }
                var mappingCode = dataloadCodeKey.MappingCodeType.GetDataMappingCodes(mappingCodes).FirstOrDefault(x => x.JurisdictionKey == dataloadCodeKey.JurisdictionKey && (x.OurCode ?? "") == (dataloadCodeKey.OurCode ?? "") && x.TheirCode == dataloadCodeKey.TheirCode);
                if (!(mappingCode is null))
                {
                    dataloadCodeKey.MappingCodeType.GetDataMappingCodes(mappingCodes).Remove(mappingCode);
                }
                else
                {
                    notification.Add(Notification.ErrorFor($"The mapping code with OurCode: {dataloadCodeKey.OurCode} and TheirCode: {dataloadCodeKey.TheirCode} was not found in the system."));
                }
            }

            if (notification.HasErrors)
            {
                return notification.ToAlert();
            }

            _ravenDbSaveService.Save(mappingCodes);
            return Alert.Success("Successfully deleted the selected dataload mapping codes");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Delete(request.Id, request.ItemIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("Dataload")]
            public IList<string> ItemIds { get; set; } = new List<string>();

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; set; } = "";
        }
    }
}