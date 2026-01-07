using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SaveEFilingConfigurationAngular : RequestHandler<SaveEFilingConfigurationAngular.Request, SavedEFilingConfigurationModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveEFilingConfigurationAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SavedEFilingConfigurationModel Save(EFilingConfigurationModel eFilingConfigurationModel)
        {
            var savedEFilingConfigurationModel = new SavedEFilingConfigurationModel();
            if (eFilingConfigurationModel.FilingType == EFileTexasFilingType.Initial.Key)
            {
                savedEFilingConfigurationModel.Alert = _mediator.Send(new SaveCountyEFilingConfiguration.Request(eFilingConfigurationModel)).Result.BuildAlert<County>(Operation.Save);
                if (savedEFilingConfigurationModel.Alert.IsSuccess())
                {
                    savedEFilingConfigurationModel.EFilingConfiguration = _mediator.Send(new GetCountyEFilingConfigurationModel.Request(eFilingConfigurationModel.CountyId)).Result;
                }
            }
            else
            {
                savedEFilingConfigurationModel.Alert = _mediator.Send(new SaveStateCourtEFilingConfiguration.Request(eFilingConfigurationModel)).Result.ToAlert(SaveStateCourtEFilingPartyConfigurations.SaveStateCourtsMessage);
                if (savedEFilingConfigurationModel.Alert.IsSuccess())
                {
// ReSharper disable once PossibleInvalidOperationException
                    savedEFilingConfigurationModel.EFilingConfiguration = _mediator.Send(new GetStateCourtEFilingConfigurationModel.Request(eFilingConfigurationModel.StateCourtId, eFilingConfigurationModel.CountyId)).Result;
                }
            }

            if (savedEFilingConfigurationModel.EFilingConfiguration is null)
            {
                savedEFilingConfigurationModel.EFilingConfiguration = _mediator.Send(new GetStateCourtEFilingConfigurationModel.Request(eFilingConfigurationModel.StateCourtId, eFilingConfigurationModel.CountyId)).Result;
            }

            return savedEFilingConfigurationModel;
        }

        protected override SavedEFilingConfigurationModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SavedEFilingConfigurationModel
                {
                    Alert = alert
                };
            }
            return Save(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SavedEFilingConfigurationModel>
        {
            public Request(EFilingConfigurationModel model)
            {
                Model = model;
            }

            [TsNotNull, NotNull]
            public EFilingConfigurationModel Model { get; }
        }
    }
}