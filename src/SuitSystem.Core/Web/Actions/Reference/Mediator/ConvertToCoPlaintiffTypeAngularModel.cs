using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCoPlaintiffTypeAngularModel : RequestHandler<ConvertToCoPlaintiffTypeAngularModel.Request, CoPlaintiffTypeAngularModel>
    {
        private static CoPlaintiffTypeAngularModel Get(CoPlaintiffType x)
        {
            return new CoPlaintiffTypeAngularModel
            {
                Id = x.Id.ToString(),
                Name = x.Name
            };
        }

        protected override CoPlaintiffTypeAngularModel Handle(Request request)
        {
            return Get(request.CoPlaintiffType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CoPlaintiffTypeAngularModel>
        {
            public Request(CoPlaintiffType coPlaintiffType)
            {
                CoPlaintiffType = coPlaintiffType;
            }

            public CoPlaintiffType CoPlaintiffType { get; }
        }
    }
}