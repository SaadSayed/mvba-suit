using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Suit;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseTract : RequestHandler<ConvertToSuitCaseTract.Request, Tract>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseTract(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Tract Convert(EnterprisePropertyAccount source)
        {
            var tractPropertyAccount = new TractPropertyAccount();
            _mediator.Send(new PopulateSuitTractPropertyAccount.Request(source, tractPropertyAccount)).Wait();
            var tract = Convert(new[] { tractPropertyAccount });
            return tract;
        }

        private Tract Convert([NotNull, ItemNotNull] IEnumerable<EnterprisePropertyAccount> source)
        {
            var tractPropertyAccounts = new List<TractPropertyAccount>();
            foreach (var epa in source)
            {
                var tractPropertyAccount = new TractPropertyAccount();
                _mediator.Send(new PopulateSuitTractPropertyAccount.Request(epa, tractPropertyAccount)).Wait();
                tractPropertyAccounts.Add(tractPropertyAccount);
            }

            var tract = Convert(tractPropertyAccounts);
            return tract;
        }

        public Tract Convert([NotNull] IList<TractPropertyAccount> source)
        {
            var tractPropertyAccount = source.FirstOrDefault();
            if (tractPropertyAccount is null)
            {
                return new Tract();
            }

            var tract = tractPropertyAccount.MapTo<Tract>(p => p.Id);
            tract.AccountNumber = _mediator.Send(new GetDisplayAccountNumberForMultipleTractPropertyAccounts.Request(source)).Result;
            source.ForEach(tract.TractPropertyAccounts.Add);
            return tract;
        }

        public Tract Convert(IHavePopulateSuitTractFields source, Tract tract)
        {
            tract.LegalDescription = source.LegalDescription?.Trim();
            tract.AssessedName = source.AssessedName?.Trim();
            tract.DeedReference = source.DeedReference?.Trim();
            // ReSharper disable once AssignNullToNotNullAttribute
            tract.AccountNumber = source.AccountNumber?.Trim().EmptyToNull();
            tract.AccountType = PropertyAccountType.GetFor(source.PropertyType.SelectedValue?.Key).OrDefault();
            tract.MarketValue = source.MarketValue.GetValueOrDefault();
            tract.SitusAddress = _mediator.Send(new ConvertToAddress.Request(source.SitusAddress)).Result;
            tract.MobileHomeLienType = source.MobileHomeLien.LienType.SelectedValue?.Key is null ? null : MobileHomeLienType.GetFor(source.MobileHomeLien.LienType.SelectedValue.Key);
            tract.MobileHomeNumber = source.MobileHomeLien.Number?.Trim();
            foreach (var item in source.NonMvbaClient.NonMvbaTractClients)
            {
                var nonMvbaClientTract = tract.NonMvbaClients.FirstOrDefault(x => x.Id == item.Id);
                if (!(nonMvbaClientTract is null))
                {
                    nonMvbaClientTract.TaxYear = item.TaxYears;
                    nonMvbaClientTract.TotalDue = item.AmountNotProvided ? null : item.TotalDue;
                    nonMvbaClientTract.AmountNotProvided = item.AmountNotProvided;
                    nonMvbaClientTract.NoTaxesDue = item.NoTaxesDue;
                }
            }

            UpdateDefendants(source, tract);
            return tract;
        }

        private void UpdateDefendants(IHavePopulateSuitTractFields source, Tract tract)
        {
            if (source.TractDefendants is null)
            {
                return;
            }
            var activeDefendants = tract.ActiveDefendants.ToList();
            var defendantsThatWereLinked = activeDefendants.Select(x => x.Id).ToHashSet();
            var added = source.TractDefendants.Where(x => x.Selected).Select(x => x.Id).Where(x => !defendantsThatWereLinked.Contains(x)).ToList();
            var removed = defendantsThatWereLinked.Where(x => source.TractDefendants.Where(y => !y.Selected).Select(y => y.Id).Contains(x)).ToList();

            foreach (var toRemove in activeDefendants.Where(x => removed.Contains(x.Id)))
            {
                toRemove.UnlinkTract(tract);
            }

            foreach (var toAdd in _repository.GetAll(new GetMultipleDomainEntitiesById<Defendant>(added)))
            {
                toAdd.LinkTract(tract);
            }
        }

        protected override Tract Handle(Request request)
        {
            if (!(request.EnterprisePropertyAccount is null))
            {
                return Convert(request.EnterprisePropertyAccount);
            }

            if (!(request.EnterprisePropertyAccounts is null))
            {
                return Convert(request.EnterprisePropertyAccounts);
            }

            if (!(request.TractPropertyAccounts is null))
            {
                return Convert(request.TractPropertyAccounts);
            }

            return Convert(request.TractModel, request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tract>
        {
            public Request([NotNull] IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts)
            {
                EnterprisePropertyAccounts = enterprisePropertyAccounts;
            }

            public Request([NotNull] IList<TractPropertyAccount> tractPropertyAccounts)
            {
                TractPropertyAccounts = tractPropertyAccounts;
            }

            public Request([NotNull] IHavePopulateSuitTractFields tractModel, Tract tract)
            {
                TractModel = tractModel;
                Tract = tract;
            }

            public Request([NotNull] EnterprisePropertyAccount enterprisePropertyAccount)
            {
                EnterprisePropertyAccount = enterprisePropertyAccount;
            }

            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
            public IHavePopulateSuitTractFields TractModel { get; }
            public Tract Tract { get; }
            public IList<TractPropertyAccount> TractPropertyAccounts { get; }
            public IEnumerable<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
        }
    }
}