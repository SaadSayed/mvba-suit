using System;
using System.Linq.Expressions;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner : RequestHandler<TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner.Request, WorkingSet>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IDomainQuery<WorkingSet>, IRequest<WorkingSet>
		{
			private readonly User _owner;
			private readonly int _referenceId;
			private readonly WorkingSetType _workingSetType;

			public Request(WorkingSetType workingSetType, int referenceId, User owner)
			{
				_workingSetType = workingSetType;
				_referenceId = referenceId;
				_owner = owner;
			}

            public Expression<Func<WorkingSet, bool>> GetExpression(QueryProcessorType queryProcessorType)
            {
                return x => x.ReferenceId == _referenceId && x.WorkingSetType == _workingSetType && x.Owner == _owner;
            }
        }

		protected override WorkingSet Handle(Request request)
		{
			return _repository.TryGet(request);
		}
	}
}