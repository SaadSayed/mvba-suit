using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb.AggregateRootConverters
{
	[UsedImplicitly]
	public class AggregateRootConverter : IAggregateRootConverter
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public AggregateRootConverter(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool IsMatch(Type type)
		{
			return type == typeof(RavenSuitCase);
		}

        [CanBeNull]
        public object Get(int id)
		{
			var @case = _mediator.TryGetSuitCase(id);
			if (@case is null)
			{
				return null;
			}
			var converted = _mediator.ToRavenSuitCase(@case);
			return converted;
		}
	}
}