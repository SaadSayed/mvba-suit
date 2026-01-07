using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateCommonDefendantFileAngular : RequestHandler<UpdateCommonDefendantFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCommonDefendantFileAngular(
            ISaveService saveService,
            ISystemService systemService,
            IMediator mediator)
        {
            _saveService = saveService;
            _systemService = systemService;
            _mediator = mediator;
        }

        private Alert Update(CommonDefendantFile commonDefendantFile, string requestDescription, bool requestIsPublic)
        {
            commonDefendantFile.Description = requestDescription;
            commonDefendantFile.IsPublic = requestIsPublic;
            commonDefendantFile.UpdateDate = _systemService.CurrentDateTime;
            commonDefendantFile.UpdatedBy = _mediator.CurrentUser();
            var notification = _saveService.Save(commonDefendantFile);
            return notification.ToAlert($"{commonDefendantFile.FileName} was successfully updated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var commonDefendantFile = _mediator.GetCommonDefendantFile(request.Id); // checked

            return Update(commonDefendantFile, request.Description, request.IsPublic);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendantFile))]
            public string Id { get; set; } = "";
            public bool IsPublic { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Description { get; set; } = "";
        }
    }
}