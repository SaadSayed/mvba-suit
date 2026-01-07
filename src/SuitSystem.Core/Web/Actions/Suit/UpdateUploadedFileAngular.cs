using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateUploadedFileAngular : RequestHandler<UpdateUploadedFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateUploadedFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(Request request)
        {
            var (_, alert) = _mediator.Send(new UpdateUploadedFile.Request
            {
                EntityType = request.EntityType,
                File = request.File,
                Id = request.Id
            }).Result;
            
            return alert ?? Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Update(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(FileUploadCaseType))]
            public string EntityType { get; set; }
            [TsNotNull, NotNull]
            public FileAngularModel File { get; set; } = new FileAngularModel();
        }
    }
}