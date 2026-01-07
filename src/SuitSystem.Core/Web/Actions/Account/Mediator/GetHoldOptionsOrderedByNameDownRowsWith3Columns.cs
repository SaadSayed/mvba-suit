using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetHoldOptionsOrderedByNameDownRowsWith3Columns : RequestHandler<GetHoldOptionsOrderedByNameDownRowsWith3Columns.Request, List<KeyValue>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetHoldOptionsOrderedByNameDownRowsWith3Columns(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public static List<KeyValue> GetHoldKeyValuesOrderedDown(IList<Hold> holdsOrderedByName)
        {
            // Aeridy wants holds ordered Alphabetically down instead of across:
            //
            // A D F
            // B E G
            // C
            // 
            // have to handle potential partial final row

            var maxRows = (int)Math.Ceiling(holdsOrderedByName.Count / 3.0m);
            var remainder = holdsOrderedByName.Count % 3;
            var sortingLists = Enumerable.Range(0, maxRows).Select(x => new List<Hold>()).ToArray();
            var idx = 0;
            var column = 0;
            foreach (var hold in holdsOrderedByName)
            {
                var list = sortingLists[idx];
                list.Add(hold);
                idx = (idx + 1) % maxRows;
                if (idx == 0)
                {
                    column += 1;
                }
                else if (remainder > 0 && idx == sortingLists.Length - 1)
                {
                    // last row can be partial
                    if (column >= remainder)
                    {
                        idx = 0;
                        column += 1;
                    }
                }
            }

            var result = sortingLists.SelectMany(x => x).Select(GetHoldsDropDownList.GetItem).ToKeyValue().ToList();
            return result;
        }

        protected override List<KeyValue> Handle(Request request)
        {
            var holds = _mediator.Send(new GetRealHoldsOrderedByName.Request()).Result.ToList();
            return GetHoldKeyValuesOrderedDown(holds);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<List<KeyValue>>
        {
        }
    }
}