using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    [UsedImplicitly]
    public sealed class RecalculateTaxesForJurisdictionOrSubjurisdictionAsync : RequestHandler<RecalculateTaxesForJurisdictionOrSubjurisdictionAsync.Request, Notification<ResultType>>
    {
        public static readonly string RecalcReasonFieldChanged = "A calculation field changed";

        private static readonly ILog impactMessages = LogManager.GetLogger(ChatImpactMessagesAppender.ConfigLabel);
        private readonly ICachingRepository _cachingRepository;
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RecalculateTaxesForJurisdictionOrSubjurisdictionAsync(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            ICachingRepository cachingRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _cachingRepository = cachingRepository;
        }

        private Notification<ResultType> Recalculate([NotNull] string jurisdictionCode, [CanBeNull] string subjurisdictionKey, bool requestForNextMonth, bool calculationFieldChanged)
        {
            // ReSharper disable once PossibleInvalidOperationException
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionCode);
            var calculationDate = _mediator.CurrentTaxCalculationDate();
            if (requestForNextMonth)
            {
                calculationDate = calculationDate.NextMonth;
            }

            UpdateEnterprisePropertyAccountTaxes(jurisdiction, calculationDate, subjurisdictionKey, calculationFieldChanged);
            UpdateOneOffEnterprisePropertyAccountTaxes(jurisdiction, calculationDate, subjurisdictionKey, calculationFieldChanged);

            return new Notification<ResultType>
            {
                Item = ResultType.Processed
            };
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private void UpdateEnterprisePropertyAccountTaxes(Jurisdiction jurisdiction, CalculationDate currentCalculationDate, string subjurisdictionKey, bool calculationFieldChanged)
        {
            var nextTaxCalculationDate = currentCalculationDate.NextMonth;
            List<EnterprisePropertyAccount> accounts;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                    .Where(x => x.JurisdictionKey == jurisdiction.Key);
                if (!(subjurisdictionKey is null) &&
                    !calculationFieldChanged) // SubjurisdictionKeys may not have the key if the subjurisdiction was not a client
                {
                    query = query.Where(x => x.SubjurisdictionKeys.Contains(subjurisdictionKey));
                }

                accounts = session.GetAllFrom(query).Where(x => x.TaxRecords.Any() || (!(x.NonClientTaxRecords is null) && x.NonClientTaxRecords.Any())).ToList();
            }

            var countBefore = accounts.Count;
            if (countBefore == 0)
            {
                return;
            }

            impactMessages.Info("Updating RavenDb taxes for " + accounts.Count + " of " + countBefore + " accounts in " + jurisdiction.ContractSortName);

            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            foreach (var group in accounts.InSetsOf(512))
            {
                var saved = new List<EnterprisePropertyAccount>();
                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2), false);
                    foreach (var propertyAccount in group)
                    {
                        var hashBefore = propertyAccount.Hash;
                        bool taxRecordsChanged;
                        {
                            // migrate tax records for active/inactive subjurisdictions to the right place if necessary
                            var activeTaxRecordsBefore = propertyAccount.TaxRecords.OrderBy(x => x.TaxYear).ThenBy(x => x.SubjurisdictionKey).ThenBy(x => x.BaseTax).Select(x => x.TaxYear + x.SubjurisdictionKey + x.BaseTax).Join("|");
                            var taxRecords = propertyAccount.TaxRecords
                                .Concat(propertyAccount.NonClientTaxRecords ?? new List<TaxRecord>())
                                .GroupBy(x =>
                                {
                                    var subjurisdiction = subjurisdictionCache.TryGet(x.SubjurisdictionKey);
                                    return !(subjurisdiction is null) && subjurisdiction.IsClientForProcessing;
                                })
                                .ToDictionary(x => x.Key ? "Active" : "Inactive", x => x.ToList());
                            propertyAccount.TaxRecords = taxRecords.TryGetValue("Active", out var activeTaxRecords) ? activeTaxRecords : new List<TaxRecord>();
                            propertyAccount.NonClientTaxRecords = taxRecords.TryGetValue("Inactive", out var inactiveTaxRecords) ? inactiveTaxRecords : null;
                            var activeTaxRecordsAfter = propertyAccount.TaxRecords.OrderBy(x => x.TaxYear).ThenBy(x => x.SubjurisdictionKey).ThenBy(x => x.BaseTax).Select(x => x.TaxYear + x.SubjurisdictionKey + x.BaseTax).Join("|");
                            taxRecordsChanged = activeTaxRecordsAfter != activeTaxRecordsBefore;
                        }

                        _mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(propertyAccount, currentCalculationDate, subjurisdictionCache)).Wait();
                        _mediator.Send(new UpdateTaxRecordNextTotalDues.Request(propertyAccount, nextTaxCalculationDate, subjurisdictionCache)).Wait();
                        if (taxRecordsChanged || propertyAccount.Hash != hashBefore)
                        {
                            saved.Add(propertyAccount);
                            session.Store(propertyAccount);
                        }
                    }

                    if (!saved.Any())
                    {
                        continue;
                    }

                    session.SaveChanges("recalculate taxes in " + jurisdiction.Key);
                }

                var lastAccount = saved.Last();
                List<EnterprisePropertyAccount> items;
                do
                {
                    using (var session = _ravenDbRepository.OpenSessionForQuery)
                    {
                        items = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                            .Where(x => x.AccountNumber == lastAccount.AccountNumber)
                            .Where(x => x.JurisdictionKey == lastAccount.JurisdictionKey)
                            .ToList();
                    }
                } while (items.Count == 0 || items.Any(x => x.Hash != lastAccount.Hash));
            }
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private void UpdateOneOffEnterprisePropertyAccountTaxes(Jurisdiction jurisdiction, CalculationDate currentCalculationDate, string subjurisdictionKey, bool calculationFieldChanged)
        {
            var nextTaxCalculationDate = currentCalculationDate.NextMonth;
            List<OneOffEnterprisePropertyAccount> accounts;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<OneOffEnterprisePropertyAccount, OneOffPropertyAccountIndex>()
                    .Where(x => x.JurisdictionKey == jurisdiction.Key);
                if (!(subjurisdictionKey is null) &&
                    !calculationFieldChanged) // SubjurisdictionKeys may not have the key if the subjurisdiction was not a client
                {
                    query = query.Where(x => x.SubjurisdictionKeys.Contains(subjurisdictionKey));
                }

                accounts = session.GetAllFrom(query).Where(x => x.TaxRecords.Any()).ToList();
            }

            var countBefore = accounts.Count;
            if (countBefore == 0)
            {
                return;
            }

            impactMessages.Info("Updating RavenDb taxes for " + accounts.Count + " of " + countBefore + " one-off accounts in " + jurisdiction.ContractSortName);
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            foreach (var group in accounts.InSetsOf(512))
            {
                var saved = new List<OneOffEnterprisePropertyAccount>();
                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2), false);
                    foreach (var propertyAccount in group)
                    {
                        var hashBefore = propertyAccount.Hash;

                        bool taxRecordsChanged;
                        {
                            // migrate tax records for active/inactive subjurisdictions to the right place if necessary
                            var activeTaxRecordList = propertyAccount.TaxRecords;
                            var activeTaxRecordsBefore = activeTaxRecordList.OrderBy(x => x.TaxYear).ThenBy(x => x.SubjurisdictionKey).ThenBy(x => x.BaseTax).Select(x => x.TaxYear + x.SubjurisdictionKey + x.BaseTax).Join("|");
                            var taxRecords = activeTaxRecordList
                                .Concat(propertyAccount.NonClientTaxRecords ?? new List<TaxRecord>())
                                .GroupBy(x =>
                                {
                                    var subjurisdiction = subjurisdictionCache.TryGet(x.SubjurisdictionKey);
                                    return !(subjurisdiction is null) && subjurisdiction.IsClientForProcessing;
                                })
                                .ToDictionary(x => x.Key ? "Active" : "Inactive", x => x.ToList());
                            propertyAccount.TaxRecords = taxRecords.TryGetValue("Active", out var activeTaxRecords) ? activeTaxRecords : new List<TaxRecord>();
                            propertyAccount.NonClientTaxRecords = taxRecords.TryGetValue("Inactive", out var inactiveTaxRecords) ? inactiveTaxRecords : null;
                            // ReSharper disable once AssignNullToNotNullAttribute
                            var activeTaxRecordsAfter = propertyAccount.TaxRecords.OrderBy(x => x.TaxYear).ThenBy(x => x.SubjurisdictionKey).ThenBy(x => x.BaseTax).Select(x => x.TaxYear + x.SubjurisdictionKey + x.BaseTax).Join("|");
                            taxRecordsChanged = activeTaxRecordsAfter != activeTaxRecordsBefore;
                        }

                        _mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(propertyAccount, currentCalculationDate, subjurisdictionCache)).Wait();
                        _mediator.Send(new UpdateTaxRecordNextTotalDues.Request(propertyAccount, nextTaxCalculationDate, subjurisdictionCache)).Wait();
                        if (taxRecordsChanged || propertyAccount.Hash != hashBefore)
                        {
                            saved.Add(propertyAccount);
                            session.Store(propertyAccount);
                        }
                    }

                    if (!saved.Any())
                    {
                        continue;
                    }

                    session.SaveChanges("recalculate taxes for one-off accounts in " + jurisdiction.Key);
                }
            }
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            _cachingRepository.EvictAll();
            return Recalculate(request.JurisdictionCode, request.SubjurisdictionKey, request.ForNextMonth, request.Reason == RecalcReasonFieldChanged);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request([NotNull] string jurisdictionCode, string subjurisdictionKey = null, bool forNextMonth = false, string reason = null)
            {
                ForNextMonth = forNextMonth;
                Reason = reason;
                JurisdictionCode = jurisdictionCode;
                SubjurisdictionKey = subjurisdictionKey;
            }

            [CanBeNull]
            public string SubjurisdictionKey { get; }
            [NotNull]
            public string JurisdictionCode { get; }
            public bool ForNextMonth { get; }
            public string Reason { get; }
            public MessagePriority Priority => MessagePriority.RecalculateTaxesForJurisdictionOrSubjurisdictionAsync;
        }
    }
}