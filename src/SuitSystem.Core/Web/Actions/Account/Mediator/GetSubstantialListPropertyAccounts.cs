using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
	[UsedImplicitly]
	public sealed class GetSubstantialListPropertyAccounts : RequestHandler<GetSubstantialListPropertyAccounts.Request, IEnumerable<EnterprisePropertyAccount>>
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSubstantialListPropertyAccounts(
			IRavenDbRepository ravenDbRepository,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IEnumerable<EnterprisePropertyAccount>>
		{
			public SubstantialListQueryModel QueryModel { get; }
			public int PropertyAccountCount { get; }

			public Request(SubstantialListQueryModel queryModel, int propertyAccountCount=int.MaxValue)
			{
				QueryModel = queryModel;
				PropertyAccountCount = propertyAccountCount;
			}
		}

		private IEnumerable<EnterprisePropertyAccount> Get(SubstantialListQueryModel queryModel, int propertyAccountCount)
		{
			HashSet<string> wantedSubjurisdictions = null;
			if (queryModel.SelectSubjurisdictions && queryModel.SubjurisdictionKeys.Count < queryModel.Jurisdiction.Subjurisdictions.Count)
			{
				wantedSubjurisdictions = queryModel.SubjurisdictionKeys.ToHashSet();
			}
			var activeJurisdictionKeys = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => x.Key).ToHashSet();
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = _mediator.Send(new BuildSubstantialListAccountQuery.Request(session, queryModel)).Result;
				var enterprisePropertyAccounts = session.GetAllFrom(query.OfType<EnterprisePropertyAccount>(), uint.MaxValue);
				var activeJurisdictionsOnly = enterprisePropertyAccounts.Where(x => activeJurisdictionKeys.Contains(x.JurisdictionKey));
				var modified = FilterIEnumerableOfEnterprisePropertyAccounts.RemoveNonQuarterPayTaxRecords(activeJurisdictionsOnly, queryModel, _mediator);
				var calculated = _mediator.Send(new PopulateTotalDuesForFiltering.Request(modified, queryModel, queryModel.NonDelinquent == Option_IncludeExclude.Exclude, queryModel.AccountsWithNoAttorneyFees == Option_IncludeExclude.Exclude, wantedSubjurisdictions)).Result.Cast<EnterprisePropertyAccount>();
				var filtered = FilterIEnumerableOfEnterprisePropertyAccounts.FilterByAmountRange(calculated, queryModel, wantedSubjurisdictions);
				var ordered = FilterIEnumerableOfEnterprisePropertyAccounts.OrderOutsideRaven(filtered, queryModel);
				foreach (var enterprisePropertyAccount in ordered.Take(propertyAccountCount))
				{
					yield return enterprisePropertyAccount;
				}
			}
		}

		protected override IEnumerable<EnterprisePropertyAccount> Handle(Request request)
		{
			return Get(request.QueryModel, request.PropertyAccountCount);
		}
	}
}