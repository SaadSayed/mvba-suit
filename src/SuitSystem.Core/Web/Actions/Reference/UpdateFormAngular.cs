using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateFormAngular : RequestHandler<UpdateFormAngular.Request, AngularResponseModel<FormAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateFormAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<FormAngularModel> Update(IHavePopulateFormFields request, RavenForm form)
        {
            var populateAlert = _mediator.Send(new PopulateForm.Request(request, form)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<FormAngularModel>(null, populateAlert);
            }
            form.UpdateDate = _mediator.CurrentDateTime();
            form.UpdatedBy = _mediator.CurrentUser().Id;

            var notification = _mediator.SaveToRavenDb(form);
            var model = _mediator.Send(new ConvertToFormAngularModel.Request(form)).Result;
            var alert = notification.ToAlert("Form was successfully updated.");
            return new AngularResponseModel<FormAngularModel>(model, alert);
        }

        protected override AngularResponseModel<FormAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<FormAngularModel>(null, alert);
            }
            var form = _mediator.TryGetForm(request.Id);
            if (form is null)
            {
                return new AngularResponseModel<FormAngularModel>(null, Alert.GetIdInvalidForTypeAlert<RavenForm>(request.Id));
            }
            return Update(request, form);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<FormAngularModel>>, IHavePopulateFormFields
        {
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId Attorney { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string Description { get; set; }
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
        }
    }
}