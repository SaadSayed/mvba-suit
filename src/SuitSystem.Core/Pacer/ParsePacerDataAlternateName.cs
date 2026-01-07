using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Pacer
{
    [UsedImplicitly]
    public sealed class ParsePacerDataAlternateName : RequestHandler<ParsePacerDataAlternateName.Request, AlternateName>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        // ReSharper disable once MemberCanBeMadeStatic.Global
        public AlternateName Parse(string line)
        {
            line = line.Trim();
            var spaceIndex = line.IndexOf(' ');
            var typeKey = line.Substring(0, spaceIndex);
            var name = line.Substring(spaceIndex + 1).Trim();
            return new AlternateName
            {
                Name = name,
                NameType = AlternateNameType.GetFor(typeKey)
            };
        }

        protected override AlternateName Handle(Request request)
        {
            return Parse(request.Line);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AlternateName>
        {
            public Request(string line)
            {
                Line = line;
            }

            public string Line { get; }
        }
    }
}