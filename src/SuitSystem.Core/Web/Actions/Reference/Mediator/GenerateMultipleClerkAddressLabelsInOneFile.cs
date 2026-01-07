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
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateMultipleClerkAddressLabelsInOneFile : RequestHandler<GenerateMultipleClerkAddressLabelsInOneFile.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMultipleClerkAddressLabelsInOneFile(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private RouteInfo Generate(IReadOnlyCollection<Clerk> clerksInOrder)
        {
            var addressLabels =
                clerksInOrder
                    .Where(x => x.Address.CanPrintLabel())
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.Address?? new Address(), (x.CourtesyTitle is null ? "" : x.CourtesyTitle.Description + " ") + x.Name + ", " + x.ClerkType.Description)).Result)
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

            var clerks = new List<Clerk>();
            foreach (var id in request.ItemIds)
            {
                var clerk = _mediator.GetClerk(id); // checked
                clerks.Add(clerk);
            }

            return Generate(clerks);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>, IHaveListOfIds
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Clerk)), ValidationFieldLabel("Clerk")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}