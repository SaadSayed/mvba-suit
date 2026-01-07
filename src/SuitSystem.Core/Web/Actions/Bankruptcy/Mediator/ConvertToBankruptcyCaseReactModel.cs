using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyCaseReactModel : RequestHandler<ConvertToBankruptcyCaseReactModel.Request, BankruptcyCaseReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyCaseReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseReactModel Convert(BankruptcyCase source)
        {
            var bankruptcyCourt = source.Court;

            var model = new BankruptcyCaseReactModel();
            model.Id = source.Id.ToString();
            model.AssetType = new KeyAndDescriptionReactModel(source.AssetType.OrDefault());
            model.CaseAlert = source.CaseAlert ?? "";
            model.CaseNumber = source.CaseNumber;
            model.ChapterConversionDate = source.ChapterConversionDate.ToIso8601String();
            model.ChapterType = new KeyAndDescriptionReactModel(source.ChapterType);
            model.CourtState = new KeyAndDescriptionReactModel(bankruptcyCourt.State);
            model.CourtDistrict = bankruptcyCourt.District ?? "";
            model.CourtDivision = bankruptcyCourt.Division ?? "";
            model.DateFiled = source.DateFiled.ToIso8601String();
            model.Judge = source.Judge ?? "";
            model.SigningAttorney = new KeyAndDescriptionReactModel(source.SigningAttorney);
            model.StatusDate = source.StatusDate.ToIso8601String();
            model.Status = new KeyAndDescriptionReactModel(source.Status.OrDefault());
            model.SuitsLastChecked = GetSuitsLastCheckedValue(source);
            model.TaxesLastChecked = GetTaxesLastCheckedValue(source);
            var bankruptcyClaimDetails = _mediator.Send(new GetSumOfAllRecentClaimsForReact.Request(source.ActiveClaimants.SelectMany(x => x.BankruptcyClaims).ToList())).Result;
            model.TotalAmountClaimed = bankruptcyClaimDetails;

            return model;
        }

        public static AlertMessage GetTaxesLastCheckedValue(BankruptcyCase source)
        {
            if (source.TaxesLastChecked.HasValue)
            {
                return new AlertMessage
                {
                    Message = $"Taxes last checked: {source.TaxesLastChecked.DisplayAs_09_23_1976()}",
                    MessageType = (DateTime.Now - source.TaxesLastChecked.Value).TotalDays > 90 ? Alert.ErrorAlertType : Alert.SuccessAlertType
                };
            }

            return new AlertMessage
            {
                Message = "Taxes have never been checked",
                MessageType = Alert.ErrorAlertType
            };
        }

        public static AlertMessage GetSuitsLastCheckedValue(BankruptcyCase @case)
        {
            if (!@case.SuitsLastChecked.HasValue)
            {
                return new AlertMessage
                {
                    MessageType = Alert.ErrorAlertType,
                    Message = "Suits have never been checked"
                };
            }

            if ((DateTime.Now - @case.SuitsLastChecked.Value).TotalDays > 30)
            {
                return new AlertMessage
                {
                    MessageType = Alert.ErrorAlertType,
                    Message = $"Suits last checked: {@case.SuitsLastChecked.DisplayAs_09_23_1976()}"
                };
            }

            return new AlertMessage
            {
                MessageType = Alert.SuccessAlertType,
                Message = $"Suits last checked: {@case.SuitsLastChecked.DisplayAs_09_23_1976()}"
            };
        }
        protected override BankruptcyCaseReactModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseReactModel>
        {
            public Request(BankruptcyCase source)
            {
                Source = source;
            }

            public BankruptcyCase Source { get; }
        }
    }
}