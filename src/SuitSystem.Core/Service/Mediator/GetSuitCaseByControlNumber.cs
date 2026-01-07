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
	public sealed class GetSuitCaseByControlNumber : RequestHandler<GetSuitCaseByControlNumber.Request, Case>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseByControlNumber(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IDomainQuery<Case>, IRequest<Case>
		{
			private readonly string[] _encoded = new string[1];

			public Request(string controlNumber)
			{
				_encoded[0] = controlNumber;
			}

			public string ControlNumber => _encoded[0];

            public Expression<Func<Case, bool>> GetExpression(QueryProcessorType queryProcessorType)
            {
                return x => x.ControlNumber == _encoded[0];
            }
        }

		protected override Case Handle(Request request)
		{
			return _repository
				.Get(request);
		}
	}
	[UsedImplicitly]
	public sealed class TryGetSuitCaseByControlNumber : RequestHandler<TryGetSuitCaseByControlNumber.Request, Case>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetSuitCaseByControlNumber(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IDomainQuery<Case>, IRequest<Case>
		{
			private readonly string[] _encoded = new string[1];

			public Request(string controlNumber)
			{
				_encoded[0] = controlNumber;
			}

			public string ControlNumber => _encoded[0];

            public Expression<Func<Case, bool>> GetExpression(QueryProcessorType queryProcessorType)
            {
                return x => x.ControlNumber == _encoded[0];
            }
        }

		protected override Case Handle(Request request)
		{
			return _repository
				.TryGet(request);
		}
	}
}