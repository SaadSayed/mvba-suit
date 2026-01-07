using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb.AggregateRootConverters
{
    [UsedImplicitly]
    public class BankruptcyCaseToRavenBankruptcyCaseConverter : IAggregateRootConverter
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyCaseToRavenBankruptcyCaseConverter(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(Type type)
        {
            return type == typeof(RavenBankruptcyCase);
        }

        [CanBeNull]
        public object Get(int id)
        {
            // This is the fallback when RavenDbRepository.Get<RavenBankruptcyCase>(id) returns null
            // which can happen if it isn't indexed yet.
            // We try to get it from SQL Server instead.

            var @case = _mediator.TryGetBankruptcyCase(id);
            if (@case is null)
            {
                return null;
            }
            var converted = _mediator.ToRavenBankruptcyCase(@case);
            return converted;
        }
    }
}