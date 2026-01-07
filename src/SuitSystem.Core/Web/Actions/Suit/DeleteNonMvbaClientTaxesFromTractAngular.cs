using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteNonMvbaClientTaxesFromTractAngular : RequestHandler<DeleteNonMvbaClientTaxesFromTractAngular.Request, NonMvbaClientTractAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteNonMvbaClientTaxesFromTractAngular(
            IRepository repository,
            ISaveService saveService,
            IMediator mediator)
        {
            _repository = repository;
            _saveService = saveService;
            _mediator = mediator;
        }

        private NonMvbaClientTractAngularModel Delete(int nonMvbaClientId)
        {
            var nonMvbaClientTract = _repository.TryGet<NonMvbaClientTract>(nonMvbaClientId);
            if (nonMvbaClientTract is null)
            {
                return new NonMvbaClientTractAngularModel
                {
                    Alert = Alert.Failure("Could not delete the intervenor as it has already been deleted.")
                };
            }

            var tract = _mediator.GetTract(nonMvbaClientTract.Tract.Id);
            var notification = _saveService.Delete<NonMvbaClientTract>(nonMvbaClientId);
            tract.NonMvbaClients.Remove(nonMvbaClientTract);
            if (notification.IsSuccess())
            {
                _mediator.SaveToSqlServer(tract);
            }
            var nonMvbaClient = _mediator.Send(new ConvertToNonMvbaClientTractModel2.Request(tract)).Result;
            nonMvbaClient.Alert = notification.ToAlert("Intervenor taxes were successfully deleted.");
            return nonMvbaClient;
        }

        protected override NonMvbaClientTractAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new NonMvbaClientTractAngularModel
                {
                    Alert = alert
                };
            }
            return Delete(request.Id.ToInt32());
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<NonMvbaClientTractAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Digits)] // there is no TryGetNonMvbaClientTractOrAlert so don't use typeof(NonMvbaClientTract)
            public string Id { get; set; } = "";
        }
    }
}