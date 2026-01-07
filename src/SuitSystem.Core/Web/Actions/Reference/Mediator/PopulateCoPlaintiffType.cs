using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateCoPlaintiffType : RequestHandler<PopulateCoPlaintiffType.Request, Alert>
    {
        // ReSharper disable SuggestBaseTypeForParameter
        private static Alert Populate(IHavePopulateCoPlaintiffTypeFields source, CoPlaintiffType coPlaintiffType)
            // ReSharper restore SuggestBaseTypeForParameter
        {
            if (!source.IsValid<CoPlaintiffType>(out var alert))
            {
                return alert;
            }

            coPlaintiffType.Name = source.Name;
            coPlaintiffType.Inactive = false;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.CoPlaintiffType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public IHavePopulateCoPlaintiffTypeFields Source { get; }
            public CoPlaintiffType CoPlaintiffType { get; }

            public Request(IHavePopulateCoPlaintiffTypeFields source, CoPlaintiffType coPlaintiffType)
            {
                Source = source;
                CoPlaintiffType = coPlaintiffType;
            }
        }
    }
}