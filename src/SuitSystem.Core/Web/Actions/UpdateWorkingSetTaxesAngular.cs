using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdateWorkingSetTaxesAngular : RequestHandler<UpdateWorkingSetTaxesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateWorkingSetTaxesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(Request request)
        {
            var errors = new List<string>();
            foreach (var taxUpdateModel in request.Cases)
            {
                var alert = _mediator.Send(new SaveUpdatedSuitCaseTaxesAngular.Request { Id = taxUpdateModel.Id, ItemIds = taxUpdateModel.ItemIds }).Result;
                if (alert.IsError())
                {
                    var caseWithError = _mediator.GetSuitCase(taxUpdateModel.Id);
                    errors.Add($"{caseWithError.GetCaseDetails()} - {alert.Text}");
                }
            }

            if (errors.Any())
            {
                return Alert.Failure(errors.Join(", "));
            }

            return Alert.Success("Working Set taxes were successfully updated");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            foreach (var item in request.Cases)
            {
                if (!item.IsValidRequestComponent(out var componentAlert))
                {
                    return componentAlert;
                }
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("Case")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SuitTaxUpdateComponentModel> Cases { get; set; } = new List<SuitTaxUpdateComponentModel>();
        }
    }
}