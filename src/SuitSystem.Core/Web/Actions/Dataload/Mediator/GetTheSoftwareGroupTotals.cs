using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class GetTheSoftwareGroupTotals : RequestHandler<GetTheSoftwareGroupTotals.Request, Tuple<IList<TheSoftwareGroupTotal>, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTheSoftwareGroupTotals(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public static IEnumerable<TheSoftwareGroupTotal> GetTotals(string line)
        {
            foreach (var part in line.Substring("TOTALS ".Length).SplitInParts(50))
            {
                var symbol = part.Substring(0, 5).Trim();
                var total1Str = part.Substring(5, 15).TrimStart('0', ' ');
                var total2Str = part.Substring(20, 15).TrimStart('0', ' ');
                var total3Str = part.Substring(35, 15).TrimStart('0', ' ');

                if (symbol.Length == 0)
                {
                    break;
                }

                if (total1Str.Length == 0 &&
                    total2Str.Length == 0 &&
                    total3Str.Length == 0)
                {
                    if (symbol == "3")
                    {
                        break;
                    }

                    continue;
                }

                var total = new TheSoftwareGroupTotal
                {
                    Symbol = symbol
                };
                if (total1Str.Length > 0)
                {
                    total.MO = decimal.Parse(total1Str) / 100m;
                }

                if (total2Str.Length > 0)
                {
                    total.IS = decimal.Parse(total2Str) / 100m;
                }

                if (total3Str.Length > 0)
                {
                    total.Total = decimal.Parse(total3Str) / 100m;
                }

                yield return total;
            }
        }

        protected override Tuple<IList<TheSoftwareGroupTotal>, Notification> Handle(Request request)
        {
            var dataFile = request.DataFile;
            var totals = new List<TheSoftwareGroupTotal>();
            var result = new Tuple<IList<TheSoftwareGroupTotal>, Notification>(totals, Notification.Empty);
            foreach (var line in _mediator.Send(new ReadLinesFromFile.Request(dataFile)).Result
                         .Where(x => TheSoftwareGroupRecordType.Totals.IsMatch(x, 0)))
            {
                var theSoftwareGroupTotals = GetTotals(line).ToList();
                totals.AddRange(theSoftwareGroupTotals);
            }

            return result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<TheSoftwareGroupTotal>, Notification>>
        {
            public Request(string dataFile)
            {
                DataFile = dataFile;
            }

            public string DataFile { get; }
        }
    }

    public class TheSoftwareGroupTotal
    {
        public string Symbol { get; set; }
        public decimal MO { get; set; }
        public decimal IS { get; set; }
        public decimal Total { get; set; }
    }
}