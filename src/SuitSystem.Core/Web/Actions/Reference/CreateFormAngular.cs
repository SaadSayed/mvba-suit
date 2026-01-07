using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateFormAngular : RequestHandler<CreateFormAngular.Request, AngularResponseModel<FormAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateFormAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<FormAngularModel> Save(IHavePopulateFormFields request)
        {
            var form = new RavenForm();

            var populateAlert = _mediator.Send(new PopulateForm.Request(request, form)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<FormAngularModel>(null, populateAlert);
            }

            var controlNumber = GetNewControlNumber.CreateRandomControlNumber();
            form.Id = controlNumber.ToFullyQualifiedRavenDbId<RavenForm>();
            form.FormId = controlNumber; // ReSharper disable once PossibleNullReferenceException
            form.CreateDate = _mediator.CurrentDateTime();
            form.CreatedBy = _mediator.CurrentUser().Id;

            var notification = _mediator.SaveToRavenDb(form);
            var alert = notification.ToAlert("Form was successfully saved.");
            var model = _mediator.Send(new ConvertToFormAngularModel.Request(form)).Result;
            return new AngularResponseModel<FormAngularModel>(model, alert);
        }

        protected override AngularResponseModel<FormAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<FormAngularModel>(null, alert);
            }
            return Save(request);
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
        }
    }
}