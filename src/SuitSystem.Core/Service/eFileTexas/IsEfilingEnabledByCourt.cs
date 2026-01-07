using System;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TexasCourtFiling.Domain.eFileTexas.Messages;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class IsEfilingEnabledByCourt : RequestHandler<IsEfilingEnabledByCourt.Request, Tuple<bool, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public IsEfilingEnabledByCourt(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<bool, Notification> Get(string courtCode)
        {
            var policy = _mediator.GetCourtPolicy(courtCode);
            return IsEfilingEnabledByTheCourt(courtCode, policy);
        }

        private Tuple<bool, Notification> IsEfilingEnabledByTheCourt([NotNull] string courtCode, [NotNull] Tuple<PolicyResponse, Notification> policy, [NotNull] EFileTexasCaseFilingEnvelope dbEnvelope)
        {
            var result = IsEfilingEnabledByTheCourt(courtCode, policy);
            if (result.Item2.IsValid)
            {
                return new Tuple<bool, Notification>(true, Notification.Empty); // continue
            }

            dbEnvelope.ErrorMessage = result.ToString();
            try
            {
                _mediator.SaveToSqlServer(dbEnvelope);
            }
            catch (Exception dbException)
            {
                // in case DB is in bad state
                var message = "Caught exception saving error due to disabled filing by court for case " + dbEnvelope.Case.GetCaseNumber() + " - " + dbException.Message;
                efileErrorsLogger.Error(message);
                // continue so we can report the original problem
            }

            efileErrorsLogger.Error("can't submit filing - court has disabled eFiling, case " + dbEnvelope.Case.GetCaseNumber() + " error: " + dbEnvelope.ErrorMessage);
            return new Tuple<bool, Notification>(false, Notification.Empty); // bail
        }

        [NotNull]
        private static Tuple<bool, Notification> IsEfilingEnabledByTheCourt([NotNull] string courtCode, [NotNull] Tuple<PolicyResponse, Notification> policy)
        {
            if (!policy.Item2.IsValid)
            {
                return new Tuple<bool, Notification>(false, Notification.Empty);
            }

            if (policy.Item1.SupportedOperations.All(x => x != "RecordFiling"))
            {
                var notification = Notification.ErrorFor("Court {0} does not support the RecordFiling operation.", courtCode);
                return new Tuple<bool, Notification>(false, notification);
            }

            if (policy.Item1.SupportedCaseType?.All(x => x != "Civil" && x != "CourtCase" /*hays*/) == true)
            {
                var notification = Notification.ErrorFor("Court {0} does not support Civil cases.", courtCode);
                return new Tuple<bool, Notification>(false, notification);
            }

            return new Tuple<bool, Notification>(true, Notification.Empty);
        }

        protected override Tuple<bool, Notification> Handle(Request request)
        {
            var efilingApi = _mediator.GetEFilingApi();
            if (efilingApi == EFilingApi.USLegalPro)
            {
                return new Tuple<bool, Notification>(true, Notification.Empty);
            }

            if (!(request.DbEnvelope is null) && !(request.Policy is null))
            {
                return IsEfilingEnabledByTheCourt(request.CourtCode, request.Policy, request.DbEnvelope);
            }

            return !(request.Policy is null)
                ? IsEfilingEnabledByTheCourt(request.CourtCode, request.Policy)
                : Get(request.CourtCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<bool, Notification>>
        {
            public Request([NotNull] string courtCode)
            {
                CourtCode = courtCode;
            }

            public Request([NotNull] string courtCode, [NotNull] Tuple<PolicyResponse, Notification> policy)
            {
                CourtCode = courtCode;
                Policy = policy;
            }

            public Request([NotNull] string courtCode, [NotNull] Tuple<PolicyResponse, Notification> policy, [NotNull] EFileTexasCaseFilingEnvelope dbEnvelope)
            {
                CourtCode = courtCode;
                Policy = policy;
                DbEnvelope = dbEnvelope;
            }

            public string CourtCode { get; }
            public Tuple<PolicyResponse,Notification> Policy { get; }
            public EFileTexasCaseFilingEnvelope DbEnvelope { get; }
        }
    }
}