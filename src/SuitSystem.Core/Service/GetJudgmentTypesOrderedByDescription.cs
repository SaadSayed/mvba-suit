using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetJudgmentTypesOrderedByDescription : RequestHandler<GetJudgmentTypesOrderedByDescription.Request, IOrderedEnumerable<JudgmentType>>
    {
        protected override IOrderedEnumerable<JudgmentType> Handle(Request request)
        {
            return JudgmentType.GetAll()
                .OrderBy(x => x.Description);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IOrderedEnumerable<JudgmentType>>
        {
        }
    }
}