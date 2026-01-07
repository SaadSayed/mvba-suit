using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateMultipleCommonClaimsAgentAddressLabelsInOneFileReact : RequestHandler<GenerateMultipleCommonClaimsAgentAddressLabelsInOneFileReact.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMultipleCommonClaimsAgentAddressLabelsInOneFileReact(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private RouteInfo Generate(IReadOnlyCollection<RavenCommonClaimsAgent> agentsInOrder)
        {
            var addressLabels =
                agentsInOrder
                    .Where(x => RavenUsAddressExtensions.CanPrintLabel(x.MailingAddress))
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.MailingAddress, x.AgentName)).Result)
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

            var agents = new List<RavenCommonClaimsAgent>();
            foreach (var id in request.ItemIds)
            {
                var agent = _mediator.GetCommonClaimsAgent(id); // checked
                agents.Add(agent);
            }

            return Generate(agents);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>, IHaveListOfIds
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(FieldValidationType.CommonClaimsAgent), ValidationFieldLabel("Common Claims Agent")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}