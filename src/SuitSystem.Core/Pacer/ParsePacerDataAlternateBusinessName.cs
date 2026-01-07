using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Pacer
{
    [UsedImplicitly]
    public sealed class ParsePacerDataAlternateBusinessName : RequestHandler<ParsePacerDataAlternateBusinessName.Request, AlternateBusinessName>
    {
        private static AlternateBusinessName Parse(string line)
        {
            line = line.Trim();
            var spaceIndex = line.IndexOf(' ');
            var typeKey = line.Substring(0, spaceIndex);
            var name = line.Substring(spaceIndex + 1).Trim();
            return new AlternateBusinessName
            {
                Name = name,
                NameType = AlternateBusinessNameType.GetFor(typeKey)
            };
        }

        protected override AlternateBusinessName Handle(Request request)
        {
            return Parse(request.Line);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AlternateBusinessName>
        {
            public Request(string line)
            {
                Line = line;
            }

            public string Line { get; }
        }
    }
}