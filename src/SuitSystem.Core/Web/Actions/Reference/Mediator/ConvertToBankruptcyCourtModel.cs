using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyCourtModel : RequestHandler<ConvertToBankruptcyCourtModel.Request, BankruptcyCourtModel>
    {
        private static BankruptcyCourtModel Convert(BankruptcyCourt bankruptcyCourt)
        {
            var model = new BankruptcyCourtModel
            {
                Id = bankruptcyCourt.Id.ToString(),
                Division = bankruptcyCourt.Division ?? "",
                District = bankruptcyCourt.District ?? "",
                City = bankruptcyCourt.City,
                State = new KeyAndDescriptionReactModel(bankruptcyCourt.State),
                Inactive = bankruptcyCourt.Inactive
            };
            return model;
        }

        protected override BankruptcyCourtModel Handle(Request request)
        {
            return Convert(request.BankruptcyCourt);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCourtModel>
        {
            public Request(BankruptcyCourt bankruptcyCourt)
            {
                BankruptcyCourt = bankruptcyCourt;
            }

            public BankruptcyCourt BankruptcyCourt { get; }
        }
    }
}