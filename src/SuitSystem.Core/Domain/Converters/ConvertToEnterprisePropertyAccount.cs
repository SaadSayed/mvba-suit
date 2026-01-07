using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Domain.Converters
{
    [UsedImplicitly]
    public sealed class ConvertToEnterprisePropertyAccount : RequestHandler<ConvertToEnterprisePropertyAccount.Request, Tuple<EnterprisePropertyAccount,Notification>>
    {
        private static readonly ILog logFileAppender = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToEnterprisePropertyAccount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Tuple<EnterprisePropertyAccount,Notification> Convert(PropertyAccount propertyAccount, SubjurisdictionCache subjurisdictionCache)
        {
            var bTotalsBucketPriorities = GetJurisdictionBTotalsBucketPriorities(propertyAccount.JurisdictionKey);
            return Convert(propertyAccount, bTotalsBucketPriorities, subjurisdictionCache);
        }

        private IEnumerable<JurisdictionBTotalsBucketPriority> GetJurisdictionBTotalsBucketPriorities(string jurisdictionKey)
        {
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionKey);
            var bTotalsBucketPriorities = GetJurisdictionBTotalsBucketPriorities(jurisdiction);
            return bTotalsBucketPriorities;
        }

        public static List<JurisdictionBTotalsBucketPriority> GetJurisdictionBTotalsBucketPriorities(Jurisdiction jurisdiction)
        {
            var bTotalsBucketPriorities = jurisdiction.BTotalPriorities
                .OrderBy(x => x.DisplayOrderNumber)
                .Concat(new[]
                {
                    new JurisdictionBTotalsBucketPriority
                    {
                        BTotalsBucketType = BTotalsBucketType.GetDefault(),
                        DisplayOrderNumber = int.MaxValue
                    }
                })
                .ToList();
            return bTotalsBucketPriorities;
        }

        public void MarkClientTaxRecords(PropertyAccount propertyAccount, SubjurisdictionCache subjurisdictionCache)
        {
            propertyAccount.TaxRecords.ForEach(x =>
            {
                var subjurisdiction = subjurisdictionCache.TryGet(x.SubjurisdictionKey);
                if (subjurisdiction is null)
                {
                    return;
                }

                x.IsClientTaxRecord = subjurisdiction.IsClientForProcessing;
            });
        }

        public static void ConvertTimeZonesToUTC(PropertyAccount propertyAccount)
        {
            propertyAccount.DateAdded = propertyAccount.DateAdded.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();

            propertyAccount.History.ForEach(x =>
            {
                x.CreateDate = x.CreateDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                x.DeletedDate = x.DeletedDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                x.EventDate = x.EventDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            });

            propertyAccount.TaxRecords.ForEach(x =>
            {
                x.CurrentDueDate = x.CurrentDueDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                x.NextDueDate = x.NextDueDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                x.DelinquencyDate = x.DelinquencyDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            });

            var mvbaSitusAddress = propertyAccount.MvbaSitusAddress;
            if (!(mvbaSitusAddress is null))
            {
                mvbaSitusAddress.ReturnDate = mvbaSitusAddress.ReturnDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                mvbaSitusAddress.EffectiveDate = mvbaSitusAddress.EffectiveDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            var clientSitusAddress = propertyAccount.ClientSitusAddress;
            if (!(clientSitusAddress is null))
            {
                clientSitusAddress.ReturnDate = clientSitusAddress.ReturnDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                clientSitusAddress.EffectiveDate = clientSitusAddress.EffectiveDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            if (!(propertyAccount.PrimaryDataLoad is null))
            {
                propertyAccount.PrimaryDataLoad.DateLoaded = propertyAccount.PrimaryDataLoad.DateLoaded.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                propertyAccount.PrimaryDataLoad.DateReceived = propertyAccount.PrimaryDataLoad.DateReceived.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                propertyAccount.PrimaryDataLoad.FileDate = propertyAccount.PrimaryDataLoad.FileDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            if (!(propertyAccount.OneOffDataLoad is null))
            {
                propertyAccount.OneOffDataLoad.DateLoaded = propertyAccount.OneOffDataLoad.DateLoaded.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                propertyAccount.OneOffDataLoad.DateReceived = propertyAccount.OneOffDataLoad.DateReceived.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                propertyAccount.OneOffDataLoad.FileDate = propertyAccount.OneOffDataLoad.FileDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            if (!(propertyAccount.TaxRollOwner.Address is null))
            {
                propertyAccount.TaxRollOwner.Address.EffectiveDate = propertyAccount.TaxRollOwner.Address.EffectiveDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                propertyAccount.TaxRollOwner.Address.ReturnDate = propertyAccount.TaxRollOwner.Address.ReturnDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            if (!(propertyAccount.MvbaOwner?.Address is null))
            {
                propertyAccount.MvbaOwner.Address.EffectiveDate = propertyAccount.MvbaOwner.Address.EffectiveDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                propertyAccount.MvbaOwner.Address.ReturnDate = propertyAccount.MvbaOwner.Address.ReturnDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            var mvbaJudgmentDate = propertyAccount.MvbaJudgmentDate;
            if (mvbaJudgmentDate.HasValue)
            {
                propertyAccount.MvbaJudgmentDate = mvbaJudgmentDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            var clientJudgmentDate = propertyAccount.ClientJudgmentDate;
            if (clientJudgmentDate.HasValue)
            {
                propertyAccount.ClientJudgmentDate = clientJudgmentDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }
        }

        public Tuple<EnterprisePropertyAccount, Notification> Convert(PropertyAccount propertyAccount, IEnumerable<JurisdictionBTotalsBucketPriority> bTotalsBucketPriorities, SubjurisdictionCache subjurisdictionCache)
        {
            // ---------- fix AddressType issues before mapping
            var mvbaSitusAddress = propertyAccount.MvbaSitusAddress;
            if (!(mvbaSitusAddress?.AddressType is null))
            {
                var addressType = AddressType.GetFor(mvbaSitusAddress.AddressType);
                if (addressType is null)
                {
                    var message = string.Format("Mvba Situs Address Address Type is unsupported value '{1}' in property account# {0}", propertyAccount.AccountNumber, mvbaSitusAddress.AddressType);
                    logFileAppender.Error(message);
                    return new Tuple<EnterprisePropertyAccount, Notification>(null, Notification.ErrorFor(message));
                }

                mvbaSitusAddress.AddressType = addressType.Key;
            }

            var clientSitusAddress = propertyAccount.ClientSitusAddress;
            if (!(clientSitusAddress?.AddressType is null))
            {
                var addressType = AddressType.GetFor(clientSitusAddress.AddressType);
                if (addressType is null)
                {
                    var message = string.Format("Client Situs Address Address Type is unsupported value '{1}' in property account# {0}", propertyAccount.AccountNumber, clientSitusAddress.AddressType);
                    logFileAppender.Error(message);
                    return new Tuple<EnterprisePropertyAccount, Notification>(null, Notification.ErrorFor(message));
                }

                clientSitusAddress.AddressType = addressType.Key;
            }

            if (!(propertyAccount.TaxRollOwner.Address is null))
            {
                if (propertyAccount.TaxRollOwner.Address.AddressType is null)
                {
                    var message = $"TaxRoll Owner Address Type is null in property account# {propertyAccount.AccountNumber}";
                    logFileAppender.Error(message);
                    return new Tuple<EnterprisePropertyAccount,Notification>(null, Notification.ErrorFor(message));
                }

                var addressType = AddressType.GetFor(propertyAccount.TaxRollOwner.Address.AddressType);
                if (addressType is null)
                {
                    var message = string.Format("TaxRoll Owner Address Type is unsupported value '{1}' in property account# {0}", propertyAccount.AccountNumber, propertyAccount.TaxRollOwner.Address.AddressType);
                    logFileAppender.Error(message);
                    return new Tuple<EnterprisePropertyAccount,Notification>(null, Notification.ErrorFor(message));
                }

                propertyAccount.TaxRollOwner.Address.AddressType = addressType.Key;
            }

            if (!(propertyAccount.MvbaOwner?.Address is null))
            {
                if (propertyAccount.MvbaOwner.Address.AddressType is null)
                {
                    var message = $"Mvba Owner Address Type is null in property account# {propertyAccount.AccountNumber}";
                    logFileAppender.Error(message);
                    return new Tuple<EnterprisePropertyAccount,Notification>(null, Notification.ErrorFor(message));
                }

                var addressType = AddressType.GetFor(propertyAccount.MvbaOwner.Address.AddressType);
                if (addressType is null)
                {
                    var message = string.Format("Mvba Owner Address Type is unsupported value '{1}' in property account# {0}", propertyAccount.AccountNumber, propertyAccount.MvbaOwner.Address.AddressType);
                    logFileAppender.Error(message);
                    return new Tuple<EnterprisePropertyAccount,Notification>(null, Notification.ErrorFor(message));
                }

                propertyAccount.MvbaOwner.Address.AddressType = addressType.Key;
            }

            // ---------- fix date time issues before mapping

            MarkClientTaxRecords(propertyAccount, subjurisdictionCache);
            ConvertTimeZonesToUTC(propertyAccount);

            // ---------- map

            var enterprisePropertyAccount = new EnterprisePropertyAccount();
            enterprisePropertyAccount.Map()
                .WithCustomConverters(new DateTimeToUtcConverter(), new NullableDateTimeToUtcConverter())
                .Except(x => x.Id)
                .Except(x => x.TaxRecords)
                .From(propertyAccount);
            enterprisePropertyAccount.LastUpdatedByClient = propertyAccount.PrimaryDataLoad?.FileDate;

            FilterDataloadAccounts.PopulateMvbaAndClientFieldsFromExistingObject(enterprisePropertyAccount, propertyAccount, true /* dest is a new object */, true);

            if (propertyAccount.PropertyType is null)
            {
                var message = $"Property type is null in property account# {propertyAccount.EnterprisePropertyAccountId}";
                logFileAppender.Error(message);
                return new Tuple<EnterprisePropertyAccount,Notification>(null, Notification.ErrorFor(message));
            }

            var propertyAccountType = PropertyAccountType.GetFor(propertyAccount.PropertyType);
            if (propertyAccountType is null)
            {
                var message = string.Format("Property type is unsupported value '{1}' in property account# {0}", propertyAccount.AccountNumber, propertyAccount.PropertyType);
                logFileAppender.Error(message);
                return new Tuple<EnterprisePropertyAccount,Notification>(null, Notification.ErrorFor(message));
            }

            {
                foreach (var hold in enterprisePropertyAccount.Holds)
                {
                    hold.HoldKey = Hold.CreateKey(hold.HoldKey);
                }
            }

            enterprisePropertyAccount.PropertyType = propertyAccountType.Key;
            SetBTotalsBucket(propertyAccount, bTotalsBucketPriorities, enterprisePropertyAccount);
            foreach (var taxRecord in propertyAccount.TaxRecords)
            {
                if (subjurisdictionCache.Get(taxRecord.SubjurisdictionKey).IsClientForProcessing)
                {
                    enterprisePropertyAccount.TaxRecords.Add(taxRecord);
                }
                else
                {
                    if (enterprisePropertyAccount.NonClientTaxRecords is null)
                    {
                        enterprisePropertyAccount.NonClientTaxRecords = new List<TaxRecord>();
                    }

                    enterprisePropertyAccount.NonClientTaxRecords.Add(taxRecord);
                }
            }

            return new Tuple<EnterprisePropertyAccount, Notification>(enterprisePropertyAccount, Notification.Empty);
        }

        private static void SetBTotalsBucket(IBTotalsPropertyAccount propertyAccount, [CanBeNull] IEnumerable<JurisdictionBTotalsBucketPriority> bTotalsBucketPriorities, EnterprisePropertyAccount enterprisePropertyAccount)
        {
            if (!(bTotalsBucketPriorities is null))
            {
                enterprisePropertyAccount.BTotalsBucket = bTotalsBucketPriorities.First(x => x.BTotalsBucketType.IsMatch(propertyAccount)).BTotalsBucketType.Key;
            }
        }

        protected override Tuple<EnterprisePropertyAccount,Notification> Handle(Request request)
        {
            if (!(request.BTotalsBucketPriorities is null))
            {
                return Convert(request.PropertyAccount, request.BTotalsBucketPriorities, request.SubjurisdictionCache);
            }

            return Convert(request.PropertyAccount, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<EnterprisePropertyAccount,Notification>>
        {
            public Request([NotNull] PropertyAccount propertyAccount, SubjurisdictionCache subjurisdictionCache, [CanBeNull] IEnumerable<JurisdictionBTotalsBucketPriority> bTotalsBucketPriorities = null)
            {
                PropertyAccount = propertyAccount;
                SubjurisdictionCache = subjurisdictionCache;
                BTotalsBucketPriorities = bTotalsBucketPriorities;
            }

            [NotNull]
            public PropertyAccount PropertyAccount { get; }
            [CanBeNull]
            public IEnumerable<JurisdictionBTotalsBucketPriority> BTotalsBucketPriorities { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
        }
    }
}