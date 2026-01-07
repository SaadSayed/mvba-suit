using System;
using System.Linq.Expressions;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetSuitCaseByCauseNumber : RequestHandler<GetSuitCaseByCauseNumber.Request, Case>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseByCauseNumber(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IDomainQuery<Case>, IRequest<Case>
		{
			private readonly string[] _encoded = new string[1];

			public Request(string causeNumber)
			{
				_encoded[0] = causeNumber;
			}

			public string CauseNumber => _encoded[0];

            public Expression<Func<Case, bool>> GetExpression(QueryProcessorType queryProcessorType)
            {
                return x => x.CauseNumber == _encoded[0];
            }
        }

		protected override Case Handle(Request request)
		{
			return _repository.Get(request);
		}
	}
	[UsedImplicitly]
	public sealed class TryGetSuitCaseByCauseNumber : RequestHandler<TryGetSuitCaseByCauseNumber.Request, Case>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetSuitCaseByCauseNumber(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IDomainQuery<Case>, IRequest<Case>
		{
			private readonly string[] _encoded = new string[1];

			public Request(string causeNumber)
			{
				_encoded[0] = causeNumber;
			}

			public string CauseNumber => _encoded[0];

            public Expression<Func<Case, bool>> GetExpression(QueryProcessorType queryProcessorType)
            {
                return x => x.CauseNumber == _encoded[0];
            }
        }

		protected override Case Handle(Request request)
		{
			return _repository.TryGet(request);
		}
	}
}