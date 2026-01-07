using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseDetailsModel : RequestHandler<ConvertToSuitCaseDetailsModel.Request, SuitCaseDetailsModel>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseDetailsModel(
            IMediator mediator,
            IRepository repository,
            ISystemService systemService)
        {
            _mediator = mediator;
            _repository = repository;
            _systemService = systemService;
        }

        private SuitCaseDetailsModel Convert(Case source)
        {
            var model = new SuitCaseDetailsModel
            {
                Id = source.Id.ToString(),
                CaseTitle = string.IsNullOrEmpty(source.CauseNumber) ? "Case" : "Suit",
                ControlNumber = source.ControlNumber,
                CauseNumber = source.CauseNumber,
                FileDate = source.FileDate,
                EntityType = source.SuitType == SuitType.TaxWarrant ? DocumentSelectionType.TaxWarrant.Key : DocumentSelectionType.Case.Key,
                SigningAttorney = source.SigningAttorneyDisplay,
                SecondaryAttorney = source.SecondaryAttorneyDisplay,
                LegalAssistant = _mediator.Send(new TryResolveLegalAssistantAlias.Request(source.LegalAssistant)).Result?.Name,
                Styling = source.Styling,
                FilingCourtDetails = source.FilingCourtDetails,
                JudgmentDate = source.JudgmentDate,
                LatestInterventionAmendFileDate = source.LatestInterventionAmendFileDate,
                LatestPetitionAmendFileDate = source.LatestPetitionAmendFileDate,
                IsDeactivated = source.Inactive,
                CaseAlert = _mediator.Send(new FormatCaseAlert.Request(source)).Result,
                SuitTypeDescription = source.SuitType is null ? "" : source.SuitType.DisplayDescription,
                CanMergeTracts = source.Id > 0 && source.ActiveTracts.SelectMany(x => x.TractPropertyAccounts).Count() > 1,
                CanUpdateTaxes = source.ActiveTracts.SelectMany(x => x.TractPropertyAccounts).Any(),
                CanBeDeleted = _mediator.Send(new GetSuitCaseCanBeDeleted.Request(source)).Result,
                CanBeDeactivated = _mediator.Send(new GetCaseCanBeDeactivated.Request(source)).Result,
                HasFilingCounty = !(source.FilingCounty is null),
                CanAddAnswer = source.ActiveDefendants.Any(),
                HasPotentialCoPlaintiffs = _mediator.Send(new GetAllCoPlaintiffsForTheCountiesInTheCase.Request(source)).Result.Any(),
                HasCoPlaintiffs = source.CoPlaintiffs.Any(),
                CanAddTracts = !source.JudgmentDate.HasValue,
                ShouldUpdateTaxes = source.TaxesLastChecked is null || (DateTime.Now - source.TaxesLastChecked.Value).TotalDays > 90,
                ShouldSearchBankruptcies = source.BankruptciesLastChecked is null || (DateTime.Now - source.BankruptciesLastChecked.Value).TotalDays > 30,
                DefendantSearchTerms = _mediator.Send(new GetDefendantSearchTerms.Request(source)).Result,
                HasBankruptcies = source.HasBankruptcies,
                IsEFilingLinkEnabled = source.FilingCounty?.EFilingLinkEnabled ?? false,
                CanEFile = _mediator.Send(new GetSystemSettings.Request()).Result.EFilingIsEnabled,
                DeactivateCase = new DeactivateSuitCaseModel
                {
                    EventDate = _systemService.CurrentDateTime,
                    CaseId = source.Id,
                    SendLastAction = true
                },
                DeleteCase = new DeleteCaseModel
                {
                    Id = source.Id,
                    SendLastAction = true
                },
                ShowCoPlaintiffs = source.CoPlaintiffs.Any() || _repository.GetAll(new GetCommonCoPlaintiffByStatus(false)).Any(x => x.Counties.Contains(source.FilingCounty))
            };

            var currentDate = _mediator.CurrentDate();
            var currentMonth = currentDate.Month;
            model.TaxCalculationMonth = _mediator.Send(new GetMonthsDropDownList.Request(currentMonth)).Result;
            model.TaxCalculationYear = currentDate.Year;

            var request = new CalculateSuitCaseTotalTaxAngular.Request
            {
                Id = source.Id.ToString(),
                TaxCalculationMonth = currentMonth.ToString(),
                TaxCalculationYear = model.TaxCalculationYear.ToString()
            };
            model.TotalTaxDue = _mediator.Send(request).Result.TotalTax;
            model.HasJudgment = source.HasJudgment;

            if (source.ActiveTracts.Any())
            {
                var activeTractPropertyAccounts = source.ActiveTracts.SelectMany(y => y.TractPropertyAccounts).Where(y => !y.Inactive).ToList();
                var tractTaxRecords = activeTractPropertyAccounts.SelectMany(y => y.TractTaxRecords).ToList();
                model.TotalBaseTax = tractTaxRecords.Sum(y => y.BaseTax).FormatAsDollarValue();
                model.YearsDue = tractTaxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText();

                var judgmentTaxRecords = activeTractPropertyAccounts.SelectMany(x => x.JudgmentTaxRecords).ToList();
                model.JudgmentTotalBaseTax = judgmentTaxRecords.Sum(x => x.BaseTax).FormatAsDollarValue();
                model.JudgmentTotalTaxDue = judgmentTaxRecords.Sum(x => x.TotalDue).FormatAsDollarValue();
                model.JudgmentYearsDue = judgmentTaxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText();

                var dataloadAmountsAndYearsDue = GetCombinedDataloadAmountsAndYearsDue(activeTractPropertyAccounts);
                model.DataloadTotalBaseTax = dataloadAmountsAndYearsDue.BaseTaxStr;
                model.DataloadTotalTaxDue = dataloadAmountsAndYearsDue.TotalDueStr;
                model.DataloadYearsDue = dataloadAmountsAndYearsDue.YearsDueStr;
            }
            else
            {
                model.TotalBaseTax = "";
                model.YearsDue = "";

                model.JudgmentTotalBaseTax = "";
                model.JudgmentTotalTaxDue = "";
                model.JudgmentYearsDue = "";

                model.DataloadTotalBaseTax = "";
                model.DataloadTotalTaxDue = "";
                model.DataloadYearsDue = "";
            }

            model.HasFiles = GetHasUploadedFiles(source) || GetHasEFileDocuments(source);

            var sale = TryGetMostRecentSale(source);
            if (!(sale is null))
            {
                model.Sale = new KeyValue(sale.Id, $"Tax Sale: {sale.SaleDate.DisplayAs_09_23_1976()}");
            }

            var setting = TryGetMostRecentNonWithdrawnSetting(source);
            if (!(setting is null))
            {
                model.Setting = new KeyValue(setting.Id, $"Setting: {setting.SettingSummary}");
            }
            model.HasSettingOrSale = !(sale is null) || !(setting is null);

            model.BankruptcyCases = source.Bankruptcies
                .Select(x =>
                {
                    var value = x.CaseNumber;
                    var debtor = x.Debtors.FirstOrDefault()?.Name;
                    if (!string.IsNullOrEmpty(debtor))
                    {
                        value = $"{x.CaseNumber}: {debtor}";
                    }

                    return new KeyValue(x.Id, value);
                })
                .ToList();

            var lastCaseEvent = source.LastCaseEvent;
            var caseStatus = lastCaseEvent is null ? "" : $"{lastCaseEvent.Event.GetCaseEventDescription()} ({lastCaseEvent.EventDate.DisplayAs_09_23_1976()})";
            model.CaseStatus = caseStatus;

            if (source.TaxesLastChecked.HasValue)
            {
                model.TaxesLastChecked.Message = $"Taxes last checked: {source.TaxesLastChecked.DisplayAs_09_23_1976()}";
                model.TaxesLastChecked.MessageType = (DateTime.Now - source.TaxesLastChecked.Value).TotalDays > 90 && !source.Inactive ? Alert.ErrorAlertType : Alert.SuccessAlertType;
            }
            else
            {
                model.TaxesLastChecked.Message = "Taxes have never been checked";
                model.TaxesLastChecked.MessageType = !source.Inactive ? Alert.ErrorAlertType : Alert.SuccessAlertType;
            }

            model.BankruptciesLastChecked = GetBankruptciesLastCheckedValue(source);

            var workingSets = GetWorkingSetListItemModels(source);

            if (workingSets.Any())
            {
                model.WorkingSet = new CaseWorkingSetsModel
                {
                    Default = workingSets.FirstOrDefault(x => x.Current) ?? workingSets.First(),
                    Items = workingSets.Where(x => !x.Current).ToList(),
                    HasAnyWorkingSets = true
                };
                model.WorkingSet.HasOtherWorkingSets = model.WorkingSet.Items.Any();
            }

            model.ActiveDefendants = ConvertDefendants(source.ActiveDefendants);
            model.InactiveDefendants = ConvertDefendants(source.InactiveDefendants);
            model.Plaintiffs = ConvertParties(source.Parties, SuitCaseEntityType.Plaintiff, source.HasJudgment);
            model.Intervenors = ConvertParties(source.Parties, SuitCaseEntityType.Intervenor, source.HasJudgment);
            model.CoPlaintiffs = ConvertCoPlaintiffs(source.Parties);
            model.ActiveTracts = ConvertTracts(source.ActiveTracts, true, source.HasJudgment);
            model.TractOrder = _mediator.Send(new GetEntitySortOrder.Request(nameof(Tract))).Result;
            model.InactiveTracts = ConvertTracts(source.InactiveTracts, false, source.HasJudgment);
            model.CaseFees = ConvertCaseFees(source.CaseFees);
            return model;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private List<WorkingSetListItemModel> GetWorkingSetListItemModels(Case source)
        {
            var user = _mediator.CurrentUser();
            var myWorkingSets = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber(user).ToList();
            var workingSets = new List<WorkingSetListItemModel>();

            foreach (var workingSet in myWorkingSets)
            {
                var workingSetContainer = workingSet.WorkingSetType.GetWorkingSetContainer(_mediator, workingSet.ReferenceId);
                if (workingSetContainer is null)
                {
                    continue;
                }

                var workingSetListItemModel = new WorkingSetListItemModel
                {
                    Id = workingSet.Id,
                    DisplayName = workingSet.DisplayName,
                    Current = workingSet.IsCurrent
                };
                if (workingSetContainer.GetOrderedCases().Select(x => x.Id).Contains(source.Id))
                {
                    workingSetListItemModel.IsCaseInWorkingSet = true;
                }

                workingSets.Add(workingSetListItemModel);
            }

            return workingSets;
        }

        [CanBeNull]
        private static Setting TryGetMostRecentNonWithdrawnSetting(Case source)
        {
            if (source.Inactive)
            {
                return null;
            }
            if (source.HasJudgment)
            {
                return null;
            }

            var nonWithdrawn = source.SettingCases.Where(x => !x.Withdrawn).OrderByDescending(x => x.Setting.CreateDate).FirstOrDefault();
            return nonWithdrawn?.Setting;
        }

        [CanBeNull]
        private static Sale TryGetMostRecentSale(Case source)
        {
            return source.Tracts
                .SelectMany(tract => tract.SaleTracts)
                .Where(saleTract => saleTract.Status != TractSaleStatus.Withdrawn)
                .OrderByDescending(saleTract => saleTract.Sale.SaleDate)
                .FirstOrDefault()?.Sale;
        }

        private bool GetHasUploadedFiles(Case source)
        {
            return _mediator.Send(new GetUploadedFileDetails.Request(FileUploadCaseType.SuitCase, source.DateCreated, source.ControlNumber, source.Id)).Result.Any();
        }

        private static bool GetHasEFileDocuments(Case source)
        {
            return source.EFileTexasCaseFilingEnvelopes.SelectMany(x => x.EFileTexasDocumentFilings).Select(x => x.EFileTexasDocuments).Any();
        }

        private DataloadAmountsAndYearsDue GetCombinedDataloadAmountsAndYearsDue(IEnumerable<TractPropertyAccount> activeTractPropertyAccounts)
        {
            var usableEnterprisePropertyAccountIds = activeTractPropertyAccounts.Select(x => x.EnterprisePropertyAccountId).Where(x => !string.IsNullOrEmpty(x)).ToList();
            var result = new DataloadAmountsAndYearsDue();
            if (!usableEnterprisePropertyAccountIds.Any())
            {
                return result;
            }

            var infos = usableEnterprisePropertyAccountIds.Select(x => _mediator.Send(new GetDataloadAmountsAndYearsDueForEnterprisePropertyAccount.Request(x)).Result).ToList();
            result.BaseTax = infos.Sum(x => x.BaseTax);
            result.TotalDue = infos.Sum(x => x.TotalDue);
            result.YearsDue = infos.SelectMany(x => x.YearsDue).Distinct().ToList();
            return result;
        }

        private List<TractDetailModel> ConvertTracts(IEnumerable<Tract> tracts, bool includeAmountsDue, bool hasJudgment)
        {
            return tracts
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x =>
                {
                    var otherAmounts = x.TractCoPlaintiffs
                        .SelectMany(y => y.TractCoPlaintiffAmounts)
                        .Sum(y => y.CurrentTotalDue);
                    var saleSummary = _mediator.Send(new GetSaleSummary.Request(x.SaleTracts.OrderByDescending(y => y.Sale.SaleDate)
                        .FirstOrDefault(y => y.Status == TractSaleStatus.SalePending || y.Status == TractSaleStatus.Sold || y.Status == TractSaleStatus.BidInTrust))).Result;
                    var model = new TractDetailModel
                    {
                        Id = x.Id,
                        Disabled = x.Inactive,
                        AssessedName = x.AssessedName,
                        AccountNumber = x.AccountNumber,
                        LegalDescription = x.LegalDescription,
                        HasNoDefendantsMessage = x.Defendants.Any() ? "" : "This tract has no associated defendants",
                        ReSale = _mediator.Send(new DisplayTractIsReSale.Request(x, null)).Result,
                        OtherAmounts = otherAmounts > 0 ? $"Other Amount: {otherAmounts.FormatAsDollarValue()}" : "",
                        AmountsDue = new List<LabelValueAngularModel>(),
                        SitusAddress = x.SitusAddress is null ? "" : x.SitusAddress.FormatUsingCommaSeparator(),
                        SaleSummary = saleSummary,
                        DisplayOrderNumber = x.DisplayOrderNumber,
                        YearsDue = _mediator.Send(new GetTractYearsDue.Request(x)).Result
                    };
                    if (includeAmountsDue)
                    {
                        model.AmountsDue.Add(GetTractAmounts(x));

                        if (hasJudgment)
                        {
                            var tractJudgmentAmounts = GetTractJudgmentAmounts(x);
                            if (!(tractJudgmentAmounts is null))
                            {
                                model.AmountsDue.Add(tractJudgmentAmounts);
                            }
                        }

                        model.AmountsDue.Add(GetTractDataloadAmounts(x));
                    }

                    return model;
                })
                .ToList();
        }

        [NotNull]
        private static LabelValueAngularModel GetTractAmounts(Tract tract)
        {
            var tractPropertyAccounts = TractPropertyAccountFilter.Active.GetFrom(tract).ToList();
            var tractTaxRecords = tractPropertyAccounts.SelectMany(y => y.TractTaxRecords).ToList();
            var baseTax = tractTaxRecords.Sum(y => y.BaseTax);
            var totalDue = tractPropertyAccounts.Sum(y => y.CurrentTotalDue);
            var result = new LabelValueAngularModel
            {
                Label = "Case:",
                BaseTax = baseTax.FormatAsDollarValue(),
                TotalDue = totalDue.FormatAsDollarValue(),
                YearsDue = tractTaxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText(),
                IsAmountDue = true
            };
            return result;
        }

        [CanBeNull]
        private static LabelValueAngularModel GetTractJudgmentAmounts(Tract tract)
        {
            var judgmentTaxRecords = TractPropertyAccountFilter.Active.GetFrom(tract)
                .SelectMany(y => y.JudgmentTaxRecords)
                .ToList();
            if (!judgmentTaxRecords.Any())
            {
                return null;
            }

            var baseTax = judgmentTaxRecords.Sum(y => y.BaseTax);
            var totalDue = judgmentTaxRecords.Sum(y => y.TotalDue);
            var result = new LabelValueAngularModel
            {
                Label = "Judgment:",
                BaseTax = baseTax.FormatAsDollarValue(),
                TotalDue = totalDue.FormatAsDollarValue(),
                YearsDue = judgmentTaxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText(),
                IsAmountDue = true
            };
            return result;
        }

        [NotNull]
        private LabelValueAngularModel GetTractDataloadAmounts(Tract tract)
        {
            var tractPropertyAccounts = TractPropertyAccountFilter.Active.GetFrom(tract).ToList();
            var dataloadAmountsAndYearsDue = GetCombinedDataloadAmountsAndYearsDue(tractPropertyAccounts);

            var result = new LabelValueAngularModel
            {
                Label = "Dataload:",
                BaseTax = dataloadAmountsAndYearsDue.BaseTaxStr,
                TotalDue = dataloadAmountsAndYearsDue.TotalDueStr,
                YearsDue = dataloadAmountsAndYearsDue.YearsDueStr,
                IsAmountDue = true
            };
            return result;
        }

        private static List<CaseEntityModel> ConvertCaseFees(IEnumerable<CaseFee> caseFees)
        {
            return caseFees
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x =>
                {
                    var model = new CaseEntityModel
                    {
                        Id = x.Id,
                        Descriptions = new List<LabelValueAngularModel>
                        {
                            new LabelValueAngularModel
                            {
                                Value = x.Description ?? x.Type.Description
                            },
                            new LabelValueAngularModel
                            {
                                Value = $"{x.Amount.FormatAsDollarValue()} {(x.Paid ? "(Paid)" : "")}"
                            }
                        }
                    };
                    return model;
                })
                .ToList();
        }

        private List<CaseEntityModel> ConvertParties(IEnumerable<Party> parties, SuitCaseEntityType caseEntityType, bool hasJudgment)
        {
            return parties
                .Where(x => x.PartyType == caseEntityType)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x =>
                {
                    var collectingFor = _mediator.Send(new BuildCollectingForDescriptionForWeb.Request(x)).Result;
                    var name = collectingFor.Name;
                    if (x.ClientType == ClientType.NonMvbaClient)
                    {
                        var model = new CaseEntityModel
                        {
                            Id = x.Id,
                            Descriptions = new List<LabelValueAngularModel>
                            {
                                new LabelValueAngularModel
                                {
                                    Value = $"{name} (Non-Client)"
                                }
                            }
                        };
                        if (!(x.ExternalAttorney is null) && !string.IsNullOrEmpty(x.ExternalAttorney.Name))
                        {
                            model.Descriptions.Add(new LabelValueAngularModel
                            {
                                Label = "Represented by",
                                Value = x.ExternalAttorney.Name
                            });
                        }

                        if (x.InterventionWasFiled)
                        {
                            model.Descriptions.Add(new LabelValueAngularModel
                            {
                                Value = "Intervention Filed",
                                IsParagraph = true // adds space after this pp
                            });
                        }

                        var totalDue = x.Case.ActiveTracts.SelectMany(y => y.NonMvbaClients).Where(y => y.Party == x).Sum(y => y.TotalDue);
                        if (totalDue > 0)
                        {
                            model.Descriptions.Add(new LabelValueAngularModel
                            {
                                Label = "Amount Due",
                                Value = totalDue.FormatAsDollarValue()
                            });
                        }

                        return model;
                    }
                    else
                    {
                        var model = new CaseEntityModel
                        {
                            Id = x.Id,
                            Descriptions = new List<LabelValueAngularModel>
                            {
                                new LabelValueAngularModel
                                {
                                    Value = name
                                },
                                new LabelValueAngularModel
                                {
                                    Value = collectingFor.ClientSubjurisdiction,
                                    IsParagraph = true
                                }
                            }
                        };

                        if (x.InterventionWasFiled)
                        {
                            model.Descriptions.Add(new LabelValueAngularModel
                            {
                                Value = "Intervention Filed",
                                IsParagraph = true // adds space after this pp
                            });
                        }

                        model.Descriptions.AddRange(GetPartyAmountsDue(x));
                        if (hasJudgment)
                        {
                            model.Descriptions.AddRange(GetPartyJudgmentAmountsDue(x));
                        }

                        model.Descriptions.AddRange(GetPartyDataloadAmountsDue(x));
                        return model;
                    }
                })
                .ToList();
        }

        private static List<CaseEntityModel> ConvertCoPlaintiffs(IEnumerable<Party> parties)
        {
            return parties
                .Where(x => x.PartyType == SuitCaseEntityType.CoPlaintiff)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x =>
                {
                    var model = new CaseEntityModel
                    {
                        Id = x.Id,
                        Descriptions = new List<LabelValueAngularModel>
                        {
                            new LabelValueAngularModel
                            {
                                Value = x.Name
                            }
                        }
                    };
                    model.Descriptions.AddRange(GetCoPlaintiffAmountsDue(x));
                    return model;
                })
                .ToList();
        }

        private List<DefendantDetailModel> ConvertDefendants(IEnumerable<Defendant> defendants)
        {
            return defendants
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x =>
                {
                    var model = new DefendantDetailModel
                    {
                        Id = x.Id,
                        Disabled = x.Inactive,
                        Name = x.GetDescriptionWithCapacity().ToString(),
                        ServiceAddress = _mediator.Send(new GetDefendantServiceAddress.Request(x)).Result?.FormatUsingCommaSeparator() ?? "",
                        Phone = !(x.Phone is null) && !string.IsNullOrEmpty(x.Phone.Number) ? x.Phone.ToString() : null,
                        ServiceEmail = x.ServiceEmail,
                        LastCitation = _mediator.Send(new GetSuitCaseDefendantLastCitationInfo.Request(x)).Result,
                        LastAnswer = _mediator.Send(new GetLastAnswer.Request(x)).Result,
                        DisplayOrderNumber = x.DisplayOrderNumber,
                        AssociatedTracts = x.GetLinkedTracts().Select(y => y.DisplayOrderNumber).ToList().GroupNumbersAsText(),
                        HasNoTractsMessage = x.GetLinkedTracts().Any() ? "" : "This defendant has no associated tracts",
                    };
                    var lastCitation = _mediator.Send(new GetSuitCaseDefendantLastCitation.Request(x)).Result;
                    model.CitationComments = lastCitation?.Comments;
                    if (!(x.ServicePartyType is null))
                    {
                        if (!string.IsNullOrEmpty(x.ServiceParty))
                        {
                            model.ServiceParty = x.ServiceParty + (x.ServicePartyType == ServicePartyType.None ? "" : $", {x.ServicePartyType.Description}");
                        }
                    }

                    return model;
                })
                .ToList();
        }

        private static IEnumerable<LabelValueAngularModel> GetCoPlaintiffAmountsDue(Party party)
        {
            var coPlaintiffAmounts = party.Case.ActiveTracts
                .SelectMany(x => x.TractCoPlaintiffs)
                .Where(x => x.CommonCoPlaintiff == party.CoPlaintiff)
                .SelectMany(x => x.TractCoPlaintiffAmounts)
                .ToList();
            var baseTax = coPlaintiffAmounts.Sum(x => x.BaseAmount);
            if (baseTax == 0)
            {
                return new List<LabelValueAngularModel>();
            }

            var totalDue = coPlaintiffAmounts.Sum(x => x.CurrentTotalDue);
            var result = new List<LabelValueAngularModel>
            {
                new LabelValueAngularModel
                {
                    Label = null,
                    BaseTax = baseTax.FormatAsDollarValue(),
                    TotalDue = totalDue.FormatAsDollarValue(),
                    YearsDue = coPlaintiffAmounts.Select(x => x.Year).ToArray().GroupNumbersAsText(),
                    IsAmountDue = true
                }
            };
            return result;
        }

        private IEnumerable<LabelValueAngularModel> GetPartyAmountsDue(Party party)
        {
            var tractTaxRecords = party.Case.ActiveTracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .SelectMany(x => x.TractTaxRecords)
                .Where(x => _mediator.Send(new GetCollectingForDescriptionIsMatch.Request(party, x)).Result)
                .ToList();
            var baseTax = tractTaxRecords.Sum(x => x.BaseTax);
            var totalDue = tractTaxRecords.Sum(x => x.CalculatedAmounts.CurrentMonth.TotalDue);

            var result = new List<LabelValueAngularModel>
            {
                new LabelValueAngularModel
                {
                    Label = "Case:",
                    BaseTax = baseTax.FormatAsDollarValue(),
                    TotalDue = totalDue.FormatAsDollarValue(),
                    YearsDue = tractTaxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText(),
                    IsAmountDue = true
                }
            };
            return result;
        }

        private IEnumerable<LabelValueAngularModel> GetPartyJudgmentAmountsDue(Party party)
        {
            var tractTaxRecords = party.Case.ActiveTracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .SelectMany(x => x.JudgmentTaxRecords)
                .Where(x => _mediator.Send(new GetCollectingForDescriptionIsMatch.Request(party, x)).Result)
                .ToList();
            var baseTax = tractTaxRecords.Sum(x => x.BaseTax);
            if (baseTax == 0)
            {
                return new List<LabelValueAngularModel>();
            }

            var totalDue = tractTaxRecords.Sum(x => x.TotalDue);
            var result = new List<LabelValueAngularModel>
            {
                new LabelValueAngularModel
                {
                    Label = "Judgment:",
                    BaseTax = baseTax.FormatAsDollarValue(),
                    TotalDue = totalDue.FormatAsDollarValue(),
                    YearsDue = tractTaxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText(),
                    IsAmountDue = true
                }
            };
            return result;
        }

        private IEnumerable<LabelValueAngularModel> GetPartyDataloadAmountsDue(Party party)
        {
            var tractPropertyAccounts = party.Case.ActiveTracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .ToList();
            var partyTractPropertyAccounts = tractPropertyAccounts
                .Where(x => x.TractTaxRecords.Any(y => _mediator.Send(new GetCollectingForDescriptionIsMatch.Request(party, y)).Result))
                .ToList();
            var dataloadTotalsAndYearsDue = GetCombinedDataloadAmountsAndYearsDue(partyTractPropertyAccounts);

            var result = new List<LabelValueAngularModel>
            {
                new LabelValueAngularModel
                {
                    Label = "Dataload:",
                    BaseTax = dataloadTotalsAndYearsDue.BaseTaxStr,
                    TotalDue = dataloadTotalsAndYearsDue.TotalDueStr,
                    YearsDue = dataloadTotalsAndYearsDue.YearsDueStr,
                    IsAmountDue = true
                }
            };
            return result;
        }

        public static AlertMessage GetBankruptciesLastCheckedValue(Case @case)
        {
            if (!@case.BankruptciesLastChecked.HasValue)
            {
                if (!@case.Bankruptcies.Any())
                {
                    return new AlertMessage
                    {
                        MessageType = @case.Inactive ? Alert.SuccessAlertType : Alert.ErrorAlertType,
                        Message = "Bankruptcies have never been checked"
                    };
                }

                return new AlertMessage
                {
                    MessageType = @case.Inactive ? Alert.SuccessAlertType : Alert.ErrorAlertType,
                    Message = "Bankruptcies last checked more than 30 days ago"
                };
            }

            if ((DateTime.Now - @case.BankruptciesLastChecked.Value).TotalDays > 30)
            {
                return new AlertMessage
                {
                    MessageType = @case.Inactive ? Alert.SuccessAlertType : Alert.ErrorAlertType,
                    Message = $"Bankruptcies last checked: {@case.BankruptciesLastChecked.DisplayAs_09_23_1976()}"
                };
            }

            return new AlertMessage
            {
                MessageType = Alert.SuccessAlertType,
                Message = $"Bankruptcies last checked: {@case.BankruptciesLastChecked.DisplayAs_09_23_1976()}"
            };
        }

        protected override SuitCaseDetailsModel Handle(Request request)
        {
            return Convert(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseDetailsModel>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}