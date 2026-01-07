using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetFormAngular : RequestHandler<GetFormAngular.Request, FormAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetFormAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private FormAngularModel Edit([CanBeNull] string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new FormAngularModel
                {
                    Alert = Alert.GetInvalidIdAlert("")
                };
            }
            var form = _mediator.TryGetForm(id);
            if (form is null)
            {
                return new FormAngularModel
                {
                    Alert = Alert.GetIdInvalidForTypeAlert<RavenForm>(id)
                };
            }
            var model = _mediator.Send(new ConvertToFormAngularModel.Request(form)).Result;
            return model;
        }

        protected override FormAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new FormAngularModel
                {
                    Alert = alert
                };
            }
            return Edit(request.FormId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FormAngularModel>
        {
            public Request(string formId)
            {
                FormId = formId;
            }

            [TsNotNull, NotNull]
            public string FormId { get; }
        }
    }
}