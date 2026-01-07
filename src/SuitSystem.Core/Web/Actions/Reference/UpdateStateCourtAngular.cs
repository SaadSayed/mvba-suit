using System.Collections.Generic;
using System.Linq;
using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Collections;
using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateStateCourtAngular : RequestHandler<UpdateStateCourtAngular.Request, AngularResponseModel<StateCourtAngularModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateStateCourtAngular(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private AngularResponseModel<StateCourtAngularModel> Update(StateCourt stateCourt, IHavePopulateStateCourtFields request)
        {
            var countyIds = request.County.SelectedValues.Select(x => x.Id).ToList();
            var newCounties = countyIds.Select(x=>_mediator.GetCounty(x)).ToList(); // checked

            var populateAlert = _mediator.Send(new PopulateStateCourt.Request(request, stateCourt)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<StateCourtAngularModel>(null, populateAlert);
            }

            AddRemoveCounties(stateCourt, newCounties);
            var notification = _mediator.SaveToSqlServer(stateCourt);
            var alert = notification.BuildAlert<StateCourt>(Operation.Save);
            var model = _mediator.Send(new ConvertToStateCourtAngularModel.Request(stateCourt)).Result;
            return new AngularResponseModel<StateCourtAngularModel>(model, alert);
        }

        private void AddRemoveCounties(StateCourt stateCourt, List<County> newCounties)
        {
            var collectionSynchronizer = new CollectionSynchronizer<County>(newCounties, stateCourt.Counties);
            collectionSynchronizer.Synchronize();
            var removedCounties = collectionSynchronizer.Removed.ToList();

            collectionSynchronizer.Added.ForEach(stateCourt.Counties.Add);
            collectionSynchronizer.Removed.ForEach(x => stateCourt.Counties.Remove(x));

            foreach (var county in removedCounties)
            {
                var stateCourtCounty = county;
                stateCourt.EFileTexasConfigurations.Where(x => x.County == stateCourtCounty).ToList().ForEach(x =>
                {
                    stateCourt.EFileTexasConfigurations.Remove(x);
                    county.EFileTexasConfigurations.Remove(x);
                    _repository.Delete(x);
                });
                stateCourt.EFileTexasPartyTypeConfigurations.Where(x => x.County == stateCourtCounty).ToList().ForEach(x =>
                {
                    stateCourt.EFileTexasPartyTypeConfigurations.Remove(x);
                    county.EFileTexasPartyTypeConfigurations.Remove(x);
                    _repository.Delete(x);
                });
                stateCourt.EFileTexasFilingCodeConfigurations.Where(x => x.County == stateCourtCounty).ToList().ForEach(x =>
                {
                    stateCourt.EFileTexasFilingCodeConfigurations.Remove(x);
                    county.EFileTexasFilingCodeConfigurations.Remove(x);
                    _repository.Delete(x);
                });
            }
        }

        protected override AngularResponseModel<StateCourtAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<StateCourtAngularModel>(null, alert);
            }
            var (stateCourt, stateCourtAlert) = _mediator.TryGetStateCourtOrAlert(request.Id);
            if (stateCourt is null)
            {
                if (string.IsNullOrEmpty(request.CourtNumber))
                {
                    return new AngularResponseModel<StateCourtAngularModel>(null, stateCourtAlert);
                }

                var courtType = CourtType.GetFor(request.CourtTypes.SelectedValue?.Key).OrDefault();
                stateCourt = _repository.TryGet(new GetStateCourtsByTypeAndNumberQuery(courtType, request.CourtNumber));
                if (stateCourt is null)
                {
                    var typeDescription = typeof(StateCourt).GetUiDescription();
                    return new AngularResponseModel<StateCourtAngularModel>(null, Alert.Failure("Unable to find " + typeDescription + " with type '" + courtType + "' and number '" + request.CourtNumber + "'."));
                }
            }
            return Update(stateCourt, request);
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
            [TsNull, CanBeNull]
            public string Id { get; set; }
        }
    }
}