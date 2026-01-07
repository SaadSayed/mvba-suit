using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Common.Persistence.Validation.Validators
{

    [UsedImplicitly]
	public class PropertyValueValidatorType
	{
        private static readonly Dictionary<string, PropertyValueValidatorType> Lookup = new Dictionary<string, PropertyValueValidatorType>();
		
		// source: http://regexlib.com/REDetails.aspx?regexp_id=146
		private const string UrlRegex = @"^(http|https|ftp)\://[a-zA-Z0-9\-\.]+\.[a-zA-Z]{2,3}(:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*$";

        public static readonly PropertyValueValidatorType CommonClaimsAgent = new PropertyValueValidatorType("common-claims-agent", null, FieldValidationType.CommonClaimsAgent);
		public static readonly PropertyValueValidatorType Date = new PropertyValueValidatorType("date", null, FieldValidationType.Date);
		public static readonly PropertyValueValidatorType Digits = new PropertyValueValidatorType("digits", "^[0-9]+$", FieldValidationType.Digits);
		public static readonly PropertyValueValidatorType DollarAmount = new PropertyValueValidatorType("dollar-amount", null, FieldValidationType.DollarAmount);
        public static readonly PropertyValueValidatorType DomainTypeId = new PropertyValueValidatorType("domain-type-id", null, FieldValidationType.DomainTypeId);
        public static readonly PropertyValueValidatorType DomainTypeIdOrKey = new PropertyValueValidatorType("domain-type-id-or-key", null, FieldValidationType.DomainTypeIdOrKey);
        public static readonly PropertyValueValidatorType DomainTypeKey = new PropertyValueValidatorType("domain-type-key", null, FieldValidationType.DomainTypeKey);
		public static readonly PropertyValueValidatorType Email = new PropertyValueValidatorType("email", null, FieldValidationType.Email);
		public static readonly PropertyValueValidatorType EnterprisePropertyAccount = new PropertyValueValidatorType("enterprise-property-account", null, FieldValidationType.EnterprisePropertyAccount);
        public static readonly PropertyValueValidatorType Month = new PropertyValueValidatorType("month", null, FieldValidationType.Month);
        public static readonly PropertyValueValidatorType NamedConstant = new PropertyValueValidatorType("named-constant", null, FieldValidationType.NamedConstant);
		public static readonly PropertyValueValidatorType None = new PropertyValueValidatorType("none", ".*", FieldValidationType.None);
        public static readonly PropertyValueValidatorType NonNegativeDollarAmount = new PropertyValueValidatorType("non-negative-dollar-amount", null, FieldValidationType.NonNegativeDollarAmount);
        public static readonly PropertyValueValidatorType NonNegativeRate = new PropertyValueValidatorType("non-negative-rate", null, FieldValidationType.NonNegativeRate);
        public static readonly PropertyValueValidatorType OneBasedIntegerRange = new PropertyValueValidatorType("1-based range", null, FieldValidationType.OneBasedIntegerRange);
        public static readonly PropertyValueValidatorType Time = new PropertyValueValidatorType("time", null, FieldValidationType.Time);
        public static readonly PropertyValueValidatorType Url = new PropertyValueValidatorType("url", UrlRegex, FieldValidationType.Url);
        public static readonly PropertyValueValidatorType WorkOrder = new PropertyValueValidatorType("work-order", null, FieldValidationType.WorkOrder);
		public static readonly PropertyValueValidatorType Year = new PropertyValueValidatorType("year", null, FieldValidationType.Year);
        public static readonly PropertyValueValidatorType ZeroBasedIntegerRange = new PropertyValueValidatorType("0-based range", null, FieldValidationType.ZeroBasedIntegerRange);

        private PropertyValueValidatorType(string validatorTypeKey, string regex, FieldValidationType fieldValidationType)
		{
			ValidatorTypeKey = validatorTypeKey;
			Regex = regex;
            FieldValidationType = fieldValidationType;
			Lookup.Add(validatorTypeKey.ToLower(), this);
		}

        public FieldValidationType FieldValidationType { get; }

        // ReSharper disable once MemberCanBePrivate.Global
		public string Regex { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string ValidatorTypeKey { get; }

        [NotNull]
        public static PropertyValueValidatorType GetFor(FieldValidationType fieldValidationType)
        {
            return Lookup.Values.First(x => x.FieldValidationType == fieldValidationType);
        }

        [NotNull]
		public static PropertyValueValidatorType GetFor([CanBeNull] string validationType)
		{
			if (validationType is null)
			{
				return None;
			}

			if (!Lookup.TryGetValue(validationType.ToLower(), out var result))
			{
				return None;
			}
			return result;
		}

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        public bool IsValid(string input, [NotNull] string assemblyQualifiedName, string propertyName, [CanBeNull] out Alert alert)
        {
            switch (FieldValidationType)
            {
                case FieldValidationType.CommonClaimsAgent:
                    return IsValidBankruptcyClaimsAgent(input, propertyName, out alert);
                case FieldValidationType.Date:
                    return IsValidDate(input, propertyName, out alert);
                case FieldValidationType.DollarAmount:
                    return IsValidDollarAmount(input, propertyName, out alert);
                case FieldValidationType.DomainTypeId:
                    return IsValidDomainTypeId(input, assemblyQualifiedName, propertyName, out alert);
                case FieldValidationType.DomainTypeIdOrKey:
                    return IsValidDomainTypeIdOrKey(input, assemblyQualifiedName, propertyName, out alert);
                case FieldValidationType.DomainTypeKey:
                    return IsValidDomainTypeKey(input, assemblyQualifiedName, propertyName, out alert);
                case FieldValidationType.Email:
                    return IsValidEmail(input, propertyName, out alert);
                case FieldValidationType.EnterprisePropertyAccount:
                    return IsValidEnterprisePropertyAccount(input, propertyName, out alert);
                case FieldValidationType.Month:
                    return IsValidMonth(input, propertyName, out alert);
                case FieldValidationType.None:
                    alert = null;
                    return true;
                case FieldValidationType.NamedConstant:
                    return IsValidNamedConstantKey(input, assemblyQualifiedName, propertyName, out alert);
                case FieldValidationType.NonNegativeDollarAmount:
                    return IsValidNonNegativeDollarAmount(input, propertyName, out alert);
                case FieldValidationType.NonNegativeRate:
                    return IsValidNonNegativeRate(input, propertyName, out alert);
                case FieldValidationType.OneBasedIntegerRange:
                    return IsValidOneBasedIntegerRange(input, propertyName, out alert);
                case FieldValidationType.Time:
                    return IsValidTime(input, propertyName, out alert);
                case FieldValidationType.WorkOrder:
                    return IsValidWorkOrder(input, propertyName, out alert);
                case FieldValidationType.Year:
                    return IsValidYear(input, propertyName, out alert);
                case FieldValidationType.ZeroBasedIntegerRange:
                    return IsValidZeroBasedIntegerRange(input, propertyName, out alert);
                default:
                    if (new Regex(Regex, RegexOptions.IgnoreCase).IsMatch(input))
                    {
                        alert = null;
                        return true;
                    }
                    alert = Alert.Failure($"{propertyName} contains '{input}' which does not match the pattern for {ValidatorTypeKey}.");
                    return false;
            }
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidEmail([CanBeNull] string input, [NotNull] string propertyName, [CanBeNull] out Alert alert)
        {
            // just enforce that it is not null and not empty and contains '@'

            if (input is null)
            {
                alert = Alert.Failure(propertyName+" is required.");
                return false;
            }

            if (input.IsNullOrEmpty(true)) // empty
            {
                alert = Alert.Failure(propertyName + " cannot be empty.");
                return false;
            }

            if (!input.Contains("@"))
            {
                alert = Alert.Failure(propertyName +" should contain at least one email address.");
                return false;
            }

            // examples seen in data:
            // anna.spinks@texasattorneygeneral.gov
            // sam.turner@lgbs.com and angie.lopez@lgbs.com
            // jeffrey.garcia@lgbs.com/ Marcos.mancha@lgbs.com
            // litigation@stavroskellylaw.comwendy@stavroskellylaw.com
            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidDate([CanBeNull] string input, string propertyName, [CanBeNull] out Alert alert)
        {
            var (date, dateAlert) = input.TryGetDateOrAlert(propertyName);
            if (date is null)
            {
                alert = dateAlert;
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidNonNegativeRate(string input, string propertyName, [CanBeNull] out Alert alert)
        {
            var rate = input.TryGetDecimal();
            if (rate is null)
            {
                alert = Alert.Failure("Invalid "+propertyName+" '"+input+"' should be decimal value in range 0-1");
                return false;
            }

            if (rate < 0)
            {
                alert = Alert.Failure(propertyName + " cannot be negative.");
                return false;
            }

            if (rate > 1)
            {
                alert = Alert.Failure(propertyName + " must be less than 1.");
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidOneBasedIntegerRange(string input, string propertyName, [CanBeNull] out Alert alert)
        {
            if (!int.TryParse(input, out var value))
            {
                alert = Alert.Failure("Invalid " + propertyName + " '" + input + "' should be an integer value.");
            }

            if (value < 1)
            {
                alert = Alert.Failure("Invalid " + propertyName + " '" + input + "' should be an integer value greater than 0.");
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidZeroBasedIntegerRange(string input, string propertyName, [CanBeNull] out Alert alert)
        {
            if (!int.TryParse(input, out var value))
            {
                alert = Alert.Failure("Invalid " + propertyName + " '" + input + "' should be an integer value.");
            }

            if (value < 0)
            {
                alert = Alert.Failure("Invalid " + propertyName + " '" + input + "' should be a non-negative integer value.");
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidDollarAmount([CanBeNull] string input, string propertyName, [CanBeNull] out Alert alert)
        {
            var amount = input.TryGetDollarAmount();
            if (amount is null)
            {
                alert = Alert.Failure("Invalid "+propertyName+" '" + input+"'");
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidEnterprisePropertyAccount(string input, string propertyName, [CanBeNull] out Alert alert)
        {
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            if (!ravenDbRepository.Exists<EnterprisePropertyAccount>(input))
            {
                alert = Alert.GetIdInvalidForTypeAlert<EnterprisePropertyAccount>(input);
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidWorkOrder(string input, string propertyName, [CanBeNull] out Alert alert)
        {
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            if (!ravenDbRepository.Exists<RavenWorkOrder>(input))
            {
                alert = Alert.GetIdInvalidForTypeAlert<RavenWorkOrder>(input);
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidBankruptcyClaimsAgent([NotNull] string input, string propertyName, [CanBeNull] out Alert alert)
        {
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            if (!ravenDbRepository.Exists<RavenCommonClaimsAgent>(input))
            {
                alert = Alert.GetIdInvalidForTypeAlert<RavenCommonClaimsAgent>(input);
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidDomainTypeId([NotNull] string id, [NotNull] string assemblyQualifiedName, string propertyName, [CanBeNull] out Alert alert)
        {
            var type = Type.GetType(assemblyQualifiedName);
            if (type is null)
            {
                throw new ArgumentException($"Type '{assemblyQualifiedName}' not found.");
            }

            if (id.IsNullOrEmpty(true))
            {
                var typeDescription = type.GetUiDescription();
                alert = Alert.Failure("Unable to find " + typeDescription + " with id '" + id + "'.");
                alert.StatusCode = 422; // https://github.com/mvbalaw/mvba-suit/issues/868 -- missing content instead of bad id
                return false;
            }

            if (!int.TryParse(id, out var intId))
            {
                var typeDescription = type.GetUiDescription();
                alert = Alert.Failure($"Expected integer {typeDescription} Id but received '{id}'.");
                alert.StatusCode = 404; // https://github.com/mvbalaw/mvba-suit/issues/868
                return false;
            }

            if (type == typeof(BankruptcyCase))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                if (ravenDbRepository.Exists<RavenBankruptcyCase>(id))
                {
                    alert = null;
                    return true;
                }
            }
            else if (type == typeof(BankruptcyPropertyAccount))
            {
                var iPropertyAccountId = id.ToInt32();
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<RavenBankruptcyTractPropertyAccount>(nameof(BankruptcyCasePropertyAccountSearchIndex))
                        .Any(x => x.PropertyAccountId == iPropertyAccountId);
                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }
            else if (type == typeof(BankruptcyTract))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                if (ravenDbRepository.Exists<RavenBankruptcyCaseTract>(id))
                {
                    alert = null;
                    return true;
                }
            }
            else if (type == typeof(Case))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                if (ravenDbRepository.Exists<RavenSuitCase>(id))
                {
                    alert = null;
                    return true;
                }
            }
            else if (type == typeof(Claimant))
            {
                var iClaimantId = id.ToInt32();
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<RavenBankruptcyClaimant>(nameof(BankruptcyCaseClaimantSearchIndex))
                        .Any(x => x.ClaimantId == iClaimantId);
                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }
            else if (type == typeof(County))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                if (ravenDbRepository.Exists<RavenCounty>(id))
                {
                    alert = null;
                    return true;
                }
            }
            else if (type == typeof(EFileTexasCaseFilingEnvelope))
            {
                var iEnvelopeId = id.ToInt32();
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<RavenSuitEFileTexasCaseFilingEnvelope>(nameof(SuitCaseEFilingEnvelopeSearchIndex))
                        .Any(x => x.EFileTexasCaseFilingEnvelopeId == iEnvelopeId);
                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }
            if (type == typeof(Defendant))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                if (ravenDbRepository.Exists<RavenSuitCaseDefendant>(id))
                {
                    alert = null;
                    return true;
                }
            }
            else if (type == typeof(Participant))
            {
                var iParticipantId = id.ToInt32();
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<RavenBankruptcyParticipant>(nameof(BankruptcyCaseParticipantSearchIndex))
                        .Any(x => x.ParticipantId == iParticipantId);
                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }
            else if (type == typeof(Party))
            {
                var iPartyId = id.ToInt32();
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<RavenSuitParty>(nameof(SuitCasePartySearchIndex))
                        .Any(x => x.PartyId == iPartyId);
                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }
            else if (type == typeof(TractPropertyAccount))
            {
                var iPropertyAccountId = id.ToInt32();
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<RavenSuitTractPropertyAccount>(nameof(SuitCasePropertyAccountSearchIndex))
                        .Any(x => x.PropertyAccountId == iPropertyAccountId);
                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }
            else if (type == typeof(Tract))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                if (ravenDbRepository.Exists<RavenSuitCaseTract>(id))
                {
                    alert = null;
                    return true;
                }
            }
            else if (type == typeof(User))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                if (ravenDbRepository.Exists<RavenUser>(id))
                {
                    alert = null;
                    return true;
                }
            }

            // use a more costly check
            var repository = IoCUtility.GetInstance<IRepository>();
            var openGenericMethod = typeof(IRepository).GetMethod(nameof(IRepository.Exists), BindingFlags.Instance | BindingFlags.Public, null, CallingConventions.HasThis, new[] { typeof(int) }, null);
            if (openGenericMethod is null)
            {
                throw new ArgumentException($"Method '{nameof(IRepository.Exists)}' not found.");
            }

            var closedGenericMethod = openGenericMethod.MakeGenericMethod(type);
            object[] parameters = { intId };
            var exists = (bool)closedGenericMethod.Invoke(repository, parameters);
            if (exists)
            {
                alert = null;
            }
            else
            {
                var typeDescription = type.GetUiDescription();
                alert = Alert.Failure("Unable to find " + typeDescription + " with id '" + id + "'.");
                alert.StatusCode = 404; // https://github.com/mvbalaw/mvba-suit/issues/868
            }

            return exists;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidDomainTypeIdOrKey([NotNull] string id, [NotNull] string assemblyQualifiedName, string propertyName, [CanBeNull] out Alert alert)
        {
            var type = Type.GetType(assemblyQualifiedName);
            if (type is null)
            {
                throw new ArgumentException($"Type '{assemblyQualifiedName}' not found.");
            }

            if (id.IsNullOrEmpty(true))
            {
                var typeDescription = type.GetUiDescription();
                alert = Alert.Failure("Unable to find " + typeDescription + " with id '" + id + "'.");
                alert.StatusCode = 422; // https://github.com/mvbalaw/mvba-suit/issues/868 -- missing content instead of bad id
                return false;
            }

            if (int.TryParse(id, out var intId))
            {
                if (type == typeof(BankruptcyCase))
                {
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    if (ravenDbRepository.Exists<RavenBankruptcyCase>(id))
                    {
                        alert = null;
                        return true;
                    }
                }
                else if (type == typeof(BankruptcyPropertyAccount))
                {
                    var iPropertyAccountId = id.ToInt32();
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    using (var session = ravenDbRepository.OpenSessionForQuery)
                    {
                        var anyMatched = session.Query<RavenBankruptcyTractPropertyAccount>(nameof(BankruptcyCasePropertyAccountSearchIndex))
                            .Any(x => x.PropertyAccountId == iPropertyAccountId);
                        if (anyMatched)
                        {
                            alert = null;
                            return true;
                        }
                    }
                }
                else if (type == typeof(BankruptcyTract))
                {
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    if (ravenDbRepository.Exists<RavenBankruptcyCaseTract>(id))
                    {
                        alert = null;
                        return true;
                    }
                }
                else if (type == typeof(Case))
                {
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    if (ravenDbRepository.Exists<RavenSuitCase>(id))
                    {
                        alert = null;
                        return true;
                    }
                }
                else if (type == typeof(Claimant))
                {
                    var iClaimantId = id.ToInt32();
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    using (var session = ravenDbRepository.OpenSessionForQuery)
                    {
                        var anyMatched = session.Query<RavenBankruptcyClaimant>(nameof(BankruptcyCaseClaimantSearchIndex))
                            .Any(x => x.ClaimantId == iClaimantId);
                        if (anyMatched)
                        {
                            alert = null;
                            return true;
                        }
                    }
                }
                else if (type == typeof(County))
                {
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    if (ravenDbRepository.Exists<RavenCounty>(id))
                    {
                        alert = null;
                        return true;
                    }
                }
                else if (type == typeof(EFileTexasCaseFilingEnvelope))
                {
                    var iEnvelopeId = id.ToInt32();
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    using (var session = ravenDbRepository.OpenSessionForQuery)
                    {
                        var anyMatched = session.Query<RavenSuitEFileTexasCaseFilingEnvelope>(nameof(SuitCaseEFilingEnvelopeSearchIndex))
                            .Any(x => x.EFileTexasCaseFilingEnvelopeId == iEnvelopeId);
                        if (anyMatched)
                        {
                            alert = null;
                            return true;
                        }
                    }
                }
                if (type == typeof(Defendant))
                {
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    if (ravenDbRepository.Exists<RavenSuitCaseDefendant>(id))
                    {
                        alert = null;
                        return true;
                    }
                }
                else if (type == typeof(Participant))
                {
                    var iParticipantId = id.ToInt32();
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    using (var session = ravenDbRepository.OpenSessionForQuery)
                    {
                        var anyMatched = session.Query<RavenBankruptcyParticipant>(nameof(BankruptcyCaseParticipantSearchIndex))
                            .Any(x => x.ParticipantId == iParticipantId);
                        if (anyMatched)
                        {
                            alert = null;
                            return true;
                        }
                    }
                }
                else if (type == typeof(Party))
                {
                    var iPartyId = id.ToInt32();
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    using (var session = ravenDbRepository.OpenSessionForQuery)
                    {
                        var anyMatched = session.Query<RavenSuitParty>(nameof(SuitCasePartySearchIndex))
                            .Any(x => x.PartyId == iPartyId);
                        if (anyMatched)
                        {
                            alert = null;
                            return true;
                        }
                    }
                }
                else if (type == typeof(TractPropertyAccount))
                {
                    var iPropertyAccountId = id.ToInt32();
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    using (var session = ravenDbRepository.OpenSessionForQuery)
                    {
                        var anyMatched = session.Query<RavenSuitTractPropertyAccount>(nameof(SuitCasePropertyAccountSearchIndex))
                            .Any(x => x.PropertyAccountId == iPropertyAccountId);
                        if (anyMatched)
                        {
                            alert = null;
                            return true;
                        }
                    }
                }
                else if (type == typeof(Tract))
                {
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    if (ravenDbRepository.Exists<RavenSuitCaseTract>(id))
                    {
                        alert = null;
                        return true;
                    }
                }
                else if (type == typeof(User))
                {
                    var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                    if (ravenDbRepository.Exists<RavenUser>(id))
                    {
                        alert = null;
                        return true;
                    }
                }

                var repository = IoCUtility.GetInstance<IRepository>();
                var openGenericMethod = typeof(IRepository).GetMethod(nameof(IRepository.Exists), BindingFlags.Instance | BindingFlags.Public, null, CallingConventions.HasThis, new[] { typeof(int) }, null);
                if (openGenericMethod is null)
                {
                    throw new ArgumentException($"Method '{nameof(IRepository.Exists)}' not found.");
                }

                var closedGenericMethod = openGenericMethod.MakeGenericMethod(type);
                object[] parameters = { intId };
                var exists = (bool)closedGenericMethod.Invoke(repository, parameters);
                if (exists)
                {
                    alert = null;
                }
                else
                {
                    var typeDescription = type.GetUiDescription();
                    alert = Alert.Failure("Unable to find " + typeDescription + " with id '" + id + "'.");
                    alert.StatusCode = 404; // https://github.com/mvbalaw/mvba-suit/issues/868
                }

                return exists;
            }

            // the id isn't an integer

            if (type == typeof(BankruptcyCase))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<BankruptcyCaseSearchIndex.BankruptcyCaseSearchFields, BankruptcyCaseSearchIndex>()
                        .Any(x => x.CaseNumber == id);

                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }
            else if (type == typeof(Case))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
                        .Any(x => x.ControlNumber == id);
                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }
            else if (type == typeof(Jurisdiction))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                if (ravenDbRepository.Exists<RavenJurisdictionMassMailDefault>(id))
                {
                    alert = null;
                    return true;
                }
            }
            else if (type == typeof(User))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<RavenUser>(nameof(UserSearchIndex))
                        .Any(x => x.LoginName == id);
                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }

            // use a more costly check
            var typeName = type.Name;
            var extensionName = "TryGet" + typeName + "OrAlert";
            var method = typeof(MediatorExtensions).GetMethods().FirstOrDefault(x => x.Name == extensionName);
            if (method is null)
            {
                throw new ArgumentException($"Method '{extensionName}' not found.");
            }

            var mediator = IoCUtility.GetInstance<IMediator>();
            var tuple = method.Invoke(null, new object[] { mediator, id });
            var tupleType = tuple.GetType();
            // ReSharper disable once PossibleNullReferenceException
            if (tupleType.GetProperty(nameof(Tuple<string>.Item1)).GetValue(tuple) is null)
            {
                // ReSharper disable once PossibleNullReferenceException
                alert = (Alert)tupleType.GetProperty(nameof(Tuple<string, Alert>.Item2)).GetValue(tuple);
                alert.StatusCode = 404; // https://github.com/mvbalaw/mvba-suit/issues/868
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidDomainTypeKey([NotNull] string key, [NotNull] string assemblyQualifiedName, string propertyName, [CanBeNull] out Alert alert)
        {
            var type = Type.GetType(assemblyQualifiedName);
            if (type is null)
            {
                throw new ArgumentException($"Type '{assemblyQualifiedName}' not found.");
            }

            if (key.IsNullOrEmpty(true))
            {
                var typeDescription = type.GetUiDescription();
                alert = Alert.Failure("Unable to find " + typeDescription + " with id '" + key + "'.");
                alert.StatusCode = 422; // https://github.com/mvbalaw/mvba-suit/issues/868 -- missing content instead of bad id
                return false;
            }

            if (int.TryParse(key, out _))
            {
                var typeDescription = type.GetUiDescription();
                alert = Alert.Failure($"Expected non-integer {typeDescription} Key but received '{key}'.");
                alert.StatusCode = 404; // https://github.com/mvbalaw/mvba-suit/issues/868
                return false;
            }

            if (type == typeof(BankruptcyCase))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<BankruptcyCaseSearchIndex.BankruptcyCaseSearchFields, BankruptcyCaseSearchIndex>()
                        .Any(x => x.CaseNumber == key);

                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }
            else if (type == typeof(Case))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<SuitCaseSearchIndex.SuitCaseSearchFields, SuitCaseSearchIndex>()
                        .Any(x => x.ControlNumber == key);
                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }
            else if (type == typeof(Jurisdiction))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                if (ravenDbRepository.Exists<RavenJurisdictionMassMailDefault>(key))
                {
                    alert = null;
                    return true;
                }
            }
            else if (type == typeof(User))
            {
                var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var anyMatched = session.Query<RavenUser>(nameof(UserSearchIndex))
                        .Any(x => x.LoginName == key);
                    if (anyMatched)
                    {
                        alert = null;
                        return true;
                    }
                }
            }

            // use a more costly check
            var typeName = type.Name;
            var extensionName = "TryGet" + typeName + "OrAlert";
            var method = typeof(MediatorExtensions).GetMethods().FirstOrDefault(x=>x.Name == extensionName);
            if (method is null)
            {
                throw new ArgumentException($"Method '{extensionName}' not found.");
            }

            var mediator = IoCUtility.GetInstance<IMediator>();
            var tuple = method.Invoke(null, new object[]{mediator, key});
            var tupleType = tuple.GetType();
            // ReSharper disable once PossibleNullReferenceException
            if (tupleType.GetProperty(nameof(Tuple<string>.Item1)).GetValue(tuple) is null)
            {
                // ReSharper disable once PossibleNullReferenceException
                alert = (Alert)tupleType.GetProperty(nameof(Tuple<string,Alert>.Item2)).GetValue(tuple);
                alert.StatusCode = 404; // https://github.com/mvbalaw/mvba-suit/issues/868
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidNonNegativeDollarAmount(string input, string propertyName, [CanBeNull] out Alert alert)
        {
            var amount = input.TryGetDollarAmount();
            if (amount is null)
            {
                alert = Alert.Failure("Invalid "+propertyName+" '" + input+"'");
                return false;
            }
            if (amount < 0)
            {
                alert = Alert.Failure(propertyName+" cannot be negative.");
                return false;
            }

            alert = null;
            return true;
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidYear(string input, string propertyName, [CanBeNull] out Alert alert)
        {
            return input.IsValidYear(propertyName, out alert);
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidTime(string input, string propertyName, [CanBeNull] out Alert alert)
        {
            return input.IsValidTime(propertyName, out alert);
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidMonth(string input, string propertyName, [CanBeNull] out Alert alert)
        {
            return input.IsValidMonth(propertyName, out alert);
        }

        [ContractAnnotation("=> true, alert:null; => false, alert:notnull")]
        private static bool IsValidNamedConstantKey(string input, string namedConstantAssemblyQualifiedName, string fieldDescription, [CanBeNull] out Alert alert)
        {
            var type = Type.GetType(namedConstantAssemblyQualifiedName);
            if (type is null)
            {
                throw new ArgumentException($"Type '{namedConstantAssemblyQualifiedName}' not found.");
            }

            var namedConstant = typeof(NamedConstant<>).MakeGenericType(type);

            var ncGetForMethod = namedConstant.GetMethod(nameof(Capacity.GetFor), BindingFlags.Public | BindingFlags.Static);

            alert = null;
            // ReSharper disable once PossibleNullReferenceException
            if (!(ncGetForMethod.Invoke(null, new object[] { input }) is null))
            {
                return true;
            }

            var alertGetIdMethod = typeof(Alert).GetMethod(nameof(Alert.GetIdInvalidForEnumAlert), BindingFlags.Public | BindingFlags.Static);
            // ReSharper disable once PossibleNullReferenceException
            var genericMethod = alertGetIdMethod.MakeGenericMethod(type);
            alert = (Alert)genericMethod.Invoke(null, new object[] { input, fieldDescription });
            return false;
        }
    }
}