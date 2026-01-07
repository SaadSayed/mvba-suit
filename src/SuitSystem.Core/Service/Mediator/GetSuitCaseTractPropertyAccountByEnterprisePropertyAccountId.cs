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
	public sealed class GetSuitCaseTractPropertyAccountByEnterprisePropertyAccountId : RequestHandler<GetSuitCaseTractPropertyAccountByEnterprisePropertyAccountId.Request, TractPropertyAccount>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseTractPropertyAccountByEnterprisePropertyAccountId(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IDomainQuery<TractPropertyAccount>, IRequest<TractPropertyAccount>
		{
			private readonly string[] _encoded = new string[1];

			public Request(string enterprisePropertyAccountId)
			{
				_encoded[0] = enterprisePropertyAccountId;
			}

			public string EnterprisePropertyAccountId => _encoded[0];

            public Expression<Func<TractPropertyAccount, bool>> GetExpression(QueryProcessorType queryProcessorType)
            {
                return x => x.EnterprisePropertyAccountId == _encoded[0];
            }
        }

		protected override TractPropertyAccount Handle(Request request)
		{
			return _repository
				.Get(request);
		}
	}
}