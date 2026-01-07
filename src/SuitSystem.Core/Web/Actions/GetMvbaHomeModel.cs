using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetMvbaHomeModel : RequestHandler<GetMvbaHomeModel.Request, MvbaHomeModel>
    {
        private static MvbaHomeModel Get()
        {
            return new MvbaHomeModel
            {
                SystemName = Core.Constants.SystemName
            };
        }

        protected override MvbaHomeModel Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MvbaHomeModel>
        {
        }
    }
}