using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateStateCourtAngular : RequestHandler<CreateStateCourtAngular.Request, AngularResponseModel<StateCourtAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateStateCourtAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<StateCourtAngularModel> Save(IHavePopulateStateCourtFields request)
        {
            var countyIds = request.County.SelectedValues.Select(x => x.Id).ToList();
            var newCounties = countyIds.Select(countyId => _mediator.GetCounty(countyId)).ToList(); // checked

            var stateCourt = new StateCourt();
            var populateAlert = _mediator.Send(new PopulateStateCourt.Request(request, stateCourt)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<StateCourtAngularModel>(null, populateAlert);
            }

            newCounties.ForEach(x => stateCourt.Counties.Add(x));

            var notification = _mediator.SaveToSqlServer(stateCourt);
            var alert = notification.BuildAlert<StateCourt>(Operation.Save);
            var model = _mediator.Send(new ConvertToStateCourtAngularModel.Request(stateCourt)).Result;
            return new AngularResponseModel<StateCourtAngularModel>(model, alert);
        }

        protected override AngularResponseModel<StateCourtAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<StateCourtAngularModel>(null, alert);
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<StateCourtAngularModel>>, IHavePopulateStateCourtFields
        {
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId County { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
            [TsNotNull]
            public string CourtNumber { get; set; } = "";
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtTypes { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
        }
    }
}