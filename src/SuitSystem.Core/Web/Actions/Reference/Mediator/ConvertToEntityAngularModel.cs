using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToEntityAngularModel : RequestHandler<ConvertToEntityAngularModel.Request, EntityAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToEntityAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EntityAngularModel Convert(Entity entity)
        {
            var model = entity.MapTo<EntityAngularModel>(x => x.Key);
            model.Id = entity.Id.ToString();
            model.ContractLongName = entity.ContractLongName;
            model.EntityCode = entity.EntityCode;
            model.IsActive = entity.IsActive;
            model.ContractStatus = _mediator.Send(new GetContractStatusesDropDownList.Request(entity.ContractStatus)).Result;
            model.Jurisdiction = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request(entity.Jurisdiction)).Result;
            model.ProcessingSequence = entity.ProcessingSequence;
            if (model.Id != "0")
            {
                model.Key = entity.Key;
            }

            return model;
        }

        protected override EntityAngularModel Handle(Request request)
        {
            return Convert(request.Entity);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityAngularModel>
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