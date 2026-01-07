using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Dataload;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetSplitAccountsForTheSoftwareGroupFromRaven : RequestHandler<GetSplitAccountsForTheSoftwareGroupFromRaven.Request, List<TheSoftwareGroupSplitAccountInfo>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSplitAccountsForTheSoftwareGroupFromRaven(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        protected override List<TheSoftwareGroupSplitAccountInfo> Handle(Request request)
        {
            List<TheSoftwareGroupSplitAccountInfo> ravenAccounts;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<EnterprisePropertyAccount, PropertyAccountIndex>(session)
                    .Where(x => x.JurisdictionKey == request.JurisdictionKey);
                ravenAccounts = session
                    .GetAllFrom(query, uint.MaxValue)
                    .Select(x => GetSplitAccountInfo(request, x))
                    .Where(x => x.TheirAccountNumber != x.OurAccountNumber)
                    .ToList();
            }

            return ravenAccounts;
        }

        private static TheSoftwareGroupSplitAccountInfo GetSplitAccountInfo(Request request, EnterprisePropertyAccount x)
        {
            return new TheSoftwareGroupSplitAccountInfo
            {
                JurisdictionKey = request.JurisdictionKey,
                TheirAccountNumber = x.AccountNumber == x.GeoNumber ? x.GeoNumber : x.AccountNumber.TrimEnd("ABCDEF".ToCharArray()),
                TheirGeoNumber = x.GeoNumber,
                OurAccountNumber = x.AccountNumber,
                Name = x.OwnerName,
                Street = x.OwnerAddress?.Street,
                City = x.OwnerAddress?.City,
                State = x.OwnerAddress?.State,
                Zip = x.OwnerAddress?.ZipCode,
                ZipPlus = x.OwnerAddress?.ZipPlus,
                Source = "RAVEN"
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<TheSoftwareGroupSplitAccountInfo>>
        {
            public Request(string jurisdictionKey)
            {
                JurisdictionKey = jurisdictionKey;
            }

            public string JurisdictionKey { get; }
        }
    }
}