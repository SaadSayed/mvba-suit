using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyCourt : RequestHandler<CreateBankruptcyCourt.Request, ReactResponseModel<BankruptcyCourtModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyCourt(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private ReactResponseModel<BankruptcyCourtModel> Save(IHavePopulateBankruptcyCourtFields request)
        {
            var state = State.GetFor(request.StateKey);

            // reuse existing court if there's a match
            var bankruptcyCourt = TryGetByStateDistrictDivisionAndCity(state, request.District, request.Division, request.City) ?? new BankruptcyCourt();

            var populateAlert = _mediator.Send(new PopulateBankruptcyCourt.Request(request, bankruptcyCourt)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyCourtModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(bankruptcyCourt);

            var alert = notification.BuildAlert<BankruptcyCourt>(Operation.Save);

            var model = _mediator.Send(new ConvertToBankruptcyCourtModel.Request(bankruptcyCourt)).Result;
            return new ReactResponseModel<BankruptcyCourtModel>(model, alert);
        }

        private BankruptcyCourt TryGetByStateDistrictDivisionAndCity(State state, string district, string division, string city)
        {
            var court = _repository
                .GetAll(new GetBankruptcyCourtByDistrictDivisionAndCity(district, division, city))
                .SingleOrDefault(x => x.State == state);
            return court;
        }

        protected override ReactResponseModel<BankruptcyCourtModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyCourtModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyCourtModel>>, IHavePopulateBankruptcyCourtFields
        {
            [TsNotNull]
            public string City { get; set; } = "";
            [TsNull]
            public string District { get; set; }
            [TsNull]
            public string Division { get; set; }
            [TsNotNull]
            public string StateKey { get; set; } = "";
        }
    }
}