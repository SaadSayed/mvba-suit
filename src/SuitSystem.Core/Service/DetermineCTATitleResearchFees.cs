using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class DetermineCTATitleResearchFees : RequestHandler<DetermineCTATitleResearchFees.Request>
    {
        public static void Determine(IReadOnlyCollection<TaxOfficeModelForTemplates> taxOffices, Case @case)
        {
            // determine what the title research fee is
            var titleResearchFee = @case.GetTitleResearchFees();

            // determine which plaintiff to use
            var collectingParty = new Party();
            var foundCollectingParty = false;
            var parties = (@case.SuitType == SuitType.Suit || @case.SuitType == SuitType.TaxWarrant ? @case.Plaintiffs : @case.Intervenors)
                .Where(x => x.ClientType == ClientType.MvbaClient)
                .OrderBy(x => x.DisplayOrderNumber)
                .ToList();

            if (!parties.Any())
            {
                return;
            }

            // ReSharper disable once PossibleNullReferenceException
            foreach (var party in parties.Where(party => party.ClientSubjurisdiction.Jurisdiction.CollectsTitleResearchFee))
            {
                collectingParty = party;
                foundCollectingParty = true;
                break;
            }

            if (!foundCollectingParty)
            {
                collectingParty = parties.First();
            }

            // determine which tax office that party is in
            var collectingTaxOffice = new TaxOfficeModelForTemplates();
            foreach (var taxOffice in taxOffices.Where(taxOffice => taxOffice.Plaintiffs.Contains(collectingParty.Name)))
            {
                collectingTaxOffice = taxOffice;
            }

            // determine first real property
            var foundProperty = false;
            foreach (var propertyTaxStatement in collectingTaxOffice.PropertyTaxStatements)
            {
                propertyTaxStatement.CollectsTitleResearchFee = true;
                propertyTaxStatement.TitleResearchFee = titleResearchFee.Item1;
                foundProperty = true;
                break;
            }

            if (!foundProperty)
            {
                // just find the first real property
                foreach (var propertyTaxStatement in taxOffices.SelectMany(taxOffice => taxOffice.PropertyTaxStatements))
                {
                    propertyTaxStatement.CollectsTitleResearchFee = true;
                    propertyTaxStatement.TitleResearchFee = titleResearchFee.Item1;
                    break;
                }
            }
        }

        protected override void Handle(Request request)
        {
            Determine(request.TaxOffices, request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(IReadOnlyCollection<TaxOfficeModelForTemplates> taxOffices, Case @case)
            {
                TaxOffices = taxOffices;
                Case = @case;
            }

            public IReadOnlyCollection<TaxOfficeModelForTemplates> TaxOffices { get; }
            public Case Case { get; }
        }
    }
}