using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ConvertToFormAngularModel : RequestHandler<ConvertToFormAngularModel.Request, FormAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToFormAngularModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private FormAngularModel Convert(RavenForm source = null)
        {
            var model = new FormAngularModel
            {
                Attorney = _mediator.Send(new GetActiveAndSelectedAttorneysDropDownList.Request()).Result
            };
            if (!(source is null))
            {
                model.Id = source.FormId;
                var attorney = _mediator.GetAttorney(source.Attorney);
                model.Attorney.SelectedValue = new KeyValue(attorney.Id, attorney.Name);
                model.Name = source.Name;
                model.Inactive = source.Inactive;
                model.Description = source.Description;
                var createdByUser = _mediator.GetUserAndResolveAlias(source.CreatedBy);
                model.CreateDetails = $"{createdByUser.DisplayName} ({source.CreateDate:g})";
                model.HasBeenUpdated = source.UpdatedBy > 0;
                model.EntityType = nameof(RavenForm);
                model.FileName = source.FileName;
                model.HasFile = !string.IsNullOrEmpty(source.FileName);
                model.Url = _mediator.Send(new GetFormBankFile.Request(source.FormId, source.FileName)).Result;
                if (model.HasBeenUpdated)
                {
                    var updatedByUser = _mediator.GetUserAndResolveAlias(source.CreatedBy);
                    model.LastUpdated = $"{updatedByUser.DisplayName} ({source.UpdateDate:g})";
                }

                model.AddNew = new AddNewFormFileModel
                {
                    Id = source.FormId
                };
            }

            var validations = _validationService.For<RavenForm, FormAngularModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        protected override FormAngularModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FormAngularModel>
        {
            public Request([CanBeNull] RavenForm source = null)
            {
                Source = source;
            }

            [CanBeNull]
            public RavenForm Source { get; }
        }
    }
}