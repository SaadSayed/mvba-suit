using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateCommonDefendantFileReact : RequestHandler<UpdateCommonDefendantFileReact.Request, ReactResponseModel<ReferenceFileReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCommonDefendantFileReact(
            ISaveService saveService,
            ISystemService systemService,
            IMediator mediator)
        {
            _saveService = saveService;
            _systemService = systemService;
            _mediator = mediator;
        }

        private ReactResponseModel<ReferenceFileReactModel> Update(CommonDefendantFile commonDefendantFile, string requestDescription, bool requestIsPublic)
        {
            commonDefendantFile.Description = requestDescription;
            commonDefendantFile.IsPublic = requestIsPublic;
            commonDefendantFile.UpdateDate = _systemService.CurrentDateTime;
            commonDefendantFile.UpdatedBy = _mediator.CurrentUser();
            var alert = _saveService.Save(commonDefendantFile);
            return new ReactResponseModel<ReferenceFileReactModel>(_mediator.Send(new ConvertToReferenceFileReactModel.Request(commonDefendantFile)).Result, alert);
        }

        protected override ReactResponseModel<ReferenceFileReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<ReferenceFileReactModel>
                {
                    Alert = alert
                };
            }

            var commonDefendantFile = _mediator.GetCommonDefendantFile(request.Id); // checked

            return Update(commonDefendantFile, request.Description, request.IsPublic);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<ReferenceFileReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendantFile))]
            public string Id { get; set; } = "";
            public bool IsPublic { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Description { get; set; } = "";
        }
    }
}