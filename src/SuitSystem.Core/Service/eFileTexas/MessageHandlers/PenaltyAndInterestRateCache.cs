using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    public class PenaltyAndInterestRateCache
    {
        private readonly Dictionary<string, PenaltyAndInterestRate[]> _groupedByName;

        public PenaltyAndInterestRateCache([NotNull] IMediator mediator)
        {
            var items = mediator.Send(new GetAllPenaltyAndInterestRates.Request()).Result;
            _groupedByName = items
                .GroupBy(x => x.Name)
                .ToDictionary(x => x.Key, x => x.ToArray());
        }

        [NotNull]
        public IList<PenaltyAndInterestRate> GetByName([NotNull] string name)
        {
            if (!_groupedByName.TryGetValue(name, out var rates))
            {
                return Array.Empty<PenaltyAndInterestRate>();
            }

            return rates;
        }
    }
}