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
    public sealed class GenerateMultipleCommonBankruptcyAttorneyAddressLabelsInOneFile : RequestHandler<GenerateMultipleCommonBankruptcyAttorneyAddressLabelsInOneFile.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMultipleCommonBankruptcyAttorneyAddressLabelsInOneFile(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private RouteInfo GenerateMultipleAddressLabelsInOneFile(List<CommonBankruptcyAttorney> commonBankruptcyAttorneys)
        {
            var addressLabels =
                commonBankruptcyAttorneys
                    .Where(x => x.Address.CanPrintLabel())
                    .Select(x => _mediator.Send(new ConvertToAddressLabelAction.Request(x.Address?? new Address(), x.Name, x.FirmName)).Result)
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

            var attorneys = new List<CommonBankruptcyAttorney>();
            foreach (var id in request.ItemIds)
            {
                var attorney = _mediator.GetCommonBankruptcyAttorney(id); // checked
                attorneys.Add(attorney);
            }

            return GenerateMultipleAddressLabelsInOneFile(attorneys);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonBankruptcyAttorney)), ValidationFieldLabel("Common Bankruptcy Attorney")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}