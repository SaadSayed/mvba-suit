using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class CreateNewSuitAccountAuditFiles : RequestHandler<CreateNewSuitAccountAuditFiles.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateNewSuitAccountAuditFiles(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {

        }

        protected override Alert Handle(Request request)
        {
            return Create();
        }

        private Alert Create()
        {
            var jurisdictions = _mediator.GetAllJurisdictions();
            var outputDir = _mediator.Send(new GetSuitAccountAuditOutputDirectory.Request()).Result;
            var numFilesWritten = 0;

            try
            {
                foreach (var jurisdiction in jurisdictions)
                {

                    List<AccountAuditSearchIndexRow> accounts;
                    using (var session = _ravenDbRepository.OpenSessionForQuery)
                    {
                        var query = session.Query<AccountAuditSearchIndexRow, AccountAuditSearchIndex>()
                            .Where(x => x.JurisdictionKey == jurisdiction.Key)
                            .ProjectInto<AccountAuditSearchIndexRow>()
                            .OrderBy(x => x.EnterprisePropertyAccountId);
                        accounts = session.GetAllFrom(query)
                            .ToList();
                    }

                    if (!accounts.Any())
                    {
                        continue;
                    }

                    var results = new List<SuitAccountAuditInfo>();

                    foreach (var account in accounts)
                    {
                        var currentActiveSuit = _mediator.Send(new GetCurrentActiveSuitForEnterprisePropertyAccount.Request(account.EnterprisePropertyAccountId, account.MvbaSuitCauseNumber, account.EarliestDelinquencyDate)).Result;
                        var accountClientSuit = new SuitInformation { CauseNumber = account.ClientSuitCauseNumber, JudgmentDate = account.ClientJudgmentDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC() };
                        var accountMvbaSuit = new SuitInformation { CauseNumber = account.MvbaSuitCauseNumber, JudgmentDate = account.MvbaJudgmentDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC() };

                        if (accountMvbaSuit.JudgmentDate <= account.EarliestDelinquencyDate)
                        {
                            accountMvbaSuit.Comment = "Account MVBA suit information shows a judgment, but the judgment date is before the tax record with the earliest delinquency date";
                        }

                        if (accountClientSuit.JudgmentDate <= account.EarliestDelinquencyDate)
                        {
                            accountClientSuit.Comment = "Account client suit information shows a judgment, but the judgment date is before the tax record with the earliest delinquency date";
                        }


                        if (ProcessTdhcaMobileHomeLiens.StringsMatchWithoutPunctuation(currentActiveSuit.CauseNumber, accountMvbaSuit.CauseNumber)
                            // ReSharper disable once ArrangeRedundantParentheses - want to emphasize the order of operations with parentheses.
                            && ((!currentActiveSuit.JudgmentDate.HasValue && !accountMvbaSuit.JudgmentDate.HasValue) || currentActiveSuit.JudgmentDate?.Date == accountMvbaSuit.JudgmentDate?.Date))
                        {
                            continue;
                        }

                        var suitAccountAuditInfo = new SuitAccountAuditInfo(jurisdiction, account, currentActiveSuit);
                        results.Add(suitAccountAuditInfo);

                        ProcessTdhcaMobileHomeLiens.PopulateCauseNumbersAndJudgmentDates(suitAccountAuditInfo, accountClientSuit, accountMvbaSuit, currentActiveSuit, account.SuitInformationSource);
                    }

                    if (!results.Any())
                    {
                        continue;
                    }

                    var outputFilePath = Path.Combine(outputDir, jurisdiction.Key + ".suit_account_audit.csv");
                    _mediator.Send(new WriteSuitAccountAuditFile.Request(outputFilePath, results)).Wait();
                    numFilesWritten++;
                }
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }
            return Alert.Success(numFilesWritten + " file" + (numFilesWritten == 1 ? "" : "s") + " written.");
        }

    }
}