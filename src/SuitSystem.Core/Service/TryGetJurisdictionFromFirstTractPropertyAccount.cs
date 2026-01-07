using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class TryGetJurisdictionFromFirstTractPropertyAccount : RequestHandler<TryGetJurisdictionFromFirstTractPropertyAccount.Request, Jurisdiction>
    {
        [CanBeNull]
        private static Jurisdiction Get(IEnumerable<Tract> tracts)
        {
            var tractPropertyAccount = tracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).FirstOrDefault();
            return tractPropertyAccount?.Jurisdiction;
        }

        protected override Jurisdiction Handle(Request request)
        {
            return Get(request.Tracts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Jurisdiction>
        {
            public Request(IEnumerable<Tract> tracts)
            {
                Tracts = tracts;
            }

            public IEnumerable<Tract> Tracts { get; }
        }
    }
}