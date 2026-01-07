using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetCanAddTractToSale : RequestHandler<GetCanAddTractToSale.Request, Alert>
    {
        public static readonly string TractCannotBeAddedWithoutFileDateToSaleErrorMessage = "Tract cannot be added to Sale as the case has not been filed.";
        public static readonly string TractCannotBeAddedWithoutJudgmentDateToSaleErrorMessage = "Tract cannot be added to Sale as the judgment has not been taken.";

        private static Alert Get(Tract tract)
        {
            var @case = tract.Case;
            if (!@case.FileDate.HasValue)
            {
                return Alert.Failure(TractCannotBeAddedWithoutFileDateToSaleErrorMessage);
            }

            if (!@case.HasJudgment)
            {
                return Alert.Failure(TractCannotBeAddedWithoutJudgmentDateToSaleErrorMessage);
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Get(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}