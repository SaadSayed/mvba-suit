using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class GetEFileTexasCourtList : RequestHandler<GetEFileTexasCourtList.Request, Tuple<IList<CourtInfo>, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasCourtList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<IList<CourtInfo>, Notification> Get(EFileTexasFilingType eFileTexasFilingType)
        {
            var courts = _mediator.GetEFileTexasCourtList();
            if (!courts.Item2.IsValid)
            {
                return new Tuple<IList<CourtInfo>, Notification>(new List<CourtInfo>(), courts.Item2);
            }

            var courtInfos = courts.Item1.Where(x => x.FilingType.IsMatch(eFileTexasFilingType)).ToArray();
            return new Tuple<IList<CourtInfo>, Notification>(courtInfos, courts.Item2);
        }

        protected override Tuple<IList<CourtInfo>, Notification> Handle(Request request)
        {
            return Get(request.EFileTexasFilingType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<CourtInfo>, Notification>>
        {
            public Request(EFileTexasFilingType eFileTexasFilingType)
            {
                EFileTexasFilingType = eFileTexasFilingType;
            }

            public EFileTexasFilingType EFileTexasFilingType { get; }
        }
    }
}