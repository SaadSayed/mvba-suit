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
    public sealed class GenerateMultipleLawOfficerAddressLabelsInOneFileReact : RequestHandler<GenerateMultipleLawOfficerAddressLabelsInOneFileReact.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMultipleLawOfficerAddressLabelsInOneFileReact(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private RouteInfo Generate(IList<LawOfficer> lawOfficers)
        {
            var addressLabels =
                lawOfficers
                    .Where(x => x.Address.CanPrintLabel())
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.Address ?? new Address(), x.LawOfficerType.Description + " " + x.Name)).Result)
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
            var lawOfficers = new List<LawOfficer>();
            foreach (var id in request.ItemIds)
            {
                var lawOfficer = _mediator.GetLawOfficer(id); // checked
                lawOfficers.Add(lawOfficer);
            }
            return Generate(lawOfficers);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(LawOfficer)), ValidationFieldLabel("Law Officer")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}