using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateEntityAngular : RequestHandler<PopulateEntityAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateEntityAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Convert(IHavePopulateEntityFieldsAngular source, Entity entity)
        {
            if (!source.IsValid<Entity>(out var alert))
            {
                return alert;
            }

            {
                var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(source.Jurisdiction.SelectedValue?.Key); // checked
                entity.Jurisdiction = jurisdiction;
            }

            {
                entity.ContractStatus = null;
                if (!(source.ContractStatus?.SelectedValue is null) && !string.IsNullOrEmpty(source.ContractStatus.SelectedValue.Key))
                {
                    var contractStatus = ContractStatus.GetFor(source.ContractStatus.SelectedValue.Key); // checked
                    entity.ContractStatus = contractStatus;
                }
            }

            entity.ContractLongName = source.ContractLongName;
            entity.EntityCode = source.EntityCode;
            entity.ProcessingSequence = source.ProcessingSequence;
            entity.IsActive = source.IsActive;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Convert(request.Source, request.Entity);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public IHavePopulateEntityFieldsAngular Source { get; }
            public Entity Entity { get; }

            public Request(IHavePopulateEntityFieldsAngular source, Entity entity)
            {
                Source = source;
                Entity = entity;
            }
        }
    }
}