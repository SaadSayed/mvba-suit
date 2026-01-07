using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetMonths : RequestHandler<GetMonths.Request, IEnumerable<Month>>
    {
        protected override IEnumerable<Month> Handle(Request request)
        {
            return new List<Month>
            {
                new Month(1, "January"),
                new Month(2, "February"),
                new Month(3, "March"),
                new Month(4, "April"),
                new Month(5, "May"),
                new Month(6, "June"),
                new Month(7, "July"),
                new Month(8, "August"),
                new Month(9, "September"),
                new Month(10, "October"),
                new Month(11, "November"),
                new Month(12, "December")
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Month>>
        {
        }
    }
}