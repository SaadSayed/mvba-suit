using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetSuitCaseSearchHome : RequestHandler<GetSuitCaseSearchHome.Request, KeywordSearchModel>
    {
        private static KeywordSearchModel Get()
        {
            return new KeywordSearchModel();
        }

        protected override KeywordSearchModel Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<KeywordSearchModel>
        {
        }
    }
}