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
    public sealed class GenerateMultipleCommonDefendantAddressLabelsInOneFileReact : RequestHandler<GenerateMultipleCommonDefendantAddressLabelsInOneFileReact.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMultipleCommonDefendantAddressLabelsInOneFileReact(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private RouteInfo GenerateMultipleLabelsInOneFile(List<CommonDefendant> commonDefendants)
        {
            var addressLabels =
                commonDefendants
                    .Where(x => AddressExtensions.CanPrintLabel((x.MailingAddress ?? x.ServiceAddress)))
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.MailingAddress ?? x.ServiceAddress ?? new Address(), x.Name, GetCompany(x))).Result)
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

        [CanBeNull]
        private static string GetCompany(CommonDefendant x)
        {
            if (!(x.Information is null))
            {
                return x.Information;
            }

            if (x.MailingAddress is null && !(x.ServiceParty is null))
            {
                return x.ServiceParty + " - " + x.ServicePartyType.Description;
            }

            return null;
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

            var commonDefendants = request.ItemIds.Select(id => _mediator.GetCommonDefendant(id)).ToList();

            return GenerateMultipleLabelsInOneFile(commonDefendants);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonDefendant)), ValidationFieldLabel("Common Defendant")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}