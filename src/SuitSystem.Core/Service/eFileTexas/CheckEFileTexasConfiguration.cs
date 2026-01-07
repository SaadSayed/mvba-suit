using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class CheckEFileTexasConfiguration : RequestHandler<CheckEFileTexasConfiguration.Request, Tuple<List<KeyValuePair<string, string>>, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CheckEFileTexasConfiguration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<List<KeyValuePair<string, string>>, Notification> CheckConfiguration(IList<EFileTexasConfiguration> eFileTexasConfigurations, IList<EFileTexasPartyTypeConfiguration> eFileTexasPartyTypeConfigurations, IList<EFileTexasFilingCodeConfiguration> eFileTexasFilingCodeConfigurations, EFileTexasFilingType filingType, County county)
        {
            var courtConfiguration = eFileTexasConfigurations.FirstOrDefault(x => x.ConfigurationType == EFileTexasConfigurationType.Court && x.FilingType == filingType && x.County == county);
            var differences = new List<KeyValuePair<string, string>>();

            if (!(courtConfiguration is null))
            {
                CheckCourtConfiguration(eFileTexasConfigurations, eFileTexasPartyTypeConfigurations, eFileTexasFilingCodeConfigurations, filingType, county, courtConfiguration, differences);
            }

            if (differences.Any())
            {
                return new Tuple<List<KeyValuePair<string, string>>, Notification>(differences, Notification.ErrorFor("The codes have been changed by eFileTexas. The configurations below {0} are invalid and will be removed.", differences.Select(x => x.Key).Distinct().Join(", ")));
            }

            return new Tuple<List<KeyValuePair<string, string>>, Notification>(null, Notification.Empty);
        }

        private void CheckCourtConfiguration(IList<EFileTexasConfiguration> eFileTexasConfigurations, IList<EFileTexasPartyTypeConfiguration> eFileTexasPartyTypeConfigurations, IList<EFileTexasFilingCodeConfiguration> eFileTexasFilingCodeConfigurations, EFileTexasFilingType filingType, County county, EFileTexasConfiguration courtConfiguration, List<KeyValuePair<string, string>> differences)
        {
            var difference = GetDifference(courtConfiguration, _mediator.Send(new GetEFileTexasCourtList.Request(filingType)).Result);
            if (!(difference is null))
            {
                differences.Add(difference.Value);
            }
            else
            {
                CheckFilerTypeConfiguration(eFileTexasConfigurations, eFileTexasPartyTypeConfigurations, eFileTexasFilingCodeConfigurations, filingType, county, courtConfiguration, differences);
            }
        }

        private void CheckFilerTypeConfiguration(IList<EFileTexasConfiguration> eFileTexasConfigurations, IList<EFileTexasPartyTypeConfiguration> eFileTexasPartyTypeConfigurations, IList<EFileTexasFilingCodeConfiguration> eFileTexasFilingCodeConfigurations, EFileTexasFilingType filingType, County county, EFileTexasConfiguration courtConfiguration, List<KeyValuePair<string, string>> differences)
        {
            var filerTypeConfiguration = eFileTexasConfigurations.FirstOrDefault(x => x.ConfigurationType == EFileTexasConfigurationType.FilerType && x.FilingType == filingType && x.County == county);
            if (!(filerTypeConfiguration is null))
            {
                var difference = GetDifference(filerTypeConfiguration, _mediator.Send(new GetEFileTexasFilerTypeCodes.Request(courtConfiguration.Code)).Result);
                if (!(difference is null))
                {
                    differences.Add(difference.Value);
                }
                else
                {
                    CheckCaseCategoryConfiguration(eFileTexasConfigurations, eFileTexasPartyTypeConfigurations, eFileTexasFilingCodeConfigurations, filingType, county, courtConfiguration, differences);
                }
            }
        }

        private void CheckCaseCategoryConfiguration(IList<EFileTexasConfiguration> eFileTexasConfigurations, IList<EFileTexasPartyTypeConfiguration> eFileTexasPartyTypeConfigurations, IList<EFileTexasFilingCodeConfiguration> eFileTexasFilingCodeConfigurations, EFileTexasFilingType filingType, County county, EFileTexasConfiguration courtConfiguration, List<KeyValuePair<string, string>> differences)
        {
            var caseCategoryConfiguration = eFileTexasConfigurations.FirstOrDefault(x => x.ConfigurationType == EFileTexasConfigurationType.CaseCategory && x.FilingType == filingType && x.County == county);
            if (!(caseCategoryConfiguration is null))
            {
                var difference = GetDifference(caseCategoryConfiguration, _mediator.Send(new GetEFileTexasCaseCategories.Request(courtConfiguration.Code)).Result);
                if (!(difference is null))
                {
                    differences.Add(difference.Value);
                }
                else
                {
                    CheckSuitTypeConfiguration(eFileTexasConfigurations, eFileTexasPartyTypeConfigurations, eFileTexasFilingCodeConfigurations, filingType, county, courtConfiguration, differences, caseCategoryConfiguration);

                    CheckTaxWarrantTypeConfiguration(eFileTexasPartyTypeConfigurations, eFileTexasFilingCodeConfigurations, filingType, county, courtConfiguration, differences, caseCategoryConfiguration, eFileTexasConfigurations);
                }
            }
        }

        private void CheckTaxWarrantTypeConfiguration(IEnumerable<EFileTexasPartyTypeConfiguration> eFileTexasPartyTypeConfigurations, IEnumerable<EFileTexasFilingCodeConfiguration> eFileTexasFilingCodeConfigurations, EFileTexasFilingType filingType, County county, EFileTexasConfiguration courtConfiguration, List<KeyValuePair<string, string>> differences, EFileTexasConfiguration caseCategoryConfiguration, IEnumerable<EFileTexasConfiguration> eFileTexasConfigurations)
        {
            var taxWarrantCaseTypeConfiguration = eFileTexasConfigurations.FirstOrDefault(x => x.ConfigurationType == EFileTexasConfigurationType.TaxWarrantCaseType && x.FilingType == filingType && x.County == county);
            if (!(taxWarrantCaseTypeConfiguration is null))
            {
                var difference = GetDifference(taxWarrantCaseTypeConfiguration, _mediator.Send(new GetEFileTexasCaseTypes.Request(courtConfiguration.Code, caseCategoryConfiguration.Code, true)).Result);
                if (!(difference is null))
                {
                    differences.Add(difference.Value);
                }
                else
                {
                    differences.AddRange(GetPartyCodeDifferences(courtConfiguration, taxWarrantCaseTypeConfiguration, eFileTexasPartyTypeConfigurations.Where(x => x.FilingType == filingType && x.County == county)));

                    differences.AddRange(GetFilingCodeDifferences(courtConfiguration, caseCategoryConfiguration, taxWarrantCaseTypeConfiguration, eFileTexasFilingCodeConfigurations.Where(x => x.FilingType == filingType && x.County == county), filingType));
                }
            }
        }

        private void CheckSuitTypeConfiguration(IEnumerable<EFileTexasConfiguration> eFileTexasConfigurations, IEnumerable<EFileTexasPartyTypeConfiguration> eFileTexasPartyTypeConfigurations, IEnumerable<EFileTexasFilingCodeConfiguration> eFileTexasFilingCodeConfigurations, EFileTexasFilingType filingType, County county, EFileTexasConfiguration courtConfiguration, List<KeyValuePair<string, string>> differences, EFileTexasConfiguration caseCategoryConfiguration)
        {
            var suitCaseTypeConfiguration = eFileTexasConfigurations.FirstOrDefault(x => x.ConfigurationType == EFileTexasConfigurationType.SuitCaseType && x.FilingType == filingType && x.County == county);
            if (!(suitCaseTypeConfiguration is null))
            {
                var difference = GetDifference(suitCaseTypeConfiguration, _mediator.Send(new GetEFileTexasCaseTypes.Request(courtConfiguration.Code, caseCategoryConfiguration.Code, true)).Result);
                if (!(difference is null))
                {
                    differences.Add(difference.Value);
                }
                else
                {
                    differences.AddRange(GetPartyCodeDifferences(courtConfiguration, suitCaseTypeConfiguration, eFileTexasPartyTypeConfigurations.Where(x => x.FilingType == filingType && x.County == county)));

                    differences.AddRange(GetFilingCodeDifferences(courtConfiguration, caseCategoryConfiguration, suitCaseTypeConfiguration, eFileTexasFilingCodeConfigurations.Where(x => x.FilingType == filingType && x.County == county), filingType));
                }
            }
        }

        private static bool CompareName(string existing, string expected)
        {
            var existingAlphaNumeric = new string((existing ?? "").Where(char.IsLetterOrDigit).ToArray());
            var expectedAlphaNumeric = new string((expected ?? "").Where(char.IsLetterOrDigit).ToArray());
            return existingAlphaNumeric.Equals(expectedAlphaNumeric, StringComparison.CurrentCultureIgnoreCase);
        }

        private static KeyValuePair<string, string> Difference(string key, string value)
        {
            return new KeyValuePair<string, string>(key, value);
        }

        [CanBeNull]
        private static KeyValuePair<string, string>? GetDifference<T>([CanBeNull] EFileTexasConfiguration eFileTexasConfiguration, Tuple<IList<T>, Notification> notification)
            where T : IEFileTexasCode
        {
            if (eFileTexasConfiguration is null)
            {
                return null;
            }

            if (!notification.Item2.IsValid)
            {
                return new KeyValuePair<string, string>(eFileTexasConfiguration.ConfigurationType.Description, notification.ToString());
            }

            var remote = notification.Item1;
            var sameCode = remote.Where(x => x.Code.Trim() == eFileTexasConfiguration.Code.Trim()).ToList();
            var sameName = remote.Where(x => x.Name.Equals(eFileTexasConfiguration.Name)).ToList();
            if (!sameCode.Any())
            {
                if (sameName.Any())
                {
                    if (sameName.Count == 1)
                    {
                        // code changed, and we can fix it
                        eFileTexasConfiguration.Code = sameName.Single().Code;
                        return null;
                    }

                    return Difference(eFileTexasConfiguration.ConfigurationType.Description, "The code for '" + eFileTexasConfiguration.Name + "' has changed from '" + eFileTexasConfiguration.Code + "' to '" + sameName.Select(x => x.Code).Join("' OR '") + "' - please update the configuration.");
                }

                return null;
            }

            if (string.IsNullOrEmpty(eFileTexasConfiguration.Name))
            {
                if (sameCode.Count == 1)
                {
                    eFileTexasConfiguration.Name = sameCode.Single().Name;
                }

                return null;
            }

            var sameLabel = sameCode.Where(x => CompareName(x.Name, eFileTexasConfiguration.Name)).ToList();
            if (!sameLabel.Any())
            {
                return Difference(eFileTexasConfiguration.ConfigurationType.Description, "Entry '" + eFileTexasConfiguration.Name + "' with code '" + eFileTexasConfiguration.Code + "' is configured but the label has changed from '" + eFileTexasConfiguration.Name + "' to '" + sameCode.Select(x => x.Name).Distinct().Join("', OR '") + "'.");
            }

            return null;
        }

        [CanBeNull]
        private KeyValuePair<string, string>? GetDocumentTypeCodeDifference(EFileTexasConfiguration courtConfiguration, [CanBeNull] EFileTexasFilingCodeConfiguration filingCodeConfiguration)
        {
            if (filingCodeConfiguration is null)
            {
                return null;
            }

            var result = _mediator.Send(new GetEFileTexasDocumentTypes.Request(courtConfiguration.Code, filingCodeConfiguration.Code)).Result;
            if (!result.Item2.IsValid)
            {
                return new KeyValuePair<string, string>(filingCodeConfiguration.Name + " Document Type", result.ToString());
            }

            var sameCode = result.Item1.Where(x => x.Code?.Trim() == filingCodeConfiguration.EFileTexasDocumentTypeCode?.Trim()).ToList();
            var sameName = result.Item1.Where(x => x.Name.Equals(filingCodeConfiguration.Name)).ToList();
            if (!sameCode.Any())
            {
                if (sameName.Any())
                {
                    if (sameName.Count == 1)
                    {
                        // code changed, and we can fix it
                        filingCodeConfiguration.Code = sameName.Single().Code;
                        return null;
                    }

                    return Difference(filingCodeConfiguration.CaseType.Description, "The code for '" + filingCodeConfiguration.Name + "' has changed from '" + filingCodeConfiguration.Code + "' to '" + sameName.Select(x => x.Code).Join("' OR '") + "' - please update the configuration.");
                }

                return null;
            }

            if (string.IsNullOrEmpty(filingCodeConfiguration.EFileTexasDocumentTypeName))
            {
                if (sameCode.Count == 1)
                {
                    filingCodeConfiguration.EFileTexasDocumentTypeName = sameCode.Single().Name;
                }

                return null;
            }

            var sameLabel = sameCode.Where(x => CompareName(x.Name, filingCodeConfiguration.EFileTexasDocumentTypeName)).ToList();
            if (!sameLabel.Any())
            {
                return Difference(filingCodeConfiguration.Name + " Document Type", "Entry '" + filingCodeConfiguration.EFileTexasDocumentTypeName + "' with code '" + filingCodeConfiguration.EFileTexasDocumentTypeCode + "' is configured but the label has changed from '" + filingCodeConfiguration.EFileTexasDocumentTypeName + "' to '" + sameCode.Select(x => x.Name).Distinct().Join("', OR '") + "'.");
            }

            return null;
        }

        private IEnumerable<KeyValuePair<string, string>> GetFilingCodeDifferences(EFileTexasConfiguration courtConfiguration, EFileTexasConfiguration caseCategoryConfiguration, EFileTexasConfiguration caseTypeConfiguration, IEnumerable<EFileTexasFilingCodeConfiguration> eFileTexasFilingCodeConfigurations, EFileTexasFilingType filingType)
        {
            if (!(caseTypeConfiguration is null))
            {
                var result = _mediator.GetFilingCodes(courtConfiguration.Code, caseCategoryConfiguration.Code, caseTypeConfiguration.Code, filingType);
                foreach (var filingCodeConfiguration in eFileTexasFilingCodeConfigurations)
                {
                    if (filingCodeConfiguration is null)
                    {
                        continue;
                    }

                    if (!result.Item2.IsValid)
                    {
                        yield return Difference(filingCodeConfiguration.CaseType.Description + " " + filingCodeConfiguration.LegalDocument.Name, result.ToString());
                        continue;
                    }

                    var sameName = result.Item1
                        .Where(x => CompareName(x.Name, filingCodeConfiguration.Name))
                        .ToList();
                    var sameCode = result.Item1
                        .Where(x => x.Code.Trim() == filingCodeConfiguration.Code.Trim())
                        .ToList();
                    if (!sameCode.Any())
                    {
                        if (sameName.Any())
                        {
                            if (sameName.Count == 1)
                            {
                                // code changed, and we can fix it
                                filingCodeConfiguration.Code = sameName.Single().Code;
                                continue;
                            }

                            yield return Difference("Filing Type " + filingCodeConfiguration.LegalDocument.Name, "'" + filingCodeConfiguration.Name + "' is configured but the code has changed and there are multiple matches. Please update the configuration.");
                        }

                        continue;
                    }

                    var documentTypeDifference = GetDocumentTypeCodeDifference(courtConfiguration, filingCodeConfiguration);
                    if (!(documentTypeDifference is null))
                    {
                        yield return documentTypeDifference.Value;
                    }
                }
            }
        }

        private IEnumerable<KeyValuePair<string, string>> GetPartyCodeDifferences(EFileTexasConfiguration courtConfiguration, EFileTexasConfiguration caseTypeConfiguration, IEnumerable<EFileTexasPartyTypeConfiguration> eFileTexasPartyTypeConfigurations)
        {
            if (!(caseTypeConfiguration is null))
            {
                var result = _mediator.GetPartyTypes(courtConfiguration.Code, caseTypeConfiguration.Code);
                foreach (var partyTypeConfiguration in eFileTexasPartyTypeConfigurations)
                {
                    if (partyTypeConfiguration is null)
                    {
                        continue;
                    }

                    if (!result.Item2.IsValid)
                    {
                        yield return Difference(partyTypeConfiguration.CaseType.Description + " " + partyTypeConfiguration.PartyType.Description, result.ToString());
                        continue;
                    }

                    var simpleEFileTexasCodes = result.Item1;
                    var sameCode = simpleEFileTexasCodes.Where(x => x.Code.Trim() == partyTypeConfiguration.Code.Trim()).ToList();
                    var sameName = simpleEFileTexasCodes.Where(x => x.Name.Equals(partyTypeConfiguration.Name)).ToList();
                    if (!sameCode.Any())
                    {
                        if (sameName.Any())
                        {
                            if (sameName.Count == 1)
                            {
                                // code changed, and we can fix it
                                partyTypeConfiguration.Code = sameName.Single().Code;
                                continue;
                            }

                            yield return Difference(partyTypeConfiguration.CaseType.Description, "The code for '" + partyTypeConfiguration.Name + "' is configured but the code has changed and there are multiple matches. Please update the configuration.");
                        }

                        continue;
                    }

                    if (string.IsNullOrEmpty(partyTypeConfiguration.Name))
                    {
                        if (sameCode.Count == 1)
                        {
                            partyTypeConfiguration.Name = sameCode.Single().Name;
                        }

                        continue;
                    }

                    var sameLabel = sameCode.Where(x => CompareName(x.Name, partyTypeConfiguration.Name)).ToList();
                    if (!sameLabel.Any())
                    {
                        yield return Difference(partyTypeConfiguration.CaseType.Description + " " + partyTypeConfiguration.PartyType.Description, "Entry '" + partyTypeConfiguration.Name + "' with code '" + partyTypeConfiguration.Code + "' is configured but the label has changed from '" + partyTypeConfiguration.Name + "' to '" + sameCode.Select(x => x.Name).Distinct().Join("', OR '") + "'.");
                    }
                }
            }
        }

        protected override Tuple<List<KeyValuePair<string, string>>, Notification> Handle(Request request)
        {
            return CheckConfiguration(request.EFileTexasConfigurations, request.EFileTexasPartyTypeConfigurations, request.EFileTexasFilingCodeConfigurations, request.FilingType, request.County);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<List<KeyValuePair<string, string>>, Notification>>
        {
            public Request([NotNull] IList<EFileTexasConfiguration> eFileTexasConfigurations, [NotNull] IList<EFileTexasPartyTypeConfiguration> eFileTexasPartyTypeConfigurations, [NotNull] IList<EFileTexasFilingCodeConfiguration> eFileTexasFilingCodeConfigurations, [NotNull] EFileTexasFilingType filingType, [NotNull] County county)
            {
                EFileTexasConfigurations = eFileTexasConfigurations;
                EFileTexasPartyTypeConfigurations = eFileTexasPartyTypeConfigurations;
                EFileTexasFilingCodeConfigurations = eFileTexasFilingCodeConfigurations;
                FilingType = filingType;
                County = county;
            }

            public IList<EFileTexasConfiguration> EFileTexasConfigurations { get; }
            public IList<EFileTexasPartyTypeConfiguration> EFileTexasPartyTypeConfigurations { get; }
            public IList<EFileTexasFilingCodeConfiguration> EFileTexasFilingCodeConfigurations { get; }
            public EFileTexasFilingType FilingType { get; }
            public County County { get; }
        }
    }
}