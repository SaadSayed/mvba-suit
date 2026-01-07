using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToNonMvbaClientTractModel2 : RequestHandler<ConvertToNonMvbaClientTractModel2.Request, NonMvbaClientTractAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToNonMvbaClientTractModel2(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private NonMvbaClientTractAngularModel GetNonMvbaClient(Tract source)
        {
            var nonMvbaClient = new NonMvbaClientTractAngularModel
            {
                AddParty = GetAddParty(source),
                TractId = source.Id,
                NonMvbaTractClients = source.NonMvbaClients
                    .Select(GetNonMvbaClientTractListItemModel)
                    .ToList()
            };
            nonMvbaClient.HasNonMvbaClients = nonMvbaClient.AddParty.Values.Any() || nonMvbaClient.NonMvbaTractClients.Any();
            nonMvbaClient.Validation = new ValidationModel(_validationService.For<NonMvbaClientTractAngularModel, NonMvbaClientTractAngularModel>().GetValidations(nonMvbaClient));
            return nonMvbaClient;
        }

        private DropDownListModel GetAddParty(Tract source)
        {
            var dropDownListModel = new DropDownListModel(); // used to populate Party list in Add Intervenor Taxes so should only be intervenors
            dropDownListModel.Values = _mediator.Send(new GetNonMvbaClients.Request(source)).Result
                .Where(x => x.PartyType == SuitCaseEntityType.Intervenor || x.PartyType == SuitCaseEntityType.Plaintiff)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => new KeyValue(x.Id, x.Name))
                .ToList();
            return dropDownListModel;
        }

        private static NonMvbaClientTractListItemModel GetNonMvbaClientTractListItemModel(NonMvbaClientTract x)
        {
            return new NonMvbaClientTractListItemModel
            {
                Id = x.Id,
                PartyId = x.Party.Id,
                PartyName = x.Party.Name,
                TaxYears = x.TaxYear,
                TotalDue = x.TotalDue,
                AmountNotProvided = x.AmountNotProvided,
                NoTaxesDue = x.NoTaxesDue
            };
        }

        protected override NonMvbaClientTractAngularModel Handle(Request request)
        {
            return GetNonMvbaClient(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<NonMvbaClientTractAngularModel>
        {
            public Request(Tract source)
            {
                Source = source;
            }

            public Tract Source { get; }
        }
    }
}