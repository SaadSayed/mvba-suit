using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GeneratePlaintiffStyling : RequestHandler<GeneratePlaintiffStyling.Request, string>
    {
        public static string Generate(IList<Party> plaintiffs)
        {
            if (!(plaintiffs is null || plaintiffs.Count == 0))
            {
                var leadPlaintiff = plaintiffs.OrderBy(x => x.DisplayOrderNumber).First();
                return leadPlaintiff.Name;
            }

            return string.Empty;
        }

        protected override string Handle(Request request)
        {
            return Generate(request.Plaintiffs);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(IList<Party> plaintiffs)
            {
                Plaintiffs = plaintiffs;
            }

            public IList<Party> Plaintiffs { get; }
        }
    }
}