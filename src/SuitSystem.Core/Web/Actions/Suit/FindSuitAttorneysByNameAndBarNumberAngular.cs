using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class FindSuitAttorneysByNameAndBarNumberAngular : RequestHandler<FindSuitAttorneysByNameAndBarNumberAngular.Request, ListModel<AttorneyLookup2Model>>
    {
        private readonly IMediator _mediator;

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public FindSuitAttorneysByNameAndBarNumberAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private ListModel<AttorneyLookup2Model> Find([CanBeNull] string name, [CanBeNull] string barNumber)
        {
            var answerAttorneys = _repository
                .GetAll(new GetAnswerByAttorneyNameAndBarNumber(name, barNumber))
                .Select(x => Convert(x.Attorney, x.Case.DateCreated))
                .Where(x => !(x is null))
                .ToList();
            var partyAttorneys = _repository
                .GetAll(new GetPartyAttorneyByNameAndBarNumber(name, barNumber))
                .Select(x => Convert(x.ExternalAttorney, x.Case.DateCreated))
                .Where(x => !(x is null))
                .ToList();
            var attorneys = answerAttorneys
                .Concat(partyAttorneys)
                .Where(x => !x.Name.IsNullOrEmpty(true))
                .Where(x => !x.BarNumber.IsNullOrEmpty(true) && x.BarNumber.Trim().Length == 8)
                .GroupBy(attorneyModel => new
                {
                    attorneyModel.Name,
                    attorneyModel.BarNumber,
                    FirmName = attorneyModel.FirmName ?? ""
                })
                .Select(x => x.OrderByDescending(y => y.CaseDateCreated).First())
                .OrderBy(x => x.BarNumber)
                .ThenByDescending(x => x.CaseDateCreated)
                .ThenByDescending(x => GetSortingKey(x).Length) // more detailed entries are longer
                .ThenBy(x => x.Name)
                .ThenBy(x => x.Address.City)
                .ThenBy(x => x.Address.Street)
                .Take(100)
                .ToList();

            var result = new ListModel<AttorneyLookup2Model>
            {
                Items = attorneys,
                Alert = attorneys.Any() ? Alert.Success("") : Alert.Success("Search returned no records.")
            };
            return result;
        }

        [CanBeNull]
        private AttorneyLookup2Model Convert([CanBeNull] NonMvbaAttorney source, DateTime caseDateCreated)
        {
            if (source is null)
            {
                return null;
            }

            return new AttorneyLookup2Model
            {
                Name = source.Name,
                BarNumber = source.BarNumber,
                FirmName = source.FirmName,
                Email = source.EmailAddress,
                Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.Address)).Result,
                Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.Phone)).Result,
                Fax = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.Fax)).Result,
                CaseDateCreated = caseDateCreated
            };
        }

        private static string GetSortingKey(AttorneyLookup2Model attorneyModel)
        {
            var phone = attorneyModel.Phone ?? new AngularPhoneModel();
            var fax = attorneyModel.Fax ?? new AngularPhoneModel();
            var address = attorneyModel.Address ?? new AngularUsAddressModel();
            var key = $"{attorneyModel.Name ?? ""}|{attorneyModel.BarNumber ?? ""}|{attorneyModel.FirmName ?? ""}|{address.CareOf ?? ""}|{address.Street ?? ""}|{address.City ?? ""}|{address.State.ToNonNull()}|{address.ZipCode ?? ""}|{address.ZipPlus ?? ""}|{phone.Number ?? ""}|{phone.Extension ?? ""}|{fax.Number ?? ""}|{fax.Extension ?? ""}|{attorneyModel.Email ?? ""}";
            return key.ToLower();
        }

        protected override ListModel<AttorneyLookup2Model> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel<AttorneyLookup2Model>
                {
                    Alert = alert
                };
            }

            if (request.SearchName.IsNullOrEmpty(true) && request.SearchBarNumber.IsNullOrEmpty(true))
            {
                return new ListModel<AttorneyLookup2Model>(null, Alert.Failure("Please provide a Name and/or Bar Number"));
            }
            return Find(request.SearchName, request.SearchBarNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<AttorneyLookup2Model>>
        {
            [TsNull, CanBeNull]
            public string SearchName { get; set; }
            [TsNull, CanBeNull]
            public string SearchBarNumber { get; set; }
        }
    }
}