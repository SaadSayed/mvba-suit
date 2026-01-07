using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GenerateMultipleNewspaperAddressLabelsInOneFile : RequestHandler<GenerateMultipleNewspaperAddressLabelsInOneFile.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
        private readonly IRepository _repository;

        [DebuggerStepThrough]
        public GenerateMultipleNewspaperAddressLabelsInOneFile(
            IRepository repository,
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _repository = repository;
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private RouteInfo GenerateMultipleAddressLabelsInOneFile(IList<int> newspaperIds)
        {
            var newspapers = _repository.GetAll(new GetMultipleDomainEntitiesById<Newspaper>(newspaperIds));
            var addressLabels =
                newspapers
                    .OrderBy(x => newspaperIds.IndexOf(x.Id))
                    .Where(x => x.Address.CanPrintLabel())
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.Address ?? new Address(), x.Name, x.ContactName)).Result)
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
            var newspaperIds = new List<int>();
            foreach (var id in request.ItemIds)
            {
                var newspaper = _mediator.GetNewspaper(id); // checked
                newspaperIds.Add(newspaper.Id);
            }
            return GenerateMultipleAddressLabelsInOneFile(newspaperIds);
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>, IHaveListOfIds
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Newspaper)), ValidationFieldLabel("Newspaper")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}