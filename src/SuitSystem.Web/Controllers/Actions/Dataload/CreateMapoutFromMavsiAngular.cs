using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class CreateMapoutFromMavsiAngular : RequestHandler<CreateMapoutFromMavsiAngular.Request, PreVerifyModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateMapoutFromMavsiAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override PreVerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new PreVerifyModel
                {
                    Alert = alert
                };
            }
            var result = _mediator.Send(new CreateMapoutFromMavsi.Request(request.FileName, request.DataloadFileDate, request.JurisdictionKey, request.ArchiveFiles, request.MaxTaxYearWanted, request.SecondaryFileName)).Result;

            var model = ReVerifyAngular.ConvertToPreVerifyModel(result);
            return model;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PreVerifyModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string FileName { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string DataloadFileDate { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; set; } = "";
            public bool ArchiveFiles { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string MaxTaxYearWanted { get; set; }
            [TsNull, CanBeNull]
            public string SecondaryFileName { get; set; }
        }
    }
}