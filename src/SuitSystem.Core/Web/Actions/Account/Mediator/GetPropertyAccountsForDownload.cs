using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyAccountsForDownload : RequestHandler<GetPropertyAccountsForDownload.Request, IEnumerable<SubstantialListAccount>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertyAccountsForDownload(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<SubstantialListAccount> Get(SubstantialListQueryModel queryModel, int propertyAccountCount)
        {
            HashSet<string> wantedSubjurisdictionKeys = null;
            if (queryModel.SelectSubjurisdictions && queryModel.SubjurisdictionKeys.Count < queryModel.Jurisdiction.Subjurisdictions.Count)
            {
                wantedSubjurisdictionKeys = queryModel.SubjurisdictionKeys.ToHashSet();
            }

            var userCache = _mediator.CreateUserCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            var accounts = _mediator.Send(new GetSubstantialListPropertyAccounts.Request(queryModel, propertyAccountCount)).Result
                .Select(x => _mediator.Send(new ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel.Request(x, queryModel.Jurisdiction, wantedSubjurisdictionKeys, queryModel, userCache, subjurisdictionCache)).Result);
            var filtered = GetPropertyAccountsForSearchAngular.FilterByAmountRange(accounts, queryModel);
            var ordered = FilterIEnumerableOfEnterprisePropertyAccounts.OrderOutsideRaven(filtered, queryModel);
            var converted = ordered.Select(x => _mediator.Send(new ConvertToSubstantialListAccount.Request(x)).Result);
            return converted;
        }

        protected override IEnumerable<SubstantialListAccount> Handle(Request request)
        {
            return Get(request.QueryModel, request.PropertyAccountCount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<SubstantialListAccount>>
        {
            public Request(SubstantialListQueryModel queryModel, int propertyAccountCount)
            {
                QueryModel = queryModel;
                PropertyAccountCount = propertyAccountCount;
            }

            public SubstantialListQueryModel QueryModel { get; }
            public int PropertyAccountCount { get; }
        }
    }
}