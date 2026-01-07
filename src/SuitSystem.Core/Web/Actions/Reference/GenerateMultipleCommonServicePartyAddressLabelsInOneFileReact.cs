using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GenerateMultipleCommonServicePartyAddressLabelsInOneFileReact : RequestHandler<GenerateMultipleCommonServicePartyAddressLabelsInOneFileReact.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMultipleCommonServicePartyAddressLabelsInOneFileReact(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private RouteInfo GenerateMultipleAddressLabelsInOneFile(List<CommonServiceParty> commonServiceParties)
        {
            var addressLabels =
                commonServiceParties
                    .Where(x => x.ServiceAddress.CanPrintLabel())
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.ServiceAddress ?? new Address(), x.ServiceParty)).Result)
                    .ToList();

            try
            {
                var fileDownloadInfo = _mediator.Send(new GenerateAddressLabelWithoutSessionStore.Request(addressLabels)).Result;
                var result = new RouteInfo
                {
                    Alert = fileDownloadInfo.Notification.ToAlert()
                };
                if (!fileDownloadInfo.Notification.IsValid)
                {
                    return result;
                }

                result.File = new QueuedDeleteFileResultData(fileDownloadInfo, _ravenDbMessageRepository, _mediator);
                return result;
            }
            catch (Exception exception)
            {
                throw new ArgumentException(exception.Message);
            }

        }

        protected override RouteInfo Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new RouteInfo
                {
                    Alert = alert

                };
            }

            var commonServiceParties = new List<CommonServiceParty>();
            foreach (var id in request.ItemIds)
            {
                var commonServiceParty = _mediator.GetCommonServiceParty(id); // checked
                commonServiceParties.Add(commonServiceParty);
            }

            return GenerateMultipleAddressLabelsInOneFile(commonServiceParties);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonServiceParty)), ValidationFieldLabel("Common Service Party")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}