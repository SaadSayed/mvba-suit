using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToEntityReactModel : RequestHandler<ConvertToEntityReactModel.Request, EntityReactModel>
    {
        private static EntityReactModel Convert(Entity entity)
        {
            var model = new EntityReactModel
            {
                Id = entity.Id.ToString(),
                ContractLongName = entity.ContractLongName,
                EntityCode = entity.EntityCode,
                Inactive = !entity.IsActive,
                ContractStatus = new KeyAndDescriptionReactModel(entity.ContractStatus),
                Jurisdiction = new KeyAndDescriptionReactModel(entity.Jurisdiction),
                ProcessingSequence = entity.ProcessingSequence?.ToString(),
                Key = entity.Key
            };

            return model;
        }

        protected override EntityReactModel Handle(Request request)
        {
            return Convert(request.Entity);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityReactModel>
        {
            public Request([NotNull] Entity entity)
            {
                Entity = entity;
            }

            [NotNull]
            public Entity Entity { get; }
        }
    }
}