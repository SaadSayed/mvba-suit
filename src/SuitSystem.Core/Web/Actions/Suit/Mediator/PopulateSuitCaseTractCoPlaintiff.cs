using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSuitCaseTractCoPlaintiff : RequestHandler<PopulateSuitCaseTractCoPlaintiff.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateSuitCaseTractCoPlaintiff(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateTractCoPlaintiffFields source, TractCoPlaintiff tractCoPlaintiff)
        {
            if (!source.IsValid<TractCoPlaintiff>(out var alert))
            {
                return alert;
            }

            tractCoPlaintiff.AccountNumber = source.AccountNumber;
            // ReSharper disable once PossibleNullReferenceException
            tractCoPlaintiff.CommonCoPlaintiff = _mediator.GetCommonCoPlaintiff(source.CommonCoPlaintiff.SelectedValue.Id); // checked

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.TractCoPlaintiff);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateTractCoPlaintiffFields source, TractCoPlaintiff tractCoPlaintiff)
            {
                Source = source;
                TractCoPlaintiff = tractCoPlaintiff;
            }

            public IHavePopulateTractCoPlaintiffFields Source { get; }
            public TractCoPlaintiff TractCoPlaintiff { get; }
        }
    }
}