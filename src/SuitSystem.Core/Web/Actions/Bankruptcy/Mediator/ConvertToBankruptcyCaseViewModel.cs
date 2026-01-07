using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyCaseViewModel : RequestHandler<ConvertToBankruptcyCaseViewModel.Request, BankruptcyCaseViewModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyCaseViewModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseViewModel Convert(BankruptcyCase source)
        {
            var model = new BankruptcyCaseViewModel
            {
                Id = source.Id.ToString(),
                CaseNumber = source.CaseNumber,
                Status = source.Status.OrDefault().Description,
                StatusDate = source.StatusDate,
                Court = source.Court.ToNonNull().GetDescription(),
                DateFiled = source.DateFiled,
                SigningAttorney = source.SigningAttorney.Name,
                ChapterType = source.ChapterType.Description,
                Asset = source.AssetType.OrDefault().Description,
                CaseAlert = source.CaseAlert,
                CanMergeTracts = source.Id > 0 && source.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).Count() > 1,
                CanUpdateTaxes = source.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).Any(),
                HasSuits = source.Cases.Any(),
                CanBeDeleted = _mediator.CurrentUserPermissions().IsAdmin,
                ShouldSearchSuits = source.SuitsLastChecked is null || (DateTime.Now - source.SuitsLastChecked.Value).TotalDays > 30,
                EntityType = DocumentSelectionType.BankruptcyCase.Key,
                Judge = source.Judge
            };

            if (source.Claimants.Count(x => !x.Inactive) > 1)
            {
                model.ClaimantJurisdiction = $"{source.Claimants.First(x => !x.Inactive).Jurisdiction.ContractSortName} ...";
            }
            else if (source.Claimants.Count(x => !x.Inactive) == 1)
            {
                model.ClaimantJurisdiction = source.Claimants.First(x => !x.Inactive).Jurisdiction.ContractSortName;
            }

            model.TaxesLastChecked = ConvertToBankruptcyCaseReactModel.GetTaxesLastCheckedValue(source);

            var uploadedFilesCount = source.BankruptcyCaseHistory.Count(x => x.Event == BankruptcyCaseEventType.FileUpload);
            var deletedFilesCount = source.BankruptcyCaseHistory.Count(x => x.Event == BankruptcyCaseEventType.FileDelete);
            model.HasFiles = uploadedFilesCount > deletedFilesCount;

            model.SuitsLastChecked = ConvertToBankruptcyCaseReactModel.GetSuitsLastCheckedValue(source);
            var bankruptcyClaimDetails = _mediator.Send(new GetSumOfAllRecentClaimsForAngular.Request(source.ActiveClaimants.SelectMany(x => x.BankruptcyClaims).ToList())).Result;
            model.TotalAmountClaimed = bankruptcyClaimDetails.ToString();
            model.HasClaimAmount = bankruptcyClaimDetails.HasClaims;

            model.Debtors = ConvertDebtors(source.Debtors);
            model.HasTrustee = source.Trustee is null;
            model.Trustees = ConvertTrustees(source.Trustee);
            model.HasUSTrustee = source.USTrustee is null;
            model.UsTrustees = ConvertTrustees(source.USTrustee);
            model.OtherParticipants = ConvertOtherParticipants(source.OtherParties);
            model.OtherBusinessNames = source.OtherBusinessNames
                .OrderBy(y => y.DisplayOrderNumber)
                .Select(x =>
                {
                    var nameType = x.NameType is null ? "" : x.NameType.Description;
                    return new BankruptcyEntityModel
                    {
                        Name = $"{nameType} {x.Name}"
                    };
                })
                .ToList();
            model.Attorneys = source.Attorneys.OrderBy(y => y.DisplayOrderNumber).Select(x => new BankruptcyEntityModel(x.Id, x.Name)).ToList();
            model.PotentialClaimants = source.PotentialClaimants
                .OrderBy(y => y.DisplayOrderNumber)
                .Select(x =>
                {
                    var entity = new BankruptcyEntityModel(x.Id, x.Name);
                    entity.Descriptions.Add(new LabelValueAngularModel
                    {
                        Value = x.ClientNoticeStatus.Description
                    });
                    return entity;
                })
                .ToList();
            model.ActiveClaimants = ConvertClaimants(source, source.ActiveClaimants);
            model.InactiveClaimants = ConvertClaimants(source, source.InActiveClaimants);
            model.ActiveTracts = ConvertTracts(source.ActiveTracts);
            model.InactiveTracts = ConvertTracts(source.InactiveTracts);
            model.TractOrder = _mediator.Send(new GetEntitySortOrder.Request(nameof(Tract))).Result;
            model.Suits = source.Cases.Select(x => new KeyValue(x.Id, x.GetCaseDetails())).ToList();
            model.DebtorSearchTerms = _mediator.Send(new GetDebtorSearchTerms.Request(source)).Result;
            return model;
        }

        private static string GetLastDateOfClaim(BankruptcyTract bankruptcyTract)
        {
            var claims = bankruptcyTract.BankruptcyPropertyAccounts
                .SelectMany(y => y.BankruptcyClaims)
                .Select(x => x.BankruptcyCaseEvent.CreateDate)
                .OrderByDescending(x => x)
                .ToList();
            if (!claims.Any())
            {
                return "NONE";
            }

            return claims.First().DisplayAs_9_23_1976();
        }

        private static string GetYearsDue(BankruptcyTract bankruptcyTract)
        {
            var bankruptcyTaxRecords = bankruptcyTract.BankruptcyPropertyAccounts.SelectMany(x => x.BankruptcyTaxRecords).Memoize();
            var taxYears = bankruptcyTaxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText();
            if (bankruptcyTaxRecords.Any(x => x.IsEstimate))
            {
                taxYears = $"{taxYears}*";
            }

            return taxYears;
        }

        private string GetTotalTax(BankruptcyTract bankruptcyTract)
        {
            _mediator.Send(new UpdateBankruptcyTaxRecordCurrentTotalDues.Request(bankruptcyTract)).Wait();
            return bankruptcyTract.BankruptcyPropertyAccounts.Sum(x => x.CurrentTotalDue).FormatAsDollarValue();
        }

        private List<BankruptcyTractDetailModel> ConvertTracts(IEnumerable<BankruptcyTract> tracts)
        {
            return tracts
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(GetBankruptcyTractDetailModel)
                .ToList();
        }

        private BankruptcyTractDetailModel GetBankruptcyTractDetailModel(BankruptcyTract x)
        {
            return new BankruptcyTractDetailModel
            {
                Id = x.Id,
                Disabled = x.Inactive,
                AssessedName = x.AssessedName,
                AccountNumber = x.AccountNumber,
                JurisdictionNames = x.BankruptcyPropertyAccounts.Select(y => y.Jurisdiction.ContractSortName).Join("/"),
                BaseTax = x.BankruptcyPropertyAccounts.SelectMany(y => y.BankruptcyTaxRecords).Sum(y => y.BaseTax).FormatAsDollarValue(),
                TotalTax = GetTotalTax(x),
                LegalDescription = x.LegalDescription,
                SitusAddress = x.SitusAddress is null ? "" : x.SitusAddress.FormatUsingCommaSeparator(),
                DisplayOrderNumber = x.DisplayOrderNumber,
                DateOfLastClaim = GetLastDateOfClaim(x),
                YearsDue = GetYearsDue(x)
            };
        }

        private List<BankruptcyEntityModel> ConvertClaimants(BankruptcyCase bankruptcyCase, IEnumerable<Claimant> claimants)
        {
            return claimants.OrderBy(y => y.DisplayOrderNumber)
                .Select(x => ConvertClaimant(bankruptcyCase, x))
                .ToList();
        }

        private BankruptcyEntityModel ConvertClaimant(BankruptcyCase bankruptcyCase, Claimant x)
        {
            var model = new BankruptcyEntityModel(x.Id, x.Name)
            {
                Disabled = x.Inactive
            };

            var noticeOfAppearanceEvent = bankruptcyCase.BankruptcyCaseHistory.Where(y => y.Document == DocumentType.NoticeOfAppearance).Where(y => y.ReferenceId == x.Id).OrderByDescending(y => y.EventDate).FirstOrDefault();
            if (!(noticeOfAppearanceEvent is null))
            {
                model.Descriptions.Add(new LabelValueAngularModel
                {
                    Label = "Notice of Appearance",
                    Value = noticeOfAppearanceEvent.EventDate.DisplayAs_9_23_1976()
                });
            }

            var proofOfClaimDetails = _mediator.Send(new GetRecentClaimDetailsForTypeAngular.Request(x.BankruptcyClaims, DocumentType.ProofOfClaim)).Result;
            if (proofOfClaimDetails.HasClaims)
            {
                model.Descriptions.Add(new LabelValueAngularModel
                {
                    Label = "Proof of Claim",
                    Value = $"{proofOfClaimDetails.EventDate} - {proofOfClaimDetails.BaseTax} BT {proofOfClaimDetails} TD"
                });
            }

            var adminExpenseClaimDetails = _mediator.Send(new GetRecentClaimDetailsForTypeAngular.Request(x.BankruptcyClaims, DocumentType.AdminExpenseClaim)).Result;
            if (adminExpenseClaimDetails.HasClaims)
            {
                model.Descriptions.Add(new LabelValueAngularModel
                {
                    Label = "Admin Expense Claim",
                    Value = $"{adminExpenseClaimDetails.EventDate} - {adminExpenseClaimDetails.BaseTax} BT {adminExpenseClaimDetails} TD"
                });
            }

            return model;
        }

        private static List<BankruptcyCaseParticipantViewModel> ConvertOtherParticipants(IEnumerable<Participant> participants)
        {
            return participants
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x =>
                {
                    var attorney = x.Attorneys.OrderBy(y => y.DisplayOrderNumber).FirstOrDefault();
                    var model = new BankruptcyCaseParticipantViewModel
                    {
                        Id = x.Id,
                        ParticipantType = x.ParticipantType == BankruptcyParticipantType.Custom ? x.CustomParticipantType ?? "" : x.ParticipantType.Description,
                        Name = x.Name,
                        ServiceType = (x.ServiceType ?? BankruptcyServiceType.Mail).Description,
                        Address = ConvertAddress(x.Address),
                        Attorney = ConvertAttorney(attorney),
                        HasAttorney = !(attorney is null) && !string.IsNullOrEmpty(attorney.Name),
                        RemainingAttorneys = x.Attorneys.OrderBy(y => y.DisplayOrderNumber).Skip(1).Select(ConvertAttorney).ToList()
                    };
                    if (!(x.Phone is null) && !string.IsNullOrEmpty(x.Phone.Number))
                    {
                        model.Phone = x.Phone.ToString();
                    }

                    if (!(x.Fax is null) && !string.IsNullOrEmpty(x.Fax.Number))
                    {
                        model.Fax = $"Fax: {x.Fax}";
                    }

                    return model;
                })
                .ToList();
        }

        private static List<BankruptcyCaseParticipantViewModel> ConvertDebtors(IEnumerable<Participant> debtors)
        {
            return debtors.OrderBy(x => x.DisplayOrderNumber)
                .Select(x =>
                {
                    var attorney = x.Attorneys.OrderBy(y => y.DisplayOrderNumber).FirstOrDefault();
                    var model = new BankruptcyCaseParticipantViewModel
                    {
                        Id = x.Id,
                        IsDebtor = true,
                        Name = x.Name,
                        SSN = x.SSN,
                        Address = ConvertAddress(x.Address),
                        CorporateTaxId = x.CorporateTaxId,
                        OtherNames = x.OtherNames.OrderBy(y => y.DisplayOrderNumber).Select(y => $"{y.NameType.Description} {y.Name}").ToList(),
                        Attorney = ConvertAttorney(attorney),
                        HasAttorney = !(attorney is null) && !string.IsNullOrEmpty(attorney.Name),
                        RemainingAttorneys = x.Attorneys.OrderBy(y => y.DisplayOrderNumber).Skip(1).Select(ConvertAttorney).ToList()
                    };
                    return model;
                })
                .ToList();
        }

        private static List<BankruptcyCaseParticipantViewModel> ConvertTrustees(Participant trustee)
        {
            if (trustee is null)
            {
                return new List<BankruptcyCaseParticipantViewModel>();
            }

            var attorney = trustee.Attorneys.OrderBy(y => y.DisplayOrderNumber).FirstOrDefault();
            var model = new BankruptcyCaseParticipantViewModel
            {
                Id = trustee.Id,
                Name = trustee.Name,
                ServiceType = trustee.ServiceType?.Description ?? BankruptcyServiceType.GetDefault().Description,
                Address = ConvertAddress(trustee.Address),
                Attorney = ConvertAttorney(attorney),
                HasAttorney = !(attorney is null) && !string.IsNullOrEmpty(attorney.Name),
                RemainingAttorneys = trustee.Attorneys.OrderBy(y => y.DisplayOrderNumber).Skip(1).Select(ConvertAttorney).ToList()
            };
            if (!(trustee.Phone is null) && !string.IsNullOrEmpty(trustee.Phone.Number))
            {
                model.Phone = trustee.Phone.ToString();
            }

            if (!(trustee.Fax is null) && !string.IsNullOrEmpty(trustee.Fax.Number))
            {
                model.Fax = $"Fax: {trustee.Fax}";
            }

            return new List<BankruptcyCaseParticipantViewModel>
            {
                model
            };
        }

        public static BankruptcyAttorneyDetailsModel ConvertAttorney(BankruptcyAttorney attorney)
        {
            if (attorney is null)
            {
                return new BankruptcyAttorneyDetailsModel();
            }

            var model = new BankruptcyAttorneyDetailsModel
            {
                Id = attorney.Id,
                IsProSe = attorney.IsProSe,
                Name = attorney.Name,
                FirmName = attorney.FirmName,
                ServiceType = attorney.ServiceType?.Description,
                Status = attorney.Inactive ? BankruptcyParticipantStatus.Inactive.Description : BankruptcyParticipantStatus.Active.Description,
                Email = attorney.Email,
                ParticipantTypeIsUncertain = attorney.ParticipantTypeIsUncertain,
                Address = ConvertAddress(attorney.Address)
            };
            if (!(attorney.Phone is null) && !string.IsNullOrEmpty(attorney.Phone.Number))
            {
                model.Phone = attorney.Phone.ToString();
            }

            if (!(attorney.Fax is null) && !string.IsNullOrEmpty(attorney.Fax.Number))
            {
                model.Fax = $"Fax: {attorney.Fax}";
            }

            return model;
        }

        private static AddressDetailsModel ConvertAddress(Address address)
        {
            if (address is null)
            {
                return new AddressDetailsModel();
            }

            return new AddressDetailsModel
            {
                HasAddress = !string.IsNullOrEmpty(address.Street) && !string.IsNullOrEmpty(address.City) && !(address.State is null),
                Street = address.Street,
                City = address.City,
                State = address.State is null ? "" : address.State.StateCode,
                Zip = string.IsNullOrEmpty(address.ZipPlus) ? address.ZipCode : $"{address.ZipCode}-{address.ZipPlus}"
            };
        }

        protected override BankruptcyCaseViewModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseViewModel>
        {
            public Request(BankruptcyCase source)
            {
                Source = source;
            }

            public BankruptcyCase Source { get; }
        }
    }
}