using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ConvertToStateCourtAngularModel : RequestHandler<ConvertToStateCourtAngularModel.Request, StateCourtAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToStateCourtAngularModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private StateCourtAngularModel Convert(StateCourt source = null)
        {
            var stateCourtModel = new StateCourtAngularModel
            {
                CourtTypes = _mediator.Send(new GetCourtTypesDropDownList.Request()).Result,
                County = _mediator.Send(new GetCountiesMultiSelect.Request()).Result
            };
            if (!(source is null))
            {
                stateCourtModel.Id = source.Id;
                stateCourtModel.CourtNumber = source.CourtNumber;
                stateCourtModel.CourtTypes.SelectedValue = GetCourtTypesDropDownList.GetItem(source.CourtType);
                stateCourtModel.County.SelectedValues = source.Counties
                    .Select(x =>
                    {
                        var value = GetCountiesDropDownList.GetItem(x);
                        value.Selected = true;
                        return value;
                    })
                    .ToList();
            }

            var validations = _validationService.For<StateCourt, StateCourtAngularModel>().GetValidations(stateCourtModel);
            stateCourtModel.Validation = new ValidationModel(validations);
            return stateCourtModel;
        }

        protected override StateCourtAngularModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StateCourtAngularModel>
        {
            public Request([CanBeNull] StateCourt source = null)
            {
                Source = source;
            }

            [CanBeNull]
            public StateCourt Source { get; }
        }
    }
}