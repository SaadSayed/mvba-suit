using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToHoldModel : RequestHandler<ConvertToHoldModel.Request, HoldModel>
    {
        private static HoldModel Convert(Hold hold)
        {
            var model = hold.MapTo<HoldModel>();
            model.HoldCode = hold.HoldCode;
            model.Id = hold.Id.ToString();
            return model;
        }

        protected override HoldModel Handle(Request request)
        {
            return Convert(request.Hold);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<HoldModel>
        {
            public Request(Hold hold)
            {
                Hold = hold;
            }

            public Hold Hold { get; }
        }
    }
}