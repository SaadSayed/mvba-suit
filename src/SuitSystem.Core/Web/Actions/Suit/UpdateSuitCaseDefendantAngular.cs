using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateSuitCaseDefendantAngular : RequestHandler<UpdateSuitCaseDefendantAngular.Request, AngularResponseModel<DefendantAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSuitCaseDefendantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<DefendantAngularModel> Update(Defendant defendant, IHavePopulateSuitCaseDefendantFields request)
        {
            if (defendant.HasBeenDismissed)
            {
                return new AngularResponseModel<DefendantAngularModel>(null, Alert.Failure("Cannot save a defendant that has been dismissed."));
            }

            var populateAlert = _mediator.Send(new PopulateSuitCaseDefendant.Request(request, defendant, defendant.Case)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<DefendantAngularModel>(null, populateAlert);
            }

            var @case = defendant.Case;

            var duplicates = @case.Defendants
                .Where(x => x.Id != defendant.Id) // exclude this defendant
                .Where(x => (x.Name ?? "").Equals(defendant.Name ?? "", StringComparison.CurrentCultureIgnoreCase))
                .Where(x => (x.Alias ?? "").Equals(defendant.Alias ?? "", StringComparison.CurrentCultureIgnoreCase))
                .Where(x => (x.Information ?? "").Equals(defendant.Information ?? "", StringComparison.CurrentCultureIgnoreCase))
                .Where(x => (x.ServiceAddress?.Street ?? "").Equals(defendant.ServiceAddress?.Street ?? "", StringComparison.CurrentCultureIgnoreCase))
                .Where(x => (x.ServiceAddress?.ZipCode ?? "").Equals(defendant.ServiceAddress?.ZipCode ?? "", StringComparison.CurrentCultureIgnoreCase)) // with street and zip code we could use accumail to get the rest
                .Where(x => x.ServiceAddress?.CountryType == defendant.ServiceAddress?.CountryType)
                .ToList();
            if (duplicates.Any())
            {
                return new AngularResponseModel<DefendantAngularModel>
                {
                    Alert = Alert.Failure("There is already a defendant with the same Name, Alias, Information, and Service Address combination.")
                };
            }

            var tractsBefore = defendant.GetLinkedTracts().ToHashSet();

            UpdateTracts(request, defendant);

            var tractsAfter = defendant.GetLinkedTracts().ToHashSet();

            var saveAlert = _mediator.SaveToSqlServer(defendant);
            var alert = saveAlert.BuildAlert<Defendant>(Operation.Save);
            foreach (var unlinkedTract in tractsBefore.Where(x=>!tractsAfter.Contains(x)))
            {
                var saveTractAlert = _mediator.SaveToSqlServer(unlinkedTract);
                if (!saveTractAlert.IsSuccess())
                {
                    alert = saveTractAlert;
                }
            }
            foreach (var newlyLinkedTract in tractsAfter.Where(x => !tractsBefore.Contains(x)))
            {
                var saveTractAlert = _mediator.SaveToSqlServer(newlyLinkedTract);
                if (!saveTractAlert.IsSuccess())
                {
                    alert = saveTractAlert;
                }
            }
            var model = _mediator.Send(new ConvertToSuitCaseDefendantModel.Request(defendant)).Result;
            return new AngularResponseModel<DefendantAngularModel>(model, alert);
        }

        public static void UpdateTracts(IHavePopulateSuitCaseDefendantFields source, Defendant defendant)
        {
            if (source.DefendantTracts is null)
            {
                return;
            }
            var activeTracts = defendant.Case.ActiveTracts.ToList();
            var defendantTracts = defendant.GetLinkedTracts().ToList();
            var tractsThatWereLinked = defendantTracts.Select(x => x.Id).ToHashSet();
            var added = source.DefendantTracts.Where(x => x.Selected).Select(x => x.Id).Where(x => !tractsThatWereLinked.Contains(x)).ToList();
            if (defendant.Id == 0 && added.Count == 0)
            {
                added.AddRange(activeTracts.Select(x => x.Id));
            }

            var removed = tractsThatWereLinked.Where(x => source.DefendantTracts.Where(y => !y.Selected).Select(y => y.Id).Contains(x)).ToList();

            foreach (var toRemove in activeTracts.Where(x => removed.Contains(x.Id)))
            {
                defendant.UnlinkTract(toRemove);
            }

            foreach (var toAdd in activeTracts.Where(x => added.Contains(x.Id)))
            {
                defendant.LinkTract(toAdd);
            }
        }


        protected override AngularResponseModel<DefendantAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<DefendantAngularModel>(null, alert);
            }

            var defendant = _mediator.GetDefendant(request.Id); // checked

            return Update(defendant, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<DefendantAngularModel>>, IHavePopulateSuitCaseDefendantFields
        {
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string Alias { get; set; }
            [TsNull]
            public string Information { get; set; }
            [TsNull]
            public string ServiceEmail { get; set; }
            [TsNull]
            public string GivenName { get; set; }
            [TsNull]
            public string MiddleName { get; set; }
            [TsNull]
            public string Surname { get; set; }
            [TsNull]
            public string NameSuffix { get; set; }
            [TsNull]
            public string ServiceParty { get; set; }
            [TsNull]
            public string SpecialInstructions { get; set; }
            [TsNull]
            public string LienReference { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey BusinessIncorporationState { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
            [TsNull]
            public AddressRequestModel MailingAddress { get; set; } = new AddressRequestModel();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey BusinessStatus { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public AddressRequestModel ServiceAddress { get; set; } = new AddressRequestModel();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey DefendantType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Capacity { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SecretaryOfStateType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ServicePartyType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ServiceType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public IList<SelectedValueWithIdAndSelected> DefendantTracts { get; set; }
            public bool HasMailingAddress { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Defendant))]
            public string Id { get; set; } = "";
        }
    }
}