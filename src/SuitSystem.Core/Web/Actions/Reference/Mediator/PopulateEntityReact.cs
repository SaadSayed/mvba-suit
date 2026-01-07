using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateEntityReact : RequestHandler<PopulateEntityReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateEntityReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Convert(IHavePopulateEntityFieldsReact source, Entity entity)
        {
            if (!source.IsValid<Entity>(out var alert))
            {
                return alert;
            }

            entity.Jurisdiction = _mediator.GetJurisdiction(source.JurisdictionKey); // checked

            {
                entity.ContractStatus = null;
                if (!(source.ContractStatusKey is null) && !string.IsNullOrEmpty(source.ContractStatusKey))
                {
                    var contractStatus = ContractStatus.GetFor(source.ContractStatusKey); // checked
                    entity.ContractStatus = contractStatus;
                }
            }

            entity.ContractLongName = source.ContractLongName;
            entity.EntityCode = source.EntityCode;
            entity.ProcessingSequence = source.ProcessingSequence.TryGetInt();

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Convert(request.Source, request.Entity);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public IHavePopulateEntityFieldsReact Source { get; }
            public Entity Entity { get; }

            public Request(IHavePopulateEntityFieldsReact source, Entity entity)
            {
                Source = source;
                Entity = entity;
            }
        }
    }
}