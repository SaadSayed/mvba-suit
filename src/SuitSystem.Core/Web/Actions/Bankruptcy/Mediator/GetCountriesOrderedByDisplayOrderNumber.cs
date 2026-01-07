using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetCountriesOrderedByDisplayOrderNumber : RequestHandler<GetCountriesOrderedByDisplayOrderNumber.Request, IOrderedEnumerable<Country>>
    {
        protected override IOrderedEnumerable<Country> Handle(Request request)
        {
            return Country.GetAll()
                .OrderBy(x => x.DisplayOrderNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IOrderedEnumerable<Country>>
        {
        }
    }
}