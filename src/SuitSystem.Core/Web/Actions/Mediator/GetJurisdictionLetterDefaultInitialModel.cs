using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetJurisdictionLetterDefaultInitialModel : RequestHandler<GetJurisdictionLetterDefaultInitialModel.Request, ReactResponseModel<JurisdictionLetterDefaultInitialModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        public static readonly int[] NumberOfMonths = { 1, 2, 3 };

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionLetterDefaultInitialModel(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<JurisdictionLetterDefaultInitialModel> GetModel(string id)
        {
            var @default = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(id);
            if (@default is null)
            {
                return new ReactResponseModel<JurisdictionLetterDefaultInitialModel>(null, Alert.Failure("Could not find jurisdiction default with id: " + id));
            }

            var (jurisdiction, jurisdictionAlert) = _mediator.TryGetJurisdictionOrAlert(@default.JurisdictionKey);
            if (jurisdiction is null)
            {
                return new ReactResponseModel<JurisdictionLetterDefaultInitialModel>
                {
                    Alert = jurisdictionAlert
                };
            }

            var model = new JurisdictionLetterDefaultInitialModel
            {
                JurisdictionDefaultId = @default.Id.GetControlNumberFromRavenId(),
                LetterName = @default.LetterName,
                PaymentInformation = @default.PaymentInfo,
                ElectronicPayment = @default.CreditCardStatement,
                PayInPerson = @default.PayInPersonStatement,
                SpecialParagraph1 = @default.SpecialStatement1,
                SpecialParagraph2 = @default.SpecialStatement2,
                SelectedReturnAddress = @default.DefaultReturnAddressType?.Key,
                SelectedLetterheadAddress = @default.DefaultLetterheadAddressType?.Key,
                SelectedLetterPhoneNumber = @default.DefaultLetterPhoneNumberType?.Key,
                UseElectronicPayment = false,
                UsePayInPerson = false,
                UsePaymentInformation = false,
                UseSpecialParagraph1 = false,
                UseSpecialParagraph2 = false
            };

            {
                var returnAddresses = new List<ReactOfficeAddress>();
                foreach (var addressType in new[] { LetterAddressType.Jurisdiction, LetterAddressType.BranchOffice, LetterAddressType.AlternateReturn })
                {
                    var address = addressType.GetAddressIfValid(jurisdiction);
                    if (address is null)
                    {
                        continue;
                    }

                    returnAddresses.Add(new ReactOfficeAddress
                    {
                        OfficeType = addressType.Key,
                        Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(address)).Result
                    });
                }

                model.ReturnAddressList = returnAddresses.ToArray();
                if (returnAddresses.Count == 1)
                {
                    model.SelectedReturnAddress = returnAddresses.First().OfficeType;
                }
                else if (model.SelectedReturnAddress is null && returnAddresses.Any())
                {
                    model.SelectedReturnAddress = returnAddresses.First().OfficeType;
                }
            }

            {
                var letterheadAddresses = new List<ReactOfficeAddress>();
                foreach (var addressType in new[] { LetterAddressType.BranchOffice, LetterAddressType.FieldOffice, LetterAddressType.Alternate })
                {
                    var address = addressType.GetAddressIfValid(jurisdiction);
                    if (address is null)
                    {
                        continue;
                    }

                    letterheadAddresses.Add(new ReactOfficeAddress
                    {
                        OfficeType = addressType.Key,
                        Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(address)).Result
                    });
                }

                model.LetterheadAddressList = letterheadAddresses.ToArray();
                if (letterheadAddresses.Count == 1)
                {
                    model.SelectedLetterheadAddress = letterheadAddresses.First().OfficeType;
                }
                else if (model.SelectedLetterheadAddress is null && letterheadAddresses.Any())
                {
                    model.SelectedLetterheadAddress = letterheadAddresses.First().OfficeType;
                }
            }

            {
                var letterPhoneNumbers = new List<StringPhoneWithType>();
                if (!(jurisdiction.Phone is null) && jurisdiction.Phone.IsValid())
                {
                    letterPhoneNumbers.Add(new StringPhoneWithType
                    {
                        PhoneType = LetterPhoneNumberType.Jurisdiction.Key,
                        Phone = jurisdiction.Phone.ToString()
                    });
                }

                if (!jurisdiction.AlternatePhoneNumber.IsNullOrEmpty(true))
                {
                    letterPhoneNumbers.Add(new StringPhoneWithType
                    {
                        PhoneType = LetterPhoneNumberType.Alternate.Key,
                        Phone = jurisdiction.AlternatePhoneNumber
                    });
                }

                model.LetterPhoneNumberList = letterPhoneNumbers.ToArray();
                if (letterPhoneNumbers.Count == 1)
                {
                    model.SelectedLetterPhoneNumber = letterPhoneNumbers.First().PhoneType;
                }
                else if (model.SelectedLetterPhoneNumber is null && letterPhoneNumbers.Any())
                {
                    model.SelectedLetterPhoneNumber = letterPhoneNumbers.First().PhoneType;
                }
            }

            model.NumberOfMonths = @default.NumberOfMonths.ToString();
            model.MinimumTaxAmount = @default.MinimumTaxAmount?.ToString();

            return new ReactResponseModel<JurisdictionLetterDefaultInitialModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<JurisdictionLetterDefaultInitialModel> Handle(Request request)
        {
            return GetModel(request.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<JurisdictionLetterDefaultInitialModel>>
        {
            public Request(string id)
            {
                Id = id;
            }

            public string Id { get; }
        }
    }
}