using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCoPlaintiffTypeReactModel : RequestHandler<ConvertToCoPlaintiffTypeReactModel.Request, CoPlaintiffTypeReactModel>
    {
        private static CoPlaintiffTypeReactModel Get(CoPlaintiffType x)
        {
            return new CoPlaintiffTypeReactModel
            {
                Id = x.Id.ToString(),
                Name = x.Name
            };
        }

        protected override CoPlaintiffTypeReactModel Handle(Request request)
        {
            return Get(request.CoPlaintiffType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CoPlaintiffTypeReactModel>
        {
            public Request(CoPlaintiffType coPlaintiffType)
            {
                CoPlaintiffType = coPlaintiffType;
            }

            public CoPlaintiffType CoPlaintiffType { get; }
        }
    }
}