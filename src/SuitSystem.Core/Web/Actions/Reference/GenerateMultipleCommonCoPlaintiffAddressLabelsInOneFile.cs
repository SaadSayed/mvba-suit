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
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GenerateMultipleCommonCoPlaintiffAddressLabelsInOneFile : RequestHandler<GenerateMultipleCommonCoPlaintiffAddressLabelsInOneFile.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        private readonly IRepository _repository;

        [DebuggerStepThrough]
        public GenerateMultipleCommonCoPlaintiffAddressLabelsInOneFile(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private RouteInfo GenerateMultipleAddressLabelsInOneFile(IList<int> commonCoPlaintiffIds)
        {
            var coPlaintiffs = _repository.GetAll(new GetMultipleDomainEntitiesById<CommonCoPlaintiff>(commonCoPlaintiffIds));
            var addressLabels =
                coPlaintiffs
                    .OrderBy(x => commonCoPlaintiffIds.IndexOf(x.Id))
                    .Where(x => x.Address.CanPrintLabel())
                    .Select(x =>
                    {
                        var contactPerson = string.IsNullOrEmpty(x.ContactPersonName) ? $"{x.Name}, {x.CoPlaintiffType.Name}" : x.ContactPersonName + (string.IsNullOrEmpty(x.ContactPersonTitle) ? "" : ", " + x.ContactPersonTitle);
                        return _mediator.Send(new ConvertToAddressLabelAction.Request(x.Address, contactPerson)).Result;
                    })
                    .ToList();

            return _mediator.Send(new GenerateAddressLabelInOneStep.Request(addressLabels)).Result;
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

            var ids = new List<int>();
            foreach (var id in request.ItemIds)
            {
                var commonCoPlaintiff = _mediator.GetCommonCoPlaintiff(id); // checked
                ids.Add(commonCoPlaintiff.Id);
            }

            return GenerateMultipleAddressLabelsInOneFile(ids);
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonCoPlaintiff)), ValidationFieldLabel("Common Co-Plaintiff")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}