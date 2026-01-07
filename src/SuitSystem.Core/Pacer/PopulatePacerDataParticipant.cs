using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Pacer
{
    [UsedImplicitly]
    public sealed class PopulatePacerDataParticipant : RequestHandler<PopulatePacerDataParticipant.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulatePacerDataParticipant(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Populate(ICollection<string> group, Participant participant)
        {
            var firstLine = group.FirstOrDefault();
            if (firstLine is null)
            {
                return;
            }

            var nameLine = firstLine.Trim().TrimEnd('.');
            participant.Name = _mediator.Send(new CorrectPacerName.Request(nameLine)).Result;

            var postAddressLines = group.Reverse().TakeWhile(x => !Regex.IsMatch(x, ", [A-Za-z]{2} [0-9]{5}")).ToList();

            var addressLinesCount = group.Count - 1 - postAddressLines.Count;
            if (addressLinesCount > 0)
            {
                participant.Address = _mediator.Send(new ParsePacerDataAddress.Request(group.Skip(1).Take(addressLinesCount).ToArray())).Result;
            }

            if (postAddressLines.Any())
            {
                var ssn = postAddressLines.FirstOrDefault(x => x.StartsWith("SSN"));
                if (!(ssn is null))
                {
                    participant.SSN = ssn.Split(':').Last();
                }

                var ein = postAddressLines.FirstOrDefault(x => x.ToLower().StartsWith("tax id"));
                if (!(ein is null))
                {
                    participant.CorporateTaxId = ein.Split(':').Last().Trim();
                }

                var phoneLine = postAddressLines.FirstOrDefault(x => Regex.IsMatch(x, @"^[0-9\(\)\- \t]+$"));
                if (!(phoneLine is null))
                {
                    participant.Phone = _mediator.Send(new ParsePacerDataPhone.Request(phoneLine)).Result;
                }
            }
        }

        protected override void Handle(Request request)
        {
            Populate(request.Group, request.Participant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(IList<string> group, Participant participant)
            {
                Group = group;
                Participant = participant;
            }

            public IList<string> Group { get; }
            public Participant Participant { get; }
        }
    }
}