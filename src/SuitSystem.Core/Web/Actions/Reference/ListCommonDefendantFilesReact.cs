using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCommonDefendantFilesReact : RequestHandler<ListCommonDefendantFilesReact.Request, ReactResponseListModel<ReferenceFileReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCommonDefendantFilesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<ReferenceFileReactModel> List(CommonDefendant commonDefendant)
        {
            return commonDefendant.CommonDefendantFiles
                    .OrderByDescending(x=>x.CreateDate)
                    .Select(x => _mediator.Send(new ConvertToReferenceFileReactModel.Request(x)).Result)
                    .ToList();
        }

        protected override ReactResponseListModel<ReferenceFileReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<ReferenceFileReactModel>
                {
                    Alert = alert
                };
            }

            var commonDefendant = _mediator.GetCommonDefendant(request.CommonDefendantId); // checked

            return new ReactResponseListModel<ReferenceFileReactModel>(List(commonDefendant), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<ReferenceFileReactModel>>
        {
            public Request([NotNull] string commonDefendantId)
            {
                CommonDefendantId = commonDefendantId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendant))]
            public string CommonDefendantId { get; }
        }
    }
}