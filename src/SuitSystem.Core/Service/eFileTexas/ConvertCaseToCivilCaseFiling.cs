using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

using TexasCourtFiling.Domain.eFileTexas;
using TexasCourtFiling.Services.eFileTexas;

using Address = SuitSystem.Core.Service.eFileTexas.Model.Address;
using Attorney = SuitSystem.Core.Service.eFileTexas.Model.Attorney;
using CaseFiling = TexasCourtFiling.Domain.eFileTexas.CaseFiling;
using Defendant = SuitSystem.Core.Service.eFileTexas.Model.Defendant;
using Document = TexasCourtFiling.Domain.eFileTexas.Document;
using EFileTexasCase = SuitSystem.Core.Service.eFileTexas.Model.EFileTexasCase;
using OptionalService = TexasCourtFiling.Domain.eFileTexas.OptionalService;
using Party = SuitSystem.Core.Service.eFileTexas.Model.Party;
using Payment = TexasCourtFiling.Domain.eFileTexas.Payment;
using PaymentAccount = SuitSystem.Core.Service.eFileTexas.Model.PaymentAccount;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class ConvertCaseToCivilCaseFiling : RequestHandler<ConvertCaseToCivilCaseFiling.Request, Tuple<EFileTexasCase, Notification>>
    {
        private const int MaxDefendantNamePartLength = 100;
        private const int PartyNameMaxLength = 400;

        public const string StandAloneDocumentCode = "332";
        public const char DocumentFileNameSeparator = '.';
        private readonly IBaseUrlSource _baseUrlSource;
        private readonly IEFileTexasFileSystemService _ieFileTexasFileSystemService;
        private readonly IMediator _mediator;
        private bool? _isTestSystem;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertCaseToCivilCaseFiling(
            IEFileTexasFileSystemService ieFileTexasFileSystemService,
            IApplicationConfigurationSettingProvider applicationConfigurationSettingProvider,
            IBaseUrlSource baseUrlSource,
            IMediator mediator)
        {
            _ieFileTexasFileSystemService = ieFileTexasFileSystemService;
            _baseUrlSource = baseUrlSource;
            _mediator = mediator;
        }

        private bool IsTestSystem
        {
            get
            {
                if (_isTestSystem is null)
                {
                    var eFileTexasSystemUrl = _baseUrlSource.ServiceBaseUrl;
                    _isTestSystem = eFileTexasSystemUrl.IndexOf("test", StringComparison.InvariantCultureIgnoreCase) != -1 ||
                                    eFileTexasSystemUrl.IndexOf("stage", StringComparison.InvariantCultureIgnoreCase) != -1;
                }

                return _isTestSystem.Value;
            }
        }

        private Tuple<EFileTexasCase,Notification> Convert(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, string filingCourtCode, string caseCategoryCode, string caseTypeCode, string baseDirectoryKey)
        {
            var @case = eFileTexasCaseFilingEnvelope.Case;
            if (@case.IsInitialFiling && !string.IsNullOrEmpty(@case.CaseTrackingId))
            {
                @case.CaseTrackingId = null;
            }

            var leadAttorney = new Attorney
            {
                BarNumber = eFileTexasCaseFilingEnvelope.SigningAttorney.BarNumber.TrimStart('0'),
                Guid = eFileTexasCaseFilingEnvelope.SigningAttorney.EFileTexasGuid,
                ServiceContactGuid = null
            };

            var courts = _mediator.Send(new GetEFileTexasCourtList.Request(EFileTexasFilingType.Both)).Result;
            if (!courts.Item2.IsValid)
            {
                return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor("Unable to fetch the court list at this time. Please Try again."));
            }

            var filingCourt = GetFilingCourt(filingCourtCode, courts.Item1);
            if (!filingCourt.Item2.IsValid)
            {
                return new Tuple<EFileTexasCase, Notification>(null, filingCourt.Item2);
            }

            var court = filingCourt.Item1;

            string paymentGuid;
            {
                var defaultPaymentAccount = _mediator.TryGetEFileTexasSettings();
                var paymentAccount = _mediator.TryGetPaymentAccountForCourt(court.Code);
                if (paymentAccount?.Guid is null && defaultPaymentAccount?.PaymentAccountGuid is null)
                {
                    return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor("No payment accounts have been configured."));
                }

                paymentGuid = paymentAccount?.Guid ?? defaultPaymentAccount.PaymentAccountGuid;
            }

            // ReSharper disable UseObjectOrCollectionInitializer
            var eFileTexasCase = new EFileTexasCase();
            eFileTexasCase.CourtCode = filingCourt.Item1.Code;
            eFileTexasCase.DocketId = @case.CauseNumber;
            eFileTexasCase.CaseTitle = @case.PlaintiffStyling + " vs " + @case.DefendantStyling;
            eFileTexasCase.CaseTypeCode = caseTypeCode;
            eFileTexasCase.FilerTypeCode = GetFilerTypeCode(@case);
            eFileTexasCase.CaseCategoryCode = caseCategoryCode;
            eFileTexasCase.FilerIdentification = SubmitEFileTexasFiling.FilerIdentification;
            eFileTexasCase.Filings = eFileTexasCaseFilingEnvelope.EFileTexasDocumentFilings.Select(x => CreateCaseFiling(baseDirectoryKey, x, @case))
                .Cast<ICaseFiling>()
                .ToList();
            eFileTexasCase.LeadAttorney = leadAttorney;
            eFileTexasCase.Payment = new Payment
            {
                Account = new PaymentAccount
                {
                    Guid = paymentGuid
                },
                ChargeReason = "Government",
                Amount = 0
            };
            eFileTexasCase.UniqueId = Environment.MachineName + "." + @case.ControlNumber;
            // ReSharper restore UseObjectOrCollectionInitializer

            eFileTexasCase.IsSubsequentFiling = @case.IsSubsequentFiling;
            if (eFileTexasCaseFilingEnvelope.Case.IsSubsequentFiling &&
                eFileTexasCaseFilingEnvelope.Case.CaseTrackingId.IsNullOrEmpty(true))
            {
                var result = _mediator.LookupCaseInEFileTexas(@case); // updates CaseTrackingId
                if (result.Item2.HasErrors)
                {
                    return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor(result.ToString()));
                }

                if (!(result.Item1 is null))
                {
                    eFileTexasCase.CaseTrackingGuid = eFileTexasCaseFilingEnvelope.Case.CaseTrackingId;
                }

                if (eFileTexasCase.CaseTrackingGuid is null && !court.AllowFilingIntoNonIndexedCase)
                {
                    return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor("This court does not allow filing into non-indexed cases."));
                }
            }

            if (IsTestSystem)
            {
                eFileTexasCase.CaseTitle = "EFSP TEST: mvbalaw.com test filing " + eFileTexasCase.CaseTitle;
            }

            AddPlaintiffsAndIntervenorsAndSetFilingParty(eFileTexasCaseFilingEnvelope, @case, eFileTexasCase, leadAttorney, court.AllowFilingIntoNonIndexedCase);

            if (eFileTexasCase.FilingParty is null)
            {
                return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor("Unable to determine an appropriate Filing Party."));
            }

            var notification = AddCoPlaintiffs(eFileTexasCaseFilingEnvelope, @case, eFileTexasCase, leadAttorney, court.AllowFilingIntoNonIndexedCase);
            if (!notification.IsValid)
            {
                var n = new Notification();
                n.Add(notification);
                return new Tuple<EFileTexasCase, Notification>(null, n);
            }

            var defendatNotification = AddDefendants(eFileTexasCaseFilingEnvelope, @case, eFileTexasCase, court.AllowFilingIntoNonIndexedCase);
            if (!defendatNotification.Item2.IsValid)
            {
                var n = new Notification();
                n.Add(defendatNotification.Item2);
                return new Tuple<EFileTexasCase, Notification>(null, n);
            }

            eFileTexasCase.DamageAmountCode = GetDamageAmountCode(@case);
            eFileTexasCase.RemedyCodes = GetRemedyCodes(@case);

            if (eFileTexasCaseFilingEnvelope.ServiceContacts.Any())
            {
                eFileTexasCase.ElectronicServiceInfo = eFileTexasCaseFilingEnvelope
                    .ServiceContacts
                    .Distinct()
                    .Select(x => new ElectronicServiceInfo
                    {
                        EFileTexasGuid = x.ServiceContactGuid,
                        Email = x.Email,
                        LastName = x.LastName,
                        FirstName = x.FirstName
                    })
                    .ToArray();
            }

            return new Tuple<EFileTexasCase, Notification>(eFileTexasCase, Notification.Empty);
        }

        public static Notification AddCoPlaintiffs(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, Case @case, IEFileTexasCase eFileTexasCase, IAttorney leadAttorney, bool allowFilingIntoNonIndexedCase)
        {
            var activeCoPlaintiffs = @case.CoPlaintiffs.Where(x => !x.Inactive);
            IEnumerable<Domain.Party> coPlaintiffs;
            if (@case.IsInitialFiling ||
                (string.IsNullOrEmpty(@case.CaseTrackingId) && allowFilingIntoNonIndexedCase))
            {
                coPlaintiffs = activeCoPlaintiffs;
            }
            else
            {
                coPlaintiffs = activeCoPlaintiffs.Where(x => eFileTexasCaseFilingEnvelope.SubsequentFilingParticipants.Any(y => y.ParticipantId == x.Id));
            }

            foreach (var coPlaintiff in coPlaintiffs)
            {
                var notification = CreateParty(coPlaintiff, @case);
                if (!notification.Item2.IsValid)
                {
                    return notification.Item2;
                }

                var plaintiff = notification.Item1;
                if (!(plaintiff.RoleCode is null))
                {
                    eFileTexasCase.CoPlaintiffs.Add(plaintiff);
                    plaintiff.Attorney = leadAttorney;
                }
            }

            return Notification.Empty;
        }

        public static Tuple<Party, Notification> AddIntervenors(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, Case @case, IEFileTexasCase eFileTexasCase, IAttorney leadAttorney, bool allowFilingIntoNonIndexedCase)
        {
            Party firstIntervenor = null;
            var activeIntervenors = @case.Intervenors.Where(x => !x.Inactive);
            IEnumerable<Domain.Party> intervenors;
            if (@case.IsInitialFiling || (string.IsNullOrEmpty(@case.CaseTrackingId) && allowFilingIntoNonIndexedCase))
            {
                intervenors = activeIntervenors;
            }
            else
            {
                intervenors = activeIntervenors.Where(x => eFileTexasCaseFilingEnvelope.SubsequentFilingParticipants.Any(y => y.ParticipantId == x.Id));
            }

            foreach (var party in intervenors)
            {
                var notification = CreateParty(party, @case);
                if (!notification.Item2.IsValid)
                {
                    return notification;
                }

                var intervenor = notification.Item1;
                if (intervenor.RoleCode is null)
                {
                    continue;
                }

                eFileTexasCase.Intervenors.Add(intervenor);
                if (party.ClientType != ClientType.MvbaClient)
                {
                    continue;
                }

                intervenor.Attorney = leadAttorney;
                if (firstIntervenor is null)
                {
                    firstIntervenor = notification.Item1;
                }
            }

            return new Tuple<Party, Notification>(firstIntervenor, Notification.Empty);
        }

        public static Tuple<Party, Notification> AddPlaintiffs(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, Case @case, IEFileTexasCase eFileTexasCase, IAttorney leadAttorney, bool allowFilingIntoNonIndexedCase)
        {
            Party firstPlaintiff = null;
            var activePlaintiffs = @case.Plaintiffs.Where(x => !x.Inactive);
            IEnumerable<Domain.Party> plaintiffs;
            if (@case.IsInitialFiling || (string.IsNullOrEmpty(@case.CaseTrackingId) && allowFilingIntoNonIndexedCase))
            {
                plaintiffs = activePlaintiffs;
            }
            else
            {
                plaintiffs = activePlaintiffs.Where(x => eFileTexasCaseFilingEnvelope.SubsequentFilingParticipants.Any(y => y.ParticipantId == x.Id));
            }

            foreach (var party in plaintiffs)
            {
                var notification = CreateParty(party, @case);
                if (!notification.Item2.IsValid)
                {
                    return notification;
                }

                var plaintiff = notification.Item1;
                if (plaintiff.RoleCode is null)
                {
                    continue;
                }

                eFileTexasCase.Plaintiffs.Add(plaintiff);
                if (party.ClientType != ClientType.MvbaClient)
                {
                    continue;
                }

                plaintiff.Attorney = leadAttorney;
                if (firstPlaintiff is null)
                {
                    firstPlaintiff = plaintiff;
                }
            }

            return new Tuple<Party, Notification>(firstPlaintiff, Notification.Empty);
        }

        public static string FormatStateCode(string stateCode)
        {
            return stateCode.ToUpper();
        }

        [CanBeNull]
        public static string GetCaseCategoryCode(Case @case)
        {
            if (!@case.IsInitialFiling)
            {
                // ReSharper disable once PossibleNullReferenceException
                return @case.FilingCourt.EFileTexasCaseCategory(@case.FilingCounty)?.Code;
            }

            // ReSharper disable once PossibleNullReferenceException
            return @case.FilingCounty.EFileTexasCaseCategory.Code;
        }

        [CanBeNull]
        public static string GetCaseTypeCode(Case @case)
        {
            if (!@case.IsInitialFiling)
            {
                if (@case.SuitType == SuitType.TaxWarrant)
                {
                    // ReSharper disable once PossibleNullReferenceException
                    return @case.FilingCourt.EFileTexasTaxWarrantCaseType(@case.FilingCounty)?.Code;
                }

                // ReSharper disable once PossibleNullReferenceException
                return @case.FilingCourt.EFileTexasSuitCaseType(@case.FilingCounty)?.Code;
            }

            if (@case.SuitType == SuitType.TaxWarrant)
            {
                // ReSharper disable once PossibleNullReferenceException
                return @case.FilingCounty.EFileTexasTaxWarrantCaseType.Code;
            }

            // ReSharper disable once PossibleNullReferenceException
            return @case.FilingCounty.EFileTexasSuitCaseType.Code;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        public static string GetDocumentFilingCode(Case @case, LegalDocument legalDocument)
        {
            if (!@case.IsInitialFiling)
            {
                // ReSharper disable once PossibleNullReferenceException
                var sameCounty = @case.FilingCourt.EFileTexasFilingCodeConfigurations
                    .Where(x => x.County == @case.FilingCounty)
                    .ToArray();
                var sameCaseType = sameCounty
                    .Where(x => x.CaseType == @case.SuitType.EFileTexasSuitType)
                    .ToArray();
                var sameLegalDocument = sameCaseType
                    .Where(x => x.LegalDocument == legalDocument)
                    .ToArray();
                var subsequent = sameLegalDocument
                    .Where(x => x.FilingType == EFileTexasFilingType.Subsequent)
                    .ToArray();
                if (!subsequent.Any())
                {
                    throw new ArgumentException("Failed to find a configured document filing code for " + legalDocument.Name);
                }

                if (subsequent.Length > 1)
                {
                    throw new ArgumentException("Cannot choose between multiple configured document filing codes for " + legalDocument.Name);
                }

                return subsequent.Single().Code;
            }
            else
            {
                // ReSharper disable once PossibleNullReferenceException
                var countyConfig = @case.FilingCounty.EFileTexasFilingCodeConfigurations
                    .Where(x => x.StateCourt is null);
                var sameCaseType = countyConfig
                    .Where(x => x.CaseType == @case.SuitType.EFileTexasSuitType)
                    .ToArray();
                var sameLegalDocument = sameCaseType
                    .Where(x => x.LegalDocument == legalDocument)
                    .ToArray();
                var initial = sameLegalDocument
                    .Where(x => x.FilingType == EFileTexasFilingType.Initial)
                    .ToArray();
                if (!initial.Any())
                {
                    throw new ArgumentException("Failed to find a configured document filing code for " + legalDocument.Name);
                }

                if (initial.Length > 1)
                {
                    throw new ArgumentException("Cannot choose between multiple configured document filing codes for " + legalDocument.Name);
                }

                return initial.Single().Code;
            }
        }

        public Tuple<EFileTexasCase, Notification> AddDefendants(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, Case @case, IEFileTexasCase eFileTexasCase, bool allowFilingIntoNonIndexedCase)
        {
            var activeDefendants = @case.ActiveDefendants.ToList();
            IList<Domain.Defendant> defendants;
            if (@case.IsInitialFiling ||
                (string.IsNullOrEmpty(@case.CaseTrackingId) && allowFilingIntoNonIndexedCase))
            {
                defendants = activeDefendants;
                if (defendants.All(x => x.Capacity != Capacity.PersonalLiability && x.Capacity != Capacity.NoPersonalLiability))
                {
                    return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor("At least one defendant on the case must be a non-Lienholder."));
                }
            }
            else
            {
                defendants = activeDefendants.Where(x => eFileTexasCaseFilingEnvelope.SubsequentFilingParticipants.Any(y => y.ParticipantId == x.Id)).ToList();
            }

            foreach (var x in defendants)
            {
                var notification = CreateDefendant(x, @case);
                if (!notification.Item2.IsValid)
                {
                    return new Tuple<EFileTexasCase, Notification>(null, notification.Item2);
                }

                if (notification.Item1.RoleCode is null)
                {
                    continue;
                }

                eFileTexasCase.Defendants.Add(notification.Item1);
            }

            return new Tuple<EFileTexasCase, Notification>(null, Notification.Empty);
        }

        public static Tuple<Address, Notification> CreateAddress(Domain.Address sourceAddress, ICourtSpecificFormattingRequirements courtSpecificFormattingRequirements)
        {
            if (sourceAddress is null)
            {
                return new Tuple<Address, Notification>(null, Notification.Empty);
            }

            if (sourceAddress.Street.IsNullOrEmpty(true) ||
                sourceAddress.City.IsNullOrEmpty(true) ||
                sourceAddress.ZipCode.IsNullOrEmpty(true))
            {
                // eFileTexas doesn't accept partial addresses
                return new Tuple<Address, Notification>(null, Notification.Empty);
            }

            if (sourceAddress.State is null)
            {
                return new Tuple<Address, Notification>(null, Notification.ErrorFor("Defendant address " + sourceAddress.ToLetterAddress() + " does not have a State."));
            }

            if (!sourceAddress.State.IsSupportedByEFileTexas)
            {
                // don't send addresses having state codes that eFileTexas doesn't recognize
                return new Tuple<Address, Notification>(null, Notification.Empty);
            }

            var address = new Address
            {
                Street = ApplyCourtSpecificFormattingRequirements(!string.IsNullOrEmpty(sourceAddress.CareOf) ? sourceAddress.CareOf : sourceAddress.Street, courtSpecificFormattingRequirements),
                Street2 = !string.IsNullOrEmpty(sourceAddress.CareOf) ? ApplyCourtSpecificFormattingRequirements(sourceAddress.Street, courtSpecificFormattingRequirements) : null,
                City = ApplyCourtSpecificFormattingRequirements(sourceAddress.City, courtSpecificFormattingRequirements),
                StateCode = FormatStateCode(sourceAddress.State.StateCode),
                PostalCode = sourceAddress.ZipCode,
                ZipPlus = sourceAddress.ZipPlus,
                CountryCode = Country.UnitedStates.CountryCode
            };
            return new Tuple<Address, Notification>(address, Notification.Empty);
        }

        public Tuple<Address, Notification> CreateAddress(AddressWithCountry sourceAddress, ICourtSpecificFormattingRequirements courtSpecificFormattingRequirements)
        {
            if (sourceAddress is null)
            {
                return new Tuple<Address, Notification>(null, Notification.Empty);
            }

            if (sourceAddress.Street.IsNullOrEmpty(true) ||
                sourceAddress.City.IsNullOrEmpty(true))
            {
                // eFileTexas doesn't accept partial addresses
                return new Tuple<Address, Notification>(null, Notification.Empty);
            }

            if (sourceAddress.CountryType == Country.UnitedStates)
            {
                if (sourceAddress.ZipCode.IsNullOrEmpty(true))
                {
                    // eFileTexas doesn't accept partial US addresses
                    return new Tuple<Address, Notification>(null, Notification.Empty);
                }
            }
            else if (sourceAddress.PostalCode.IsNullOrEmpty(true))
            {
                // eFileTexas doesn't accept partial non-US addresses
                return new Tuple<Address, Notification>(null, Notification.Empty);
            }

            if (sourceAddress.State is null && sourceAddress.CountryType?.IsSupportedByEFileTexas == true && _mediator.GetStatesForCountryOrderedByDisplayOrderNumber(sourceAddress.CountryType).Any())
            {
                return new Tuple<Address, Notification>(null, Notification.ErrorFor("Defendant address " + sourceAddress.ToLetterAddress() + " does not have a State."));
            }

            if (sourceAddress.State is null)
            {
                // per Aeridy, if no state don't send the address, see bugz: 43776 
                return new Tuple<Address, Notification>(null, Notification.Empty);
            }

            var address = new Address
            {
                Street = ApplyCourtSpecificFormattingRequirements(!string.IsNullOrEmpty(sourceAddress.CareOf) ? sourceAddress.CareOf : sourceAddress.Street, courtSpecificFormattingRequirements),
                Street2 = !string.IsNullOrEmpty(sourceAddress.CareOf) ? ApplyCourtSpecificFormattingRequirements(sourceAddress.Street, courtSpecificFormattingRequirements) : null,
                City = ApplyCourtSpecificFormattingRequirements(sourceAddress.City, courtSpecificFormattingRequirements),
                PostalCode = sourceAddress.CountryType == Country.UnitedStates ? sourceAddress.ZipCode : ApplyCourtSpecificFormattingRequirements(sourceAddress.PostalCode, courtSpecificFormattingRequirements),
                ZipPlus = sourceAddress.CountryType == Country.UnitedStates ? sourceAddress.ZipPlus : null,
                CountryCode = sourceAddress.CountryType?.CountryCode
            };
            if (sourceAddress.State?.IsSupportedByEFileTexas == true)
            {
                // only send state code if eFileTexas supports it
                address.StateCode = FormatStateCode(sourceAddress.State.StateCode);
            }

            return new Tuple<Address, Notification>(address, Notification.Empty);
        }

        public Tuple<Defendant, Notification> CreateDefendant(Domain.Defendant defendant, Case @case)
        {
            var request = new ParseDefendantNameAngular.Request
            {
                Name = defendant.Name
            };
            var parsedName = _mediator.Send(request).Result;
            if (parsedName.GivenName?.Length > MaxDefendantNamePartLength)
            {
                parsedName.GivenName = ChopNameAtLastSpaceBefore(parsedName.GivenName, MaxDefendantNamePartLength);
            }

            if (parsedName.MiddleName?.Length > MaxDefendantNamePartLength)
            {
                parsedName.MiddleName = ChopNameAtLastSpaceBefore(parsedName.MiddleName, MaxDefendantNamePartLength);
            }

            if (parsedName.Surname?.Length > MaxDefendantNamePartLength)
            {
                parsedName.Surname = ChopNameAtLastSpaceBefore(parsedName.Surname, MaxDefendantNamePartLength);
            }

            var isIndividual = defendant.DefendantType == SuitDefendantType.Individual &&
                               (!string.IsNullOrEmpty(defendant.Surname) || !string.IsNullOrEmpty(parsedName.Surname));
            var useParsedName = isIndividual &&
                                string.IsNullOrEmpty(defendant.GivenName) &&
                                string.IsNullOrEmpty(defendant.MiddleName) &&
                                string.IsNullOrEmpty(defendant.Surname);
            var defendantAddress = CreateAddress(defendant.ServiceAddress, @case.FilingCounty);
            if (!defendantAddress.Item2.IsValid)
            {
                return new Tuple<Defendant, Notification>(null, defendantAddress.Item2);
            }

            var caseEntityType = defendant.Capacity.CaseEntityType;
            if (caseEntityType is null)
            {
                return new Tuple<Defendant, Notification>(null, Notification.ErrorFor("There is no CaseEntityType for capacity " + defendant.Capacity.Description + "."));
            }

            var defendantNameSuffix = useParsedName ? parsedName.Suffix : defendant.NameSuffix;
            if (!string.IsNullOrEmpty(defendantNameSuffix))
            {
                defendantNameSuffix = new string(defendantNameSuffix.Where(char.IsLetterOrDigit).ToArray()); // https://github.com/mvbalaw/mvba-suit/issues/757
            }
            var defendant1 = new Defendant
            {
                IsIndividual = isIndividual,
                OrganizationName = ApplyCourtSpecificFormattingRequirements(isIndividual ? null : defendant.Name, @case.FilingCounty),
                GivenName = ApplyCourtSpecificFormattingRequirements(useParsedName ? parsedName.GivenName : defendant.GivenName, @case.FilingCounty),
                MiddleName = ApplyCourtSpecificFormattingRequirements(useParsedName ? parsedName.MiddleName : defendant.MiddleName, @case.FilingCounty),
                Surname = ApplyCourtSpecificFormattingRequirements(useParsedName ? parsedName.Surname : defendant.Surname, @case.FilingCounty),
                NameSuffix = ApplyCourtSpecificFormattingRequirements(defendantNameSuffix, @case.FilingCounty),
                MailingAddress = defendantAddress.Item1,
                RoleCode = GetParticipantRoleCode(caseEntityType, @case)
            };
            return new Tuple<Defendant, Notification>(defendant1, Notification.Empty);
        }

        [CanBeNull]
        public static string ChopNameAtLastSpaceBefore([CanBeNull] string name, int maxLength)
        {
            if (name is null)
            {
                return null;
            }

            if (name.Length < maxLength)
            {
                return name;
            }

            var chopped = name.Substring(0, maxLength);
            var lastSpace = chopped.LastIndexOf(' ');
            if (lastSpace != -1)
            {
                chopped = chopped.Substring(0, lastSpace);
            }

            return chopped;
        }

        private static string ApplyCourtSpecificFormattingRequirements(string value, ICourtSpecificFormattingRequirements courtSpecificFormattingRequirements)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            var result = value;
            if (courtSpecificFormattingRequirements.CapitalizePartyNamesAndAddressesWhenFiling)
            {
                result = result.ToUpper();
            }

            if (courtSpecificFormattingRequirements.RemovePunctuationFromPartyNamesAndAddressesWhenFiling)
            {
                result = new string(result.Where(x => char.IsLetterOrDigit(x) || char.IsWhiteSpace(x)).ToArray());
            }

            return result;
        }

        private static Tuple<Party, Notification> CreateParty(Domain.Party party, Case @case)
        {
            if (party.Name.Length > PartyNameMaxLength)
            {
                party.Name = ChopNameAtLastSpaceBefore(party.Name, PartyNameMaxLength) ?? "";
            }

            var result = new Party
            {
                OrganizationName = ApplyCourtSpecificFormattingRequirements(party.Name, @case.FilingCounty),
                IsIndividual = false, // our clients are government entities
                RoleCode = GetParticipantRoleCode(party.PartyType, @case),
                Guid = party.EFileTexasGuid
            };
            return new Tuple<Party, Notification>(result, Notification.Empty);
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static string GetDocumentTypeCode(Case @case, LegalDocument legalDocument)
        {
            if (!@case.IsInitialFiling)
            {
                // ReSharper disable once PossibleNullReferenceException
                var sameCounty = @case.FilingCourt.EFileTexasFilingCodeConfigurations
                    .Where(x => x.County == @case.FilingCounty)
                    .ToArray();
                var sameCaseType = sameCounty
                    .Where(x => x.CaseType == @case.SuitType.EFileTexasSuitType)
                    .ToArray();
                var sameLegalDocument = sameCaseType
                    .Where(x => x.LegalDocument == legalDocument)
                    .ToArray();
                var subsequent = sameLegalDocument
                    .Where(x => x.FilingType == EFileTexasFilingType.Subsequent)
                    .ToArray();
                if (!subsequent.Any())
                {
                    throw new ArgumentException("Failed to find a configured document type code for " + legalDocument.Name);
                }

                if (subsequent.Length > 1)
                {
                    throw new ArgumentException("Cannot choose between multiple configured document type codes for " + legalDocument.Name);
                }

                return subsequent.Single().EFileTexasDocumentTypeCode;
            }
            else
            {
                // ReSharper disable once PossibleNullReferenceException
                var countyConfig = @case.FilingCounty.EFileTexasFilingCodeConfigurations
                    .Where(x => x.StateCourt is null);
                var sameCaseType = countyConfig
                    .Where(x => x.CaseType == @case.SuitType.EFileTexasSuitType)
                    .ToArray();
                var sameLegalDocument = sameCaseType
                    .Where(x => x.LegalDocument == legalDocument)
                    .ToArray();
                var initial = sameLegalDocument
                    .Where(x => x.FilingType == EFileTexasFilingType.Initial)
                    .ToArray();
                if (!initial.Any())
                {
                    throw new ArgumentException("Failed to find a configured document type code for " + legalDocument.Name);
                }

                if (initial.Length > 1)
                {
                    throw new ArgumentException("Cannot choose between multiple configured document type codes for " + legalDocument.Name);
                }

                return initial.Single().EFileTexasDocumentTypeCode;
            }
        }

        [CanBeNull]
        private static string GetFilerTypeCode(Case @case)
        {
            if (@case.IsInitialFiling)
            {
                // ReSharper disable once PossibleNullReferenceException
                return @case.FilingCounty.EFileTexasFilerType.Code;
            }

            // ReSharper disable once PossibleNullReferenceException
            return @case.FilingCourt.EFileTexasFilerType(@case.FilingCounty)?.Code;
        }

        private static Tuple<CourtInfo, Notification> GetFilingCourt(string filingCourtCode, IEnumerable<CourtInfo> courts)
        {
            var court = courts.FirstOrDefault(x => x.Code == filingCourtCode);
            if (court is null)
            {
                return new Tuple<CourtInfo, Notification>(null, Notification.ErrorFor("Is the filing court/county configured for eFiling?"));
            }

            return new Tuple<CourtInfo, Notification>(court, Notification.Empty);
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static string GetParticipantRoleCode(SuitCaseEntityType partyType, Case @case)
        {
            IList<EFileTexasPartyTypeConfiguration> partyTypeConfigurations;
            EFileTexasFilingType texasFilingType;
            if (!@case.IsInitialFiling)
            {
                texasFilingType = EFileTexasFilingType.Subsequent;
                // ReSharper disable once PossibleNullReferenceException
                partyTypeConfigurations = @case.FilingCourt.EFileTexasPartyTypeConfigurations
                    .Where(x => x.County == @case.FilingCounty)
                    .ToList();
            }
            else
            {
                texasFilingType = EFileTexasFilingType.Initial;
                // ReSharper disable once PossibleNullReferenceException
                partyTypeConfigurations = @case.FilingCounty.EFileTexasPartyTypeConfigurations
                    .Where(x => x.StateCourt is null)
                    .ToList();
            }

            var caseType = @case.SuitType == SuitType.TaxWarrant
                ? EFileTexasConfigurationType.TaxWarrantCaseType
                : EFileTexasConfigurationType.SuitCaseType;

            var caseTypeMatches = partyTypeConfigurations
                .Where(x => x.CaseType == caseType)
                .ToArray();
            var filingTypeMatches = caseTypeMatches
                .Where(x => x.FilingType == texasFilingType)
                .ToArray();
            var partyTypeMatches = filingTypeMatches
                .Where(x => x.PartyType == partyType)
                .ToArray();

            if (partyTypeMatches.Length > 1)
            {
                throw new ArgumentException("Cannot choose between multiple configured party type codes for " + partyType.Description);
            }

            var config = partyTypeMatches.SingleOrDefault();
            return config?.Code;
        }

        [CanBeNull]
        private static string[] GetRemedyCodes(Case @case)
        {
            if (!@case.IsInitialFiling)
            {
                // don't submit remedy codes on subsequent filings
                return null;
            }

            // ReSharper disable once PossibleNullReferenceException
            var remedyCode = @case.FilingCounty.EFileTexasConfigurations.SingleOrDefault(x => x.ConfigurationType == EFileTexasConfigurationType.RemedyType);
            if (remedyCode is null)
            {
                return null;
            }

            return new[] { remedyCode.Code };
        }

        private static void SetFilingParty(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, EFileTexasCase eFileTexasCase, Party firstIntervenor, Party firstPlaintiff)
        {
            if (eFileTexasCaseFilingEnvelope.Case.SuitType == SuitType.Intervention)
            {
                eFileTexasCase.FilingParty = firstIntervenor ?? firstPlaintiff;
                if (!(firstIntervenor is null))
                {
                    if (!eFileTexasCase.Intervenors.Contains(firstIntervenor))
                    {
                        eFileTexasCase.Intervenors.Add(firstIntervenor);
                    }
                }
                else
                {
                    if (!eFileTexasCase.Plaintiffs.Contains(firstPlaintiff))
                    {
                        eFileTexasCase.Plaintiffs.Add(firstPlaintiff);
                    }
                }
            }
            else
            {
                eFileTexasCase.FilingParty = firstPlaintiff ?? firstIntervenor;
                if (!(firstPlaintiff is null))
                {
                    if (!eFileTexasCase.Plaintiffs.Contains(firstPlaintiff))
                    {
                        eFileTexasCase.Plaintiffs.Add(firstPlaintiff);
                    }
                }
                else
                {
                    if (!eFileTexasCase.Intervenors.Contains(firstIntervenor))
                    {
                        eFileTexasCase.Intervenors.Add(firstIntervenor);
                    }
                }
            }
        }

        private Notification AddPlaintiffsAndIntervenorsAndSetFilingParty(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, Case @case, EFileTexasCase eFileTexasCase, IAttorney leadAttorney, bool allowFilingIntoNonIndexedCase)
        {
            var notification = AddPlaintiffs(eFileTexasCaseFilingEnvelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
            if (!notification.Item2.IsValid)
            {
                return notification.Item2;
            }

            var firstPlaintiff = notification.Item1;

            notification = AddIntervenors(eFileTexasCaseFilingEnvelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
            if (!notification.Item2.IsValid)
            {
                return notification.Item2;
            }

            var firstIntervenor = notification.Item1;

            if (firstPlaintiff is null && firstIntervenor is null)
            {
                // non-integrated court OR inexact match on the name, so 
                // per Aeridy, pick the first one that is our client

                var intervenor = @case.Intervenors.Where(x => !x.Inactive).FirstOrDefault(x => x.ClientType == ClientType.MvbaClient);
                if (!(intervenor is null))
                {
                    notification = CreateParty(intervenor, @case);
                    if (!notification.Item2.IsValid)
                    {
                        return notification.Item2;
                    }

                    var party = notification.Item1;
                    if (!(party.RoleCode is null))
                    {
                        firstIntervenor = party;
                        firstIntervenor.Attorney = leadAttorney;
                    }
                }

                var plaintiff = @case.Plaintiffs.Where(x => !x.Inactive).FirstOrDefault(x => x.ClientType == ClientType.MvbaClient);
                if (!(plaintiff is null))
                {
                    notification = CreateParty(plaintiff, @case);
                    if (!notification.Item2.IsValid)
                    {
                        return notification.Item2;
                    }

                    var party = notification.Item1;
                    if (!(party.RoleCode is null))
                    {
                        firstPlaintiff = party;
                        firstPlaintiff.Attorney = leadAttorney;
                    }
                }
            }

            if (string.IsNullOrEmpty(eFileTexasCase.CaseTrackingGuid))
            {
                if (!string.IsNullOrEmpty(@case.CaseTrackingId))
                {
                    eFileTexasCase.CaseTrackingGuid = @case.CaseTrackingId;
                }
            }

            if (eFileTexasCaseFilingEnvelope.Case.IsInitialFiling)
            {
                SetFilingParty(eFileTexasCaseFilingEnvelope, eFileTexasCase, firstIntervenor, firstPlaintiff);
            }

            SetFilingParty(eFileTexasCaseFilingEnvelope, eFileTexasCase, @case);

            if (eFileTexasCase.FilingParty is null)
            {
                // non-integrated case or unable to match the party by name
                SetFilingParty(eFileTexasCaseFilingEnvelope, eFileTexasCase, firstIntervenor, firstPlaintiff);
            }

            return Notification.Empty;
        }

        private IDocument CreateAttachment(EFileTexasDocument eFileTexasDocument, Case @case, string baseDirectoryKey, IDocument leadDocument)
        {
            // ReSharper disable UseObjectOrCollectionInitializer
            var document = new Document();
            document.Title = eFileTexasDocument.LegalDocument.Name;
            document.FilePath = _ieFileTexasFileSystemService.GetFullFilePath(eFileTexasDocument, @case, baseDirectoryKey);
            document.FileName = @case.GetCaseNumber() + DocumentFileNameSeparator + eFileTexasDocument.LegalDocument.BaseFileName + DocumentFileNameSeparator + eFileTexasDocument.Id + ".pdf";
            document.UniqueId = GetUniqueId(eFileTexasDocument, @case);
            document.FilingCode = leadDocument.FilingCode;
            document.DocumentTypeCode = eFileTexasDocument.DocumentTypeCode;
            document.BinaryCategoryCode = eFileTexasDocument.FilingComponentCode;
            // ReSharper restore UseObjectOrCollectionInitializer
            return document;
        }

        public static string GetUniqueId(EFileTexasDocument eFileTexasDocument, Case @case)
        {
            var machineName = Environment.MachineName;
            if (SubmitEFileTexasFiling.IsProgrammerBoxPointedToProd())
            {
                machineName = "SUITWEBPRD";
            }
            return machineName + "." + @case.ControlNumber + "." + eFileTexasDocument.Id;
        }

        private CaseFiling CreateCaseFiling(string baseDirectoryKey, EFileTexasDocumentFiling filing, Case @case)
        {
            var leadDocument = CreateLeadDocument(filing.LeadDocument, @case, baseDirectoryKey);
            // ReSharper disable UseObjectOrCollectionInitializer
            var caseFiling = new CaseFiling();
            caseFiling.LeadDocument = leadDocument;
            caseFiling.Attachments = filing.OtherDocuments
                .Concat(filing.Attachments)
                .Select(y => CreateAttachment(y, @case, baseDirectoryKey, leadDocument))
                .ToList();

            if (filing.EFileTexasCaseFilingEnvelope.ServiceType == EFileTexasEnvelopeServiceType.FileAndServe)
            {
                caseFiling.Comment = filing.FilingSubmissionComment;
            }
            // ReSharper restore UseObjectOrCollectionInitializer
            return caseFiling;
        }

        private IDocument CreateLeadDocument(EFileTexasDocument eFileTexasDocument, Case @case, string baseDirectoryKey)
        {
            // ReSharper disable UseObjectOrCollectionInitializer
            var document = new Document();
            document.Title = eFileTexasDocument.Description ?? eFileTexasDocument.LegalDocument.Name;
            document.FilePath = _ieFileTexasFileSystemService.GetFullFilePath(eFileTexasDocument, @case, baseDirectoryKey);
            document.FileName = @case.GetCaseNumber() + DocumentFileNameSeparator + eFileTexasDocument.LegalDocument.BaseFileName + DocumentFileNameSeparator + eFileTexasDocument.Id + ".pdf";
            document.UniqueId = Environment.MachineName + "." + @case.ControlNumber + "." + eFileTexasDocument.Id;
            document.FilingCode = GetDocumentFilingCode(@case, eFileTexasDocument.LegalDocument);
            document.DocumentTypeCode = GetDocumentTypeCode(@case, eFileTexasDocument.LegalDocument);
            document.BinaryCategoryCode = eFileTexasDocument.FilingComponentCode ?? StandAloneDocumentCode;
            // ReSharper restore UseObjectOrCollectionInitializer

            if (eFileTexasDocument.OptionalServices.Any() && eFileTexasDocument.EFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope.ServiceType == EFileTexasEnvelopeServiceType.FileAndServe)
            {
                document.OptionalServices = eFileTexasDocument.OptionalServices
                    .Select(x =>
                    {
                        var service = new OptionalService
                        {
                            Code = x.Code,
                            Multiplier = x.Multiplier
                        };
                        return service;
                    })
                    .Cast<IOptionalService>()
                    .ToArray();
            }

            return document;
        }

        [CanBeNull]
        private string GetDamageAmountCode(Case @case)
        {
            if (!@case.IsInitialFiling)
            {
                // don't submit damage amount codes on subsequent filings
                return null;
            }

            // ReSharper disable once PossibleNullReferenceException
            var possibleDamageCodes = @case.FilingCounty.EFileTexasDamageAmountTypeConfigurations.OrderByDescending(x => x.DamageAmountType.MinAmount).ToArray();

            foreach (var tract in @case.Tracts)
            {
                _mediator.Send(new SetCurrentTotalDue.Request(tract, @case.FileDate.HasValue)).Wait();
                _mediator.Send(new UpdateCoPlaintiffAmounts.Request(tract)).Wait();
            }

            var totalDue = @case.Tracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).Sum(x => x.CurrentTotalDue);
            var damageCode = possibleDamageCodes.FirstOrDefault(x => x.DamageAmountType.MinAmount <= totalDue);

            return damageCode?.Code;
        }

        private Notification SetFilingParty(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, EFileTexasCase eFileTexasCase, Case @case)
        {
            if (!(eFileTexasCase.FilingParty?.Guid is null))
            {
                return Notification.Empty;
            }

            var caseResult = _mediator.GetCaseFromEFileTexas(@case);
            if (!caseResult.Item2.IsValid || caseResult.Item1 is null)
            {
                return Notification.Empty;
            }

            var caseParticipants = caseResult.Item1.Participants ?? Array.Empty<CaseParticipant>();
            var matchingPartyParticipants = ParticipantTools.MatchSuitPartiesToEFilingCaseParticipants(caseParticipants, eFileTexasCaseFilingEnvelope.Case);
            if (matchingPartyParticipants.Count == 0)
            {
                return Notification.Empty;
            }

            var matchingParty = matchingPartyParticipants.First().Item1;
            var firstParticipantGuid = matchingPartyParticipants.First().Item2.Guid; // guid of first participant that matches
            if (!(eFileTexasCase.FilingParty is null))
            {
                ((Party)eFileTexasCase.FilingParty).Guid = firstParticipantGuid;
            }
            else
            {
                matchingParty.EFileTexasGuid = firstParticipantGuid;
                var notification = CreateParty(matchingParty, @case);
                if (!notification.Item2.IsValid)
                {
                    return notification.Item2;
                }

                eFileTexasCase.FilingParty = notification.Item1;
            }

            return Notification.Empty;
        }

        protected override Tuple<EFileTexasCase, Notification> Handle(Request request)
        {
            return Convert(request.EFileTexasCaseFilingEnvelope, request.FilingCourtCode, request.CaseCategoryCode, request.CaseTypeCode, request.BaseDirectoryKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<EFileTexasCase, Notification>>
        {
            public Request([NotNull] EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope, [NotNull] string filingCourtCode, [NotNull] string caseCategoryCode, [NotNull] string caseTypeCode, [NotNull] string baseDirectoryKey)
            {
                EFileTexasCaseFilingEnvelope = eFileTexasCaseFilingEnvelope;
                FilingCourtCode = filingCourtCode;
                CaseCategoryCode = caseCategoryCode;
                CaseTypeCode = caseTypeCode;
                BaseDirectoryKey = baseDirectoryKey;
            }

            public EFileTexasCaseFilingEnvelope EFileTexasCaseFilingEnvelope { get; }
            public string FilingCourtCode { get; }
            public string CaseCategoryCode { get; }
            public string CaseTypeCode { get; }
            public string BaseDirectoryKey { get; }
        }
    }
}