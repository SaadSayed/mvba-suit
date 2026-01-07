using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Pacer
{
    [UsedImplicitly]
    public sealed class ParsePacerDataAddress : RequestHandler<ParsePacerDataAddress.Request, Address>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ParsePacerDataAddress(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Address Parse(IList<string> group)
        {
            var address = new Address();
            if (group.Any())
            {
                address.Street = string.Join(" ", group.Take(group.LastIndex()).Select(x => x.Trim()).ToArray());
                var cityStateZip = group.Last();
                var commaIndex = cityStateZip.IndexOf(',');
                address.City = cityStateZip.Substring(0, commaIndex);
                cityStateZip = cityStateZip.Substring(1 + 1 + commaIndex);
                var stateAndZip = cityStateZip.Split(' ');
                address.State = _mediator.GetStatesForCountryOrderedByDisplayOrderNumber(Country.UnitedStates)
                    .SingleOrDefault(x => x.StateCode.Equals(stateAndZip[0], StringComparison.InvariantCultureIgnoreCase));
                var zipCode = stateAndZip[1];
                var zipCodeParts = zipCode.Split('-');
                address.ZipCode = zipCodeParts.First();
                if (zipCodeParts.Length > 1)
                {
                    address.ZipPlus = zipCodeParts.Last();
                }
            }

            return address;
        }

        protected override Address Handle(Request request)
        {
            return Parse(request.Group);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Address>
        {
            public Request(IList<string> group)
            {
                Group = group;
            }

            public IList<string> Group { get; }
        }
    }
}