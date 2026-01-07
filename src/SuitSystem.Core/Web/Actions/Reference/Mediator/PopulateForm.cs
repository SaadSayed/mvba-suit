using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateForm : RequestHandler<PopulateForm.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateForm(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateFormFields source, RavenForm form)
        {
            if (!source.IsValidRavenObject<RavenForm>(out var alert))
            {
                return alert;
            }

            if (source.Attorney.SelectedValue is null)
            {
                return Alert.Failure("Attorney is required.");
            }

            var (attorney, attorneyAlert) = _mediator.TryGetAttorneyOrAlert(source.Attorney.SelectedValue.Id.ToString());
            if (attorney is null)
            {
                return attorneyAlert;
            }

            form.Attorney = attorney.Id;
            form.Name = source.Name;
            form.Description = source.Description;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Form);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateFormFields source, RavenForm form)
            {
                Source = source;
                Form = form;
            }

            public IHavePopulateFormFields Source { get; }
            public RavenForm Form { get; }
        }
    }
}