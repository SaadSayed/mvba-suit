using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class WriteMassMailReportRenkimIncludeSpanishAccountsFile : RequestHandler<WriteMassMailReportRenkimIncludeSpanishAccountsFile.Request, Tuple<string, Notification>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public WriteMassMailReportRenkimIncludeSpanishAccountsFile(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private static Dictionary<string, OwnerTotal> BuildOwnerTotals(Dictionary<Tuple<string, string>, CalculatedAmounts> totalDuesByAccountAndOwnerEnterpriseIds, int numberOfAccountsPerLetter)
        {
            var ownerTotals = totalDuesByAccountAndOwnerEnterpriseIds
                .GroupBy(x => x.Key.Item2)
                .ToDictionary(x => x.Key,
                    x =>
                    {
                        var item = new OwnerTotal
                        {
                            AccountSequenceNumber = 0,
                            LetterSequenceNumber = 1
                        };
                        var sets = x.InSetsOf(numberOfAccountsPerLetter != 0 ? numberOfAccountsPerLetter : 25).ToArray();
                        item.AccountIndexLookup = new Dictionary<string, int>();
                        foreach (var i in Enumerable.Range(0, sets.Length))
                        {
                            var grp = sets[i];
                            foreach (var account in grp)
                            {
                                item.AccountIndexLookup[account.Key.Item1] = i;
                            }
                        }
                        item.CurrentTotalDue = sets.Select(y => y.Sum(z => z.Value.CurrentMonth.TotalDue)).ToArray();
                        item.NextTotalDue = sets.Select(y => y.Sum(z => z.Value.NextMonth.TotalDue)).ToArray();
                        item.ThirdTotalDue = sets.Select(y => y.Sum(z => z.Value.ThirdMonth.TotalDue)).ToArray();
                        return item;
                    });
            return ownerTotals;
        }

        private IEnumerable<Record> CreateRecords(Jurisdiction jurisdiction, RavenWorkOrder workOrder, IEnumerable<EnterprisePropertyAccount> accounts, IDictionary<string, MassMailLetterSummary> subjurisdictionIdToLetterDetails, DateTime currentDueDate, DateTime nextDueDate, DateTime thirdDueDate, Dictionary<string, OwnerTotal> ownerTotals, Dictionary<Tuple<string, string>, CalculatedAmounts> totalDuesByAccountEnterpriseId, SubjurisdictionCache subjurisdictionCache, Dictionary<string, List<SubjurisdictionTotal>> accountSubjurisdictionTotalDues, bool includeTargetYearInAccountsFile, int targetYear, Dictionary<string, JurisdictionLetterDefaultModel> accountNumberToJurisdictionLetterDefaultModel)
        {
            var isForSampleFile = !(accountNumberToJurisdictionLetterDefaultModel is null);
            if (!isForSampleFile)
            {
                accountNumberToJurisdictionLetterDefaultModel = new Dictionary<string, JurisdictionLetterDefaultModel>();
            }

            var sources = new SharedState
            {
                EnvelopeNumber = 0,
                PreviousId = 0,
                PreviousOwnerKey = "",
                CurrentDueDate = currentDueDate,
                NextDueDate = nextDueDate,
                ThirdDueDate = thirdDueDate,
                Jurisdiction = !isForSampleFile ? jurisdiction : null,
                WorkOrder = workOrder,
                SubjurisdictionIdToLetterDetails = subjurisdictionIdToLetterDetails,
                OwnerTotals = ownerTotals,
                TotalDuesByAccountEnterpriseId = totalDuesByAccountEnterpriseId,
                SubjurisdictionCache = subjurisdictionCache,
                AccountSubjurisdictionTotalDues = accountSubjurisdictionTotalDues,
                Mediator = _mediator,
                IncludeTargetYearInAccountsFile = includeTargetYearInAccountsFile,
                TargetYear = targetYear.ToString(),
                LetterNameByEnterprisePropertyAccountId = new Dictionary<string,string>()
            };

            var jurisdictions = _mediator.GetAllJurisdictions();

            var jurisdictionMassMailDefaults = new Dictionary<string, RavenJurisdictionMassMailDefault>();
            foreach (var j in jurisdictions)
            {
                var mmd = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(j.Key);
                if (!(mmd is null))
                {
                    jurisdictionMassMailDefaults.Add(j.Key, mmd);
                }
            }

            var numberOfAccountsPerLetter = workOrder.NumberOfAccountsPerLetter != 0 ? workOrder.NumberOfAccountsPerLetter : 25;
            var ravenLetterTemplates = _mediator.GetAllLetterTemplates().ToList();
            var letterTemplateControlNumberToRenkimLetterCode = ravenLetterTemplates.ToDictionary(x => x.ControlNumber, x => x.RenkimLetterCode);

            var converters = new Dictionary<string, Tuple<int, Func<SharedState, EnterprisePropertyAccount, string>>>
            {
                // ------------------- Tuple's int is the output column order
                { "JURISDICTION_CODE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(10, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.JurisdictionCode;
                    }

                    var jurisdiction1 =  subjurisdictionCache.Get(a.SubjurisdictionKeys.First()).Jurisdiction;
                    return jurisdiction1.Key;
                })},
                { "JURISDICTION_NAME", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(20,
                    (d, a) =>
                    {
                        if (!isForSampleFile)
                        {
                            return d.WorkOrder.JurisdictionName;
                        }

                        var jurisdiction1 =  subjurisdictionCache.Get(a.SubjurisdictionKeys.First()).Jurisdiction;
                        return jurisdiction1.ContractSortName;
                    })},
                { "TEMPLATE_NAME", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(30, (d, a) =>
                {
                    var code = "";
                    var letterTemplateControlNumber = d.WorkOrder.LetterTemplate;
                    if (isForSampleFile)
                    {
                        var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                        letterTemplateControlNumber = jurisdictionLetterDefaultModel.LetterTemplateId;
                    }
                    if (letterTemplateControlNumberToRenkimLetterCode.TryGetValue(letterTemplateControlNumber, out var value))
                    {
                        code = value;
                    }
                    return code;
                })},
                { "LETTER_DATE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(40, (d, a) =>  d.WorkOrder.LetterDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("M/d/yyyy") ?? "")},
                { "LETTER_NAME", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(50, (d, a) => d.WorkOrder.LetterName.EmptyToNull() ?? d.LetterNameByEnterprisePropertyAccountId[a.EnterprisePropertyAccountId])},
                { "PAY_NAME", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(60, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.PayName.EmptyToNull();
                    }

                    var jurisdictionKey = subjurisdictionCache.Get(a.SubjurisdictionKeys.First()).Jurisdiction.Key;
                    var massMailDefault = jurisdictionMassMailDefaults[jurisdictionKey];
                    return massMailDefault.PayName ?? "";
                })},
                { "JURIS_ADDRESS_INFO", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(70, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.ReturnAddress?.CareOf.EmptyToNull()??d.Jurisdiction.MailingAddress?.CareOf ?? "";
                    }

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var returnAddress = jurisdictionLetterDefaultModel.ReturnAddressList.FirstOrDefault(x => x.OfficeType == jurisdictionLetterDefaultModel.SelectedReturnAddress)?.Address;
                    if (returnAddress is null)
                    {
                        return "";
                    }
                    return returnAddress.CareOf.EmptyToNull()??"";
                })},
                { "JURIS_STREET", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(80, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.ReturnAddress is null ? "" : d.WorkOrder.ReturnAddress.Street;
                    }

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var returnAddress = jurisdictionLetterDefaultModel.ReturnAddressList.FirstOrDefault(x => x.OfficeType == jurisdictionLetterDefaultModel.SelectedReturnAddress)?.Address;
                    if (returnAddress is null)
                    {
                        return "";
                    }
                    return returnAddress.Street;
                })},
                { "JURIS_CITY", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(90, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.ReturnAddress is null ? "" : d.WorkOrder.ReturnAddress.City;
                    }

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var returnAddress = jurisdictionLetterDefaultModel.ReturnAddressList.FirstOrDefault(x => x.OfficeType == jurisdictionLetterDefaultModel.SelectedReturnAddress)?.Address;
                    if (returnAddress is null)
                    {
                        return "";
                    }
                    return returnAddress.City;
                })},
                { "JURIS_STATE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(100, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.ReturnAddress is null ? "" : d.WorkOrder.ReturnAddress.State?.StateCode?.ToUpper() ?? "";
                    }

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var returnAddress = jurisdictionLetterDefaultModel.ReturnAddressList.FirstOrDefault(x => x.OfficeType == jurisdictionLetterDefaultModel.SelectedReturnAddress)?.Address;
                    if (returnAddress is null)
                    {
                        return "";
                    }
                    return returnAddress.State.Key.ToUpper();
                })},

                { "JURIS_ZIPCODE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(110, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.ReturnAddress is null ? "" : d.WorkOrder.ReturnAddress.ZipCode;
                    }

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var returnAddress = jurisdictionLetterDefaultModel.ReturnAddressList.FirstOrDefault(x => x.OfficeType == jurisdictionLetterDefaultModel.SelectedReturnAddress)?.Address;
                    if (returnAddress is null)
                    {
                        return "";
                    }
                    return returnAddress.ZipCode;
                })},
                { "JURIS_ZIPPLUS", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(120, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.ReturnAddress is null ? "" : d.WorkOrder.ReturnAddress.ZipPlus;
                    }

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var returnAddress = jurisdictionLetterDefaultModel.ReturnAddressList.FirstOrDefault(x => x.OfficeType == jurisdictionLetterDefaultModel.SelectedReturnAddress)?.Address;
                    if (returnAddress is null)
                    {
                        return "";
                    }
                    return returnAddress.ZipPlus;
                })},
                { "JURIS_DELIVERY_POINT", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(130, (d, a) =>  d.WorkOrder.DeliveryPoint)},
                { "JURIS_CHECK_DIGIT", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(140, (d, a) =>  d.WorkOrder.CheckDigit)},
                { "BRANCH_STREET", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(150, (d, a) =>
                {
                    if (!isForSampleFile)
                        return d.WorkOrder.LetterHeadAddress is null ? "" : d.WorkOrder.LetterHeadAddress.Street;
                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var address = jurisdictionLetterDefaultModel.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == jurisdictionLetterDefaultModel.SelectedLetterheadAddress)?.Address;
                    return address?.Street ?? "";
                })},
                { "BRANCH_CITY", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(160, (d, a) =>
                {
                    if (!isForSampleFile)
                        return d.WorkOrder.LetterHeadAddress is null ? "" : d.WorkOrder.LetterHeadAddress.City;
                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var address = jurisdictionLetterDefaultModel.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == jurisdictionLetterDefaultModel.SelectedLetterheadAddress)?.Address;
                    return address?.City ?? "";
                })},
                { "BRANCH_STATE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(170, (d, a) =>
                {
                    if (!isForSampleFile)
                        return (d.WorkOrder.LetterHeadAddress is null ? "" : d.WorkOrder.LetterHeadAddress.State?.StateCode ?? "").ToUpper();

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var address = jurisdictionLetterDefaultModel.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == jurisdictionLetterDefaultModel.SelectedLetterheadAddress)?.Address;
                    return address?.State.Key.ToUpper() ?? "";
                })},
                { "BRANCH_ZIPCODE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(180, (d, a) =>
                {
                    if (!isForSampleFile)
                        return d.WorkOrder.LetterHeadAddress is null ? "" : d.WorkOrder.LetterHeadAddress.ZipCode;
                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var address = jurisdictionLetterDefaultModel.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == jurisdictionLetterDefaultModel.SelectedLetterheadAddress)?.Address;
                    return address?.ZipCode ?? "";
                })},
                { "BRANCH_ZIPPLUS", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(190, (d, a) =>
                {
                    if (!isForSampleFile)
                        return d.WorkOrder.LetterHeadAddress is null ? "" : d.WorkOrder.LetterHeadAddress.ZipPlus;
                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var address = jurisdictionLetterDefaultModel.LetterheadAddressList.FirstOrDefault(x=>x.OfficeType == jurisdictionLetterDefaultModel.SelectedLetterheadAddress)?.Address;
                    return address?.ZipPlus ?? "";
                })},

                { "PHONE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(200, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.LetterPhone;
                    }
                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    var phone = jurisdictionLetterDefaultModel.LetterPhoneNumberList.FirstOrDefault(x => x.PhoneType == jurisdictionLetterDefaultModel.SelectedLetterPhoneNumber)?.Phone;
                    return phone ?? "";
                })},
                { "PAYMENT_INFO", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(210, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.PaymentInfo?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim();
                    }

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    return jurisdictionLetterDefaultModel.UsePaymentInformation ? jurisdictionLetterDefaultModel.PaymentInformation?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim() ?? "" : "";
                })},
                { "ELECTRONIC_PMT", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(220, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.CreditCardStatement?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim();
                    }

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    return jurisdictionLetterDefaultModel.UseElectronicPayment ? jurisdictionLetterDefaultModel.ElectronicPayment?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim() ?? "" : "";
                })},
                { "IN_PERSON_PMT", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(230, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.PayInPersonStatement?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim();
                    }
                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    return jurisdictionLetterDefaultModel.UsePayInPerson ? jurisdictionLetterDefaultModel.PayInPerson?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim() ?? "" : "";
                })},
                { "SPECIAL_PARA_1", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(240,
                    (d, a) =>
                    {
                        if (!isForSampleFile)
                        {
                            return d.WorkOrder.SpecialParagraph1?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim();
                        }
                        var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                        return jurisdictionLetterDefaultModel.UseSpecialParagraph1 ? jurisdictionLetterDefaultModel.SpecialParagraph1?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim() ?? "" : "";
                    })},
                { "SPECIAL_PARA_2", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(250,
                    (d, a) =>
                    {
                        if (!isForSampleFile)
                        {
                            return d.WorkOrder.SpecialParagraph2?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim();
                        }
                        var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                        return jurisdictionLetterDefaultModel.UseSpecialParagraph2 ? jurisdictionLetterDefaultModel.SpecialParagraph2?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim() ?? "" : "";
                    })},
                { "CUTOFF_DATE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(260, (d, a) =>  d.WorkOrder.CutOffDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("M/d/yyyy") ?? "")},
                { "DEADLINE_DATE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(270, (d, a) =>  d.WorkOrder.DeadlineDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("M/d/yyyy") ?? "")},
                { "TAXCODE_DATE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(280, (d, a) =>  d.WorkOrder.TaxCodeDate?.ToString("M/d/yyyy") ?? "")},
                { "DUE_DATE_01", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(290, (d, a) =>  d.CurrentDueDate.ToString("M/d/yyyy"))},

                { "DUE_DATE_02", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(300, (d, a) =>  d.WorkOrder.NumberOfMonths > 1 ? d.NextDueDate.ToString("M/d/yyyy") : "")},
                { "DUE_DATE_03", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(310, (d, a) =>  d.WorkOrder.NumberOfMonths > 2 ? d.ThirdDueDate.ToString("M/d/yyyy") : "")},
                { "TARGET_YEAR", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(320, (d, a) =>  d.IncludeTargetYearInAccountsFile ? d.TargetYear : "")},
                { "TAXCODE_YEAR", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(330, (d, a) =>  d.WorkOrder.TaxCodeYear is null ? "" : d.WorkOrder.TaxCodeYear.ToString())},
                { "CORRECTION_FLAG", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(340, (d, a) =>  d.WorkOrder.IncludeCorrectionNotice ? "Y" : "N")},
                { "PROPERTY_OWNER_ID", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(350, (d, a) =>
                {
                    var previousOwnerId = d.PreviousOwnerKey;
                    if (a.OwnerKey != previousOwnerId)
                    {
                        d.PreviousOwnerKey = a.OwnerKey;
                        d.EnvelopeNumber++;
                    }
                    return a.OwnerKey.ToString();
                })},
                { "NAME_1", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(360, (d, a) =>  a.OwnerName)},
                { "NAME_2", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(370, (d, a) =>  a.OwnerAddress?.CareOf ?? "")},
                { "STREET", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(380, (d, a) =>  a.OwnerAddress?.Street ?? "")},
                { "CITY", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(390, (d, a) =>  a.OwnerAddress?.City ?? "")},
                { "STATE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(400, (d, a) =>  a.OwnerAddress?.State ?? "")},

                { "ZIPCODE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(410, (d, a) =>  a.OwnerAddress?.ZipCode ?? "")},
                { "ZIPPLUS", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(420, (d, a) =>  a.OwnerAddress?.ZipPlus ?? "")},
                { "LEGAL_DESCRIPTION", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(430, (d, a) =>  a.LegalInfo is null ? "" : a.LegalInfo.AddToLegalDescription(a.LegalDescription).Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim())},
                { "OWNER_TOTAL_DUE_01", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(440, (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var ownerTotals1))
                    {
                        return "";
                    }

                    return ownerTotals1.CurrentTotalDue[ownerTotals1.AccountIndexLookup[a.EnterprisePropertyAccountId]].ToString("F2");
                })},
                { "OWNER_TOTAL_DUE_02", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(450, (d, a) =>
                {
                    var numberOfMonths = !isForSampleFile ? d.WorkOrder.NumberOfMonths : accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId].NumberOfMonths.ToInt32();
                    if (numberOfMonths < 2)
                        return "0.00";
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var ownerTotals2))
                    {
                        return "";
                    }

                    return ownerTotals2.NextTotalDue[ownerTotals2.AccountIndexLookup[a.EnterprisePropertyAccountId]].ToString("F2");
                })},
                { "OWNER_TOTAL_DUE_03", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(460, (d, a) =>
                {
                    var numberOfMonths = !isForSampleFile ? d.WorkOrder.NumberOfMonths : accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId].NumberOfMonths.ToInt32();
                    if (numberOfMonths < 3)
                        return "0.00";
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var ownerTotals3))
                    {
                        return "";
                    }

                    return ownerTotals3.ThirdTotalDue[ownerTotals3.AccountIndexLookup[a.EnterprisePropertyAccountId]].ToString("F2");

                })},
                { "PROPERTY_ACCOUNT_ID", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(470, (d, a) =>  a.EnterprisePropertyAccountId)},
                { "ACCOUNT_NUMBER", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(480, (d, a) =>  a.AccountNumber)},
                { "YEARS_DUE", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(490, (d, a) =>  a.TaxRecords.Select(x => x.TaxYear).ToList().GroupNumbersAsText())},

                { "ACCOUNT_SEQUENCE_NUMBER", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(500, (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var ownerTotals4))
                    {
                        return "";
                    }

                    var sequenceNumber = ownerTotals4.AccountSequenceNumber + 1;
                    var numberOfAccountsPerLetter1 = d.WorkOrder.NumberOfAccountsPerLetter != 0 ? d.WorkOrder.NumberOfAccountsPerLetter : 25;
                    if (sequenceNumber > numberOfAccountsPerLetter1)
                    {
                        sequenceNumber = 1;
                        ownerTotals4.LetterSequenceNumber++;
                        var numberOfLettersPerEnvelope = d.WorkOrder.NumberOfLettersPerEnvelope != 0 ? d.WorkOrder.NumberOfLettersPerEnvelope : 4;
                        if (ownerTotals4.LetterSequenceNumber > numberOfLettersPerEnvelope)
                        {
                            ownerTotals4.LetterSequenceNumber = 1;
                            d.EnvelopeNumber++;
                        }
                    }

                    ownerTotals4.AccountSequenceNumber = sequenceNumber;
                    return sequenceNumber.ToString();

                })},
                { "LETTER_SEQUENCE_NUMBER", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(510, (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var ownerTotals5))
                    {
                        return "";
                    }

                    return ownerTotals5.LetterSequenceNumber.ToString();

                })},
                { "ENVELOPE_SEQUENCE_NUMBER", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(520, (d, a) =>  d.EnvelopeNumber.ToString())},
                { "ACCOUNT_TOTAL_DUE_01", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(530, GetCurrentTotalDue)},
                { "ACCOUNT_TOTAL_DUE_02", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(540,
                    (d, a) =>
                    {
                        var numberOfMonths = !isForSampleFile ? d.WorkOrder.NumberOfMonths : accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId].NumberOfMonths.ToInt32();
                        return numberOfMonths > 1 ? d.TotalDuesByAccountEnterpriseId[new Tuple<string, string>(a.EnterprisePropertyAccountId, a.OwnerKey)].NextMonth.TotalDue.ToString("F2") : "0.00";
                    })},
                { "ACCOUNT_TOTAL_DUE_03", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(550,
                    (d, a) =>
                    {
                        var numberOfMonths = !isForSampleFile ? d.WorkOrder.NumberOfMonths : accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId].NumberOfMonths.ToInt32();
                        return numberOfMonths > 2 ? d.TotalDuesByAccountEnterpriseId[new Tuple<string, string>(a.EnterprisePropertyAccountId, a.OwnerKey)].ThirdMonth.TotalDue.ToString("F2") : "0.00";
                    })},
                { "LETTER_NAME_S", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(600, (d, a) => d.WorkOrder.LetterNameSpanish)},
                { "PAYMENT_INFO_S", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(610, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.PaymentInfoSpanish?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim();
                    }

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    return jurisdictionLetterDefaultModel.UsePaymentInformationSpanish ? jurisdictionLetterDefaultModel.PaymentInformationSpanish?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim() ?? "" : "";
                })},
                { "ELECTRONIC_PMT_S", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(620, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.CreditCardStatementSpanish?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim();
                    }

                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    return jurisdictionLetterDefaultModel.UseElectronicPaymentSpanish ? jurisdictionLetterDefaultModel.ElectronicPaymentSpanish?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim() ?? "" : "";
                })},
                { "IN_PERSON_PMT_S", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(630, (d, a) =>
                {
                    if (!isForSampleFile)
                    {
                        return d.WorkOrder.PayInPersonStatementSpanish?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim();
                    }
                    var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                    return jurisdictionLetterDefaultModel.UsePayInPersonSpanish ? jurisdictionLetterDefaultModel.PayInPersonSpanish?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim() ?? "" : "";
                })},
                { "SPECIAL_PARA_1_S", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(640,
                    (d, a) =>
                    {
                        if (!isForSampleFile)
                        {
                            return d.WorkOrder.SpecialParagraph1Spanish?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim();
                        }
                        var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                        return jurisdictionLetterDefaultModel.UseSpecialParagraph1Spanish ? jurisdictionLetterDefaultModel.SpecialParagraph1Spanish?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim() ?? "" : "";
                    })},
                { "SPECIAL_PARA_2_S", new Tuple<int,Func<SharedState, EnterprisePropertyAccount, string>>(650,
                    (d, a) =>
                    {
                        if (!isForSampleFile)
                        {
                            return d.WorkOrder.SpecialParagraph2Spanish?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim();
                        }
                        var jurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel[a.EnterprisePropertyAccountId];
                        return jurisdictionLetterDefaultModel.UseSpecialParagraph2Spanish ? jurisdictionLetterDefaultModel.SpecialParagraph2Spanish?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim() ?? "" : "";
                    })},
                // ------------------- Tuple's int is the output column order
            };

            var columnsInOrder = converters.OrderBy(y => y.Value.Item1).ToArray();
            var headers = columnsInOrder.Select(x => x.Key).ToArray();

            var records = accounts
                .OrderBy(x => x.OwnerAddress?.ZipCode)
                .ThenBy(x => x.OwnerAddress?.ZipPlus)

                .ThenBy(x => x.OwnerKey)
                .ThenBy(x => x.EnterprisePropertyAccountId)
                .GroupBy(x => x.OwnerKey)
                .Select(x => PopulateLetterNameByEnterprisePropertyAccountId(x.ToList(), sources, numberOfAccountsPerLetter, accountNumberToJurisdictionLetterDefaultModel))
                .SelectMany(x => x)
                .Select(x =>
                {
                    var values = columnsInOrder.Select(y => y.Value.Item2(sources, x)).ToArray();
                    return new Record(values, headers);
                })

                // "keep the records in the output file in order by jurisdiction code and then by letter template"
                .OrderBy(x => x.GetField("JURISDICTION_CODE"))
                .ThenBy(x => x.GetField("TEMPLATE_NAME")); 
            return records;
        }

        private static void UpdateTotals(string enterprisePropertyAccountId, SubjurisdictionCache subjurisdictionCache, int index, IDictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails, int envelopeNumber, IReadOnlyList<SubjurisdictionTotal> accountSubjurisdictionTotalDues, int letterSequenceNumber, IMediator mediator)
        {
            if (accountSubjurisdictionTotalDues.Count <= index)
            {
                return;
            }

            var subjurisdictionKey = accountSubjurisdictionTotalDues[index].SubjurisdictionKey;
            var subjurisdiction = subjurisdictionCache.Get(subjurisdictionKey);
            if (!subjurisdictionKeyToLetterDetails.TryGetValue(subjurisdictionKey, out var letterDetails))
            {
                letterDetails = new MassMailLetterSummary
                {
                    Subjurisdiction = mediator.ToSubjurisdictionModel(subjurisdiction)
                };
                subjurisdictionKeyToLetterDetails.Add(subjurisdictionKey, letterDetails);
            }

            letterDetails.EnvelopeNumbers.Add(envelopeNumber);
            letterDetails.LetterNumbers.Add(envelopeNumber * 100 + letterSequenceNumber);
            letterDetails.TotalBaseTax += accountSubjurisdictionTotalDues[index].BaseTax;
            letterDetails.TotalTaxPenaltyAndInterest += accountSubjurisdictionTotalDues[index].CurrentTotalDue;
            letterDetails.EnterprisePropertyAccountIds.Add(enterprisePropertyAccountId);
        }

        private static string GetCurrentTotalDue(SharedState d, EnterprisePropertyAccount a)
        {
            var accountSubjurisdictionTotalDue = d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId];
            if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
            {
                return "";
            }

            var letterSequenceNumber = total.LetterSequenceNumber;
            foreach (var index in Enumerable.Range(0, accountSubjurisdictionTotalDue.Count))
            {
                UpdateTotals(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, index, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, accountSubjurisdictionTotalDue, letterSequenceNumber, d.Mediator);
            }

            return d.TotalDuesByAccountEnterpriseId[new Tuple<string, string>(a.EnterprisePropertyAccountId, a.OwnerKey)].CurrentMonth.TotalDue.ToString("F2");
        }

        private static IList<EnterprisePropertyAccount> PopulateLetterNameByEnterprisePropertyAccountId(IList<EnterprisePropertyAccount> orderedPropertyAccountsForOwner, SharedState sources, int numberOfAccountsPerLetter, IReadOnlyDictionary<string, JurisdictionLetterDefaultModel> accountNumberToJurisdictionLetterDefaultModel)
        {
            if (sources.WorkOrder.LetterName.EmptyToNull() is null)
            {
                // when the JurisdictionLetterDefault LetterName is null, use: 
                // the names of the subjurisdictions owed by any account on that letter (note, not envelope)
                foreach (var letterGroup in orderedPropertyAccountsForOwner.InSetsOf(numberOfAccountsPerLetter))
                {
                    var enterprisePropertyAccountId = letterGroup.Select(x=>x.EnterprisePropertyAccountId).FirstOrDefault(accountNumberToJurisdictionLetterDefaultModel.ContainsKey);
                    string letterName = null;
                    if (!(enterprisePropertyAccountId is null))
                    {
                        var jld = accountNumberToJurisdictionLetterDefaultModel[enterprisePropertyAccountId];
                        letterName = jld.LetterName.EmptyToNull();
                    }
                    if (letterName is null)
                    {
                        var subjurisdictions = letterGroup
                            .SelectMany(a => sources.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId])
                            .Select(x => x.SubjurisdictionKey)
                            .Where(x => !string.IsNullOrEmpty(x))
                            .Distinct()
                            .Select(subjurisdictionKey => sources.SubjurisdictionCache.Get(subjurisdictionKey))
                            .OrderBy(subjurisdiction => subjurisdiction.DisplayOrderNumber)
                            .Select(subjurisdiction => subjurisdiction.ContractLongName)
                            .ToList();
                        letterName = subjurisdictions.CombineAsEnglishSentence();
                    }

                    foreach (var row in letterGroup)
                    {
                        sources.LetterNameByEnterprisePropertyAccountId.Add(row.EnterprisePropertyAccountId, letterName);
                    }
                }
            }

            return orderedPropertyAccountsForOwner;
        }

        private Tuple<string, Notification> GenerateReport(DateTime firstMonthCalculationDate, Jurisdiction jurisdiction, string directory, RavenWorkOrder workOrder, IList<EnterprisePropertyAccount> accounts, IDictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails, int currentYear, decimal? amountDueRangeFrom, decimal? amountDueRangeTo, bool aggregateTaxDueByOwner, DateTime fileNameDateTime, bool includeTargetYearInAccountsFile, Dictionary<string, JurisdictionLetterDefaultModel> accountNumberToJurisdictionLetterDefaultModel)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            if (accountNumberToJurisdictionLetterDefaultModel is null)
            {
                subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);
            }

            accounts = accounts.Where(x => x.SubjurisdictionKeys.Any()).ToList();

            var currentDueDate = firstMonthCalculationDate;
            var nextDueDate = currentDueDate.AddMonths(1);
            var thirdDueDate = nextDueDate.AddMonths(1);
            var accountSubjurisdictionTotalDues = new Dictionary<string, List<SubjurisdictionTotal>>();
            Dictionary<Tuple<string, string>, CalculatedAmounts> totalDuesByAccountKeyAndOwnerEnterpriseId;
            var accountTotals = GetTotalDuesByAccountAndOwnerEnterpriseIds(accounts, currentDueDate, accountSubjurisdictionTotalDues, workOrder.NumberOfMonths, subjurisdictionCache);

            if (amountDueRangeFrom >= 0 || amountDueRangeTo >= 0)
            {
                if (aggregateTaxDueByOwner)
                {
                    var grouped = accountTotals.GroupBy(x => x.Item1.OwnerKey);
                    var filtered = grouped
                        .Where(x => AccountGroupIsMatch(x, y => amountDueRangeFrom is null || y.Sum(z=>z.Item2.CurrentMonth.TotalDue) >= amountDueRangeFrom, y => "Owner current total due " + y.Sum(z=>z.Item2.CurrentMonth.TotalDue) + " is less than " + amountDueRangeFrom))
                        .Where(x => AccountGroupIsMatch(x, y => amountDueRangeTo is null || y.Sum(z=>z.Item2.CurrentMonth.TotalDue) <= amountDueRangeTo, y => "Owner current total due " + y.Sum(z=>z.Item2.CurrentMonth.TotalDue) + " is greater than " + amountDueRangeTo))
                        .SelectMany(x=>x)
                        .ToList();

                    totalDuesByAccountKeyAndOwnerEnterpriseId = filtered.ToDictionary(x => new Tuple<string, string>(x.Item1.EnterprisePropertyAccountId, x.Item1.OwnerKey), x => x.Item2);
                    accounts = filtered.Select(x => x.Item1).ToList();
                }
                else
                {
                    var filtered = accountTotals
                        .Where(x => AccountIsMatch(x, y => amountDueRangeFrom is null || y.Item2.CurrentMonth.TotalDue >= amountDueRangeFrom, y => "Account current total due " + y.Item2.CurrentMonth.TotalDue + " is less than " + amountDueRangeFrom))
                        .Where(x => AccountIsMatch(x, y => amountDueRangeTo is null || y.Item2.CurrentMonth.TotalDue <= amountDueRangeTo, y => "Account current total due " + y.Item2.CurrentMonth.TotalDue + " is greater than " + amountDueRangeTo))
                        .ToList();

                    totalDuesByAccountKeyAndOwnerEnterpriseId = filtered.ToDictionary(x => new Tuple<string, string>(x.Item1.EnterprisePropertyAccountId, x.Item1.OwnerKey), x => x.Item2);
                    accounts = filtered.Select(x => x.Item1).ToList();
                }
            }
            else
            {
                totalDuesByAccountKeyAndOwnerEnterpriseId = accountTotals.ToDictionary(x => new Tuple<string, string>(x.Item1.EnterprisePropertyAccountId, x.Item1.OwnerKey), x => x.Item2);
            }

            var ownerTotals = BuildOwnerTotals(totalDuesByAccountKeyAndOwnerEnterpriseId, workOrder.NumberOfAccountsPerLetter);

            return WriteAccountFile(fileNameDateTime, jurisdiction, directory, workOrder, accounts, subjurisdictionKeyToLetterDetails, currentDueDate, nextDueDate, thirdDueDate, ownerTotals, totalDuesByAccountKeyAndOwnerEnterpriseId, subjurisdictionCache, accountSubjurisdictionTotalDues, includeTargetYearInAccountsFile, currentYear, accountNumberToJurisdictionLetterDefaultModel);

            bool AccountIsMatch(Tuple<EnterprisePropertyAccount, CalculatedAmounts> accountAmounts, Antlr.Runtime.Misc.Func<Tuple<EnterprisePropertyAccount, CalculatedAmounts>, bool> filterFunction, Antlr.Runtime.Misc.Func<Tuple<EnterprisePropertyAccount, CalculatedAmounts>,string> getEliminationReason)
            {
                if (filterFunction(accountAmounts))
                {
                    return true;
                }

                accountAmounts.Item1.EliminatedBy(getEliminationReason(accountAmounts));
                return false;
            }

            bool AccountGroupIsMatch(IGrouping<string,Tuple<EnterprisePropertyAccount, CalculatedAmounts>> accountGroup, Antlr.Runtime.Misc.Func<IGrouping<string,Tuple<EnterprisePropertyAccount, CalculatedAmounts>>, bool> filterFunction, Antlr.Runtime.Misc.Func<IGrouping<string,Tuple<EnterprisePropertyAccount, CalculatedAmounts>>,string> getEliminationReason)
            {
                if (filterFunction(accountGroup))
                {
                    return true;
                }

                var eliminationReason = getEliminationReason(accountGroup);
                foreach (var accountAmount in accountGroup)
                {
                    accountAmount.Item1.EliminatedBy(eliminationReason);
                }
                return false;
            }
        }


        private IEnumerable<Tuple<EnterprisePropertyAccount, CalculatedAmounts>> GetTotalDuesByAccountAndOwnerEnterpriseIds(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, DateTime currentDueDate, IDictionary<string, List<SubjurisdictionTotal>> accountSubjurisdictionTotalDues, int numberOfMonthsToCalculate, SubjurisdictionCache subjurisdictionCache)
        {
            var totalDuesByAccountKeyAndOwnerEnterpriseId = new List<Tuple<EnterprisePropertyAccount, CalculatedAmounts>>();
            CalculationDate currentCalculationDate = currentDueDate;
            var nextCalculationDate = currentCalculationDate.NextMonth;
            var nextDueDate = nextCalculationDate.Date;
            var thirdCalculationDate = nextCalculationDate.NextMonth;
            var thirdDueDate = thirdCalculationDate.Date;

            foreach (var enterprisePropertyAccount in enterprisePropertyAccounts
                         .OrderBy(x => x.OwnerAddress?.ZipCode)
                         .ThenBy(x => x.OwnerAddress?.ZipPlus)
                         .ThenBy(x => x.OwnerKey)
                         .ThenBy(x => x.EnterprisePropertyAccountId))
            {
                var calculatedAmounts = new CalculatedAmounts
                {
                    DueDate = currentDueDate,
                    CurrentMonth =
                    {
                        DueDate = currentDueDate,
                        TotalDue = enterprisePropertyAccount.CurrentTotalDue
                    },
                    NextMonth =
                    {
                        DueDate = nextDueDate,
                        TotalDue = numberOfMonthsToCalculate > 1 ? enterprisePropertyAccount.NextTotalDue : 0
                    },
                    ThirdMonth =
                    {
                        DueDate = thirdDueDate,
                        TotalDue = numberOfMonthsToCalculate > 2 ? enterprisePropertyAccount.ThirdTotalDue : 0
                    }
                };

                enterprisePropertyAccount.TaxRecords = enterprisePropertyAccount.TaxRecords
                    .OrderBy(x => subjurisdictionCache.Get(x.SubjurisdictionKey).DisplayOrderNumber)
                    .ToList();
                {
                    var calculated = CalculateTotalDue(enterprisePropertyAccount, currentCalculationDate, subjurisdictionCache);
                    UpdateTaxRecordTotalDues(enterprisePropertyAccount, calculated);
                    enterprisePropertyAccount.CurrentTotalDue = calculatedAmounts.CurrentMonth.TotalDue = calculated.Sum(x => x.TotalDue);
                }
                AddAccountGroupedSubjurisdictionTotals(accountSubjurisdictionTotalDues, enterprisePropertyAccount, subjurisdictionCache);
                if (numberOfMonthsToCalculate > 1)
                {
                    {
                        var calculated = CalculateTotalDue(enterprisePropertyAccount, nextCalculationDate, subjurisdictionCache);
                        enterprisePropertyAccount.NextTotalDue = calculatedAmounts.NextMonth.TotalDue = calculated.Sum(x => x.TotalDue);
                    }
                    if (numberOfMonthsToCalculate > 2)
                    {
                        var calculated = CalculateTotalDue(enterprisePropertyAccount, thirdCalculationDate, subjurisdictionCache);
                        enterprisePropertyAccount.ThirdTotalDue = calculatedAmounts.ThirdMonth.TotalDue = calculated.Sum(x => x.TotalDue);
                    }
                }
                totalDuesByAccountKeyAndOwnerEnterpriseId.Add(new Tuple<EnterprisePropertyAccount, CalculatedAmounts>(enterprisePropertyAccount, calculatedAmounts));
            }
            return totalDuesByAccountKeyAndOwnerEnterpriseId;
        }

        private static void AddAccountGroupedSubjurisdictionTotals(IDictionary<string, List<SubjurisdictionTotal>> accountSubjurisdictionTotalDues, IHavePreservableFields propertyAccount, SubjurisdictionCache subjurisdictionCache)
        {
            var accountSubjurisdictionTotals = propertyAccount.TaxRecords
                .GroupBy(x => x.SubjurisdictionKey)
                .OrderBy(x => subjurisdictionCache.Get(x.Key).DisplayOrderNumber)
                .Select(GetSubjurisdictionTotal)
                .ToList();
            accountSubjurisdictionTotalDues.Add(propertyAccount.EnterprisePropertyAccountId, accountSubjurisdictionTotals);
        }

        internal static SubjurisdictionTotal GetSubjurisdictionTotal(IGrouping<string, TaxRecord> x)
        {
            return new SubjurisdictionTotal
            {
                BaseTax = x.Sum(y => y.BaseTax),
                CurrentTotalDue = x.Sum(y => y.CurrentTotalDue),
                SubjurisdictionKey = x.Key
            };
        }

        private static void UpdateTaxRecordTotalDues(IHaveTaxRecords propertyAccount, IEnumerable<CalculatedTaxRecordModel> calculated)
        {
            foreach (var subjurisdictionTotal in calculated)
            {
                var match = propertyAccount.TaxRecords.First(x => x.Key == subjurisdictionTotal.Key);
                match.CurrentTotalDue = subjurisdictionTotal.TotalDue;
            }
        }

        private IEnumerable<CalculatedTaxRecordModel> CalculateTotalDue(IBTotalsPropertyAccount propertyAccount, CalculationDate calculationDate, SubjurisdictionCache subjurisdictionCache)
        {
            var calculated = new List<CalculatedTaxRecordModel>();
            foreach (var taxRecord in propertyAccount.TaxRecords)
            {
                var subjurisdiction = subjurisdictionCache.Get(taxRecord.SubjurisdictionKey);
                var includeSuitFees = !string.IsNullOrEmpty(propertyAccount.GetSuitCauseNumber()) && subjurisdiction.Jurisdiction.IncludeSuitFeesForMassMail;
                var calculatedTaxRecord = _mediator.Send(new CalculateTaxes.Request(taxRecord, includeSuitFees, calculationDate, propertyAccount.GetJudgmentDate(), subjurisdiction, PropertyAccountType.GetFor(propertyAccount.PropertyType))).Result;
                calculated.Add(calculatedTaxRecord);
                calculatedTaxRecord.Key = taxRecord.Key;
            }
            return calculated;
        }

        private Tuple<string, Notification> WriteAccountFile(DateTime fileNameDateTime, Jurisdiction jurisdiction, string directory, RavenWorkOrder workOrder, IEnumerable<EnterprisePropertyAccount> accounts, IDictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails, DateTime currentDueDate, DateTime nextDueDate, DateTime thirdDueDate, Dictionary<string, OwnerTotal> ownerTotals, Dictionary<Tuple<string, string>, CalculatedAmounts> totalDuesByEnterprisePropertyAccountId, SubjurisdictionCache subjurisdictionCache, Dictionary<string, List<SubjurisdictionTotal>> accountSubjurisdictionTotalDues, bool includeTargetYearInAccountsFile, int targetYear, Dictionary<string, JurisdictionLetterDefaultModel> accountNumberToJurisdictionLetterDefaultModel)
        {
            var records = CreateRecords(jurisdiction, workOrder, accounts, subjurisdictionKeyToLetterDetails, currentDueDate, nextDueDate, thirdDueDate, ownerTotals, totalDuesByEnterprisePropertyAccountId, subjurisdictionCache, accountSubjurisdictionTotalDues, includeTargetYearInAccountsFile, targetYear, accountNumberToJurisdictionLetterDefaultModel);

            var isForSampleFile = !(accountNumberToJurisdictionLetterDefaultModel is null);

            var fileName = "MassMail_" + (!isForSampleFile ? jurisdiction.JurisdictionCode : "Sample") + "_" + fileNameDateTime.DisplayAs_19760923_UNDERSCORE_211532() + "__Accounts.Renkim.txt";
            var filePath = Path.Combine(directory, fileName);
            var notification = _mediator.WritePipeDelimitedFile(records, true, filePath);
            return new Tuple<string, Notification>(filePath, notification);
        }

        protected override Tuple<string, Notification> Handle(Request request)
        {
            return GenerateReport(
                request.FirstMonthCalculationDate,
                request.Jurisdiction,
                request.OutputDirectory,
                request.WorkOrder,
                request.Accounts,
                request.SubjurisdictionKeyToLetterDetails,
                request.CurrentYear,
                request.AmountDueRangeFrom,
                request.AmountDueRangeTo,
                request.AggregateTaxDueByOwner,
                request.FileNameDateTime,
                request.IncludeTargetYearInAccountsFile,
                request.AccountNumberToJurisdictionLetterDefaultModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<string, Notification>>
        {
            public Request(DateTime firstMonthCalculationDate, Jurisdiction jurisdiction, string outputDirectory, RavenWorkOrder workOrder, IList<EnterprisePropertyAccount> accounts, Dictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails, int currentYear, decimal? amountDueRangeFrom, decimal? amountDueRangeTo, bool aggregateTaxDueByOwner, DateTime fileNameDateTime, bool includeTargetYearInAccountsFile, Dictionary<string, JurisdictionLetterDefaultModel> accountNumberToJurisdictionLetterDefaultModel)
            {
                FirstMonthCalculationDate = firstMonthCalculationDate;
                Jurisdiction = jurisdiction;
                OutputDirectory = outputDirectory;
                WorkOrder = workOrder;
                Accounts = accounts;
                SubjurisdictionKeyToLetterDetails = subjurisdictionKeyToLetterDetails;
                CurrentYear = currentYear;
                AmountDueRangeFrom = amountDueRangeFrom;
                AmountDueRangeTo = amountDueRangeTo;
                AggregateTaxDueByOwner = aggregateTaxDueByOwner;
                FileNameDateTime = fileNameDateTime;
                IncludeTargetYearInAccountsFile = includeTargetYearInAccountsFile;
                AccountNumberToJurisdictionLetterDefaultModel = accountNumberToJurisdictionLetterDefaultModel;
            }


            public int CurrentYear { get; }
            public DateTime FirstMonthCalculationDate { get; }
            public Jurisdiction Jurisdiction { get; }
            public string OutputDirectory { get; }
            public RavenWorkOrder WorkOrder { get; }
            public IList<EnterprisePropertyAccount> Accounts { get; }
            public Dictionary<string, MassMailLetterSummary> SubjurisdictionKeyToLetterDetails { get; }
            public decimal? AmountDueRangeFrom { get; }
            public decimal? AmountDueRangeTo { get; }
            public bool AggregateTaxDueByOwner { get; }
            public DateTime FileNameDateTime { get; }
            public bool IncludeTargetYearInAccountsFile { get; }
            public Dictionary<string, JurisdictionLetterDefaultModel> AccountNumberToJurisdictionLetterDefaultModel { get; }
        }
    }
}