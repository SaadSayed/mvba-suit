using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Models.JSON;

using TexasCourtFiling.Domain.eFileTexas;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SearchServiceContactsAngular : RequestHandler<SearchServiceContactsAngular.Request, ListModel<ServiceContactModel>>
    {
        public const string PleaseEnterANameEmailAndOrFirmName = "Please enter a name, email, and/or firm name.";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchServiceContactsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel<ServiceContactModel> SearchMain(Request request)
        {
            var notification = Search(request);
            var result = new ListModel<ServiceContactModel>
            {
                Alert = Alert.Empty()
            };
            if (!notification.Item2.IsValid)
            {
                result.Alert = Alert.Failure(notification.Item2.ToString());
            }
            else
            {
                result.Items = notification.Item1;
                result.Alert = result.Items.Any() ? Alert.Success("") : Alert.Success("Search returned no records.");
            }

            return result;
        }

        private static ServiceContactModel Highlight(ServiceContactModel serviceContactModel)
        {
            serviceContactModel.Name = $"{serviceContactModel.GivenName} {serviceContactModel.Surname}";
            serviceContactModel.GivenName = serviceContactModel.GivenName?.ToLower()??""; // for sorting
            serviceContactModel.Surname = (serviceContactModel.Surname??" ").Split()[0].ToLower(); // for sorting
            serviceContactModel.Email = (serviceContactModel.Email??" ").Split()[0].ToLower(); // for sorting
            return serviceContactModel;
        }

        private ServiceContactModel MapServiceContactTypeToServiceContactModel(IServiceContact serviceContact)
        {
            var serviceContactModel = new ServiceContactModel
            {
                GivenName = serviceContact.FirstName ?? "",
                Surname = serviceContact.LastName ?? "",
                Name = (serviceContact.FirstName + " ").TrimStart() + serviceContact.LastName,
                FirmName = serviceContact.FirmName ?? (serviceContact.FirmName is null && !(serviceContact.Email is null) && serviceContact.Email.IndexOf("mvbalaw", StringComparison.CurrentCultureIgnoreCase) != -1 ? SystemDefaults.CompanyName : null),
                EFileTexasServiceContactGuid = serviceContact.ServiceContactID,
                Publisher = serviceContact.FirmID,
                Email = serviceContact.Email,
                EFileTexasServiceContactEmail = serviceContact.Email ?? "Yes",
                Encoded = Convert.ToBase64String(Encoding.ASCII.GetBytes(JsonReaderWriter.SerializeForWebRequest(serviceContact))),
                EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime().ToString(CultureInfo.CurrentCulture)
            };
            if (!(serviceContact.Address is null))
            {
                var address = serviceContact.Address;
                serviceContactModel.Address = new AddressModel
                {
                    CareOf = !string.IsNullOrEmpty(address.Street2) ? address.Street : null,
                    Street = !string.IsNullOrEmpty(address.Street2) ? address.Street2 : address.Street,
                    City = address.City,
                    State = State.GetFor(address.StateCode).OrDefault().StateCode
                };
                if (!string.IsNullOrEmpty(address.PostalCode))
                {
                    var zipCodeParts = address.PostalCode.Split('-');
                    serviceContactModel.Address.ZipCode = zipCodeParts[0];
                    serviceContactModel.Address.ZipPlus = zipCodeParts.Length > 1 ? zipCodeParts[1] : null;
                }
            }
            else
            {
                serviceContactModel.Address = new AddressModel();
            }

            if (!serviceContact.PhoneNumber.IsNullOrEmpty(true))
            {
                var phone = serviceContact.PhoneNumber;
                serviceContactModel.Phone = new AngularPhoneModel
                {
                    Number = phone
                };
            }

            return serviceContactModel;
        }

        private Tuple<List<ServiceContactModel>, Notification> Search(Request request)
        {
            if (request.GivenName.IsNullOrEmpty(true) &&
                request.Surname.IsNullOrEmpty(true) &&
                request.Email.IsNullOrEmpty(true) &&
                request.FirmName.IsNullOrEmpty(true))
            {
                return new Tuple<List<ServiceContactModel>, Notification>(null, Notification.WarningFor(PleaseEnterANameEmailAndOrFirmName));
            }

            var result = _mediator.Send(new LookupEFileTexasServiceContacts.Request(request.GivenName ?? "", request.Surname ?? "", request.Email, request.FirmName)).Result;
            if (!result.Item2.IsValid)
            {
                return new Tuple<List<ServiceContactModel>, Notification>(null, result.Item2);
            }

            if (result.Item1 is null)
            {
                return new Tuple<List<ServiceContactModel>, Notification>(new List<ServiceContactModel>(), Notification.Empty);
            }

            var attorneys = result
                .Item1
                .Select(x => Highlight(MapServiceContactTypeToServiceContactModel(x)))
                .OrderBy(x => x.Surname)
                .ThenBy(x => x.GivenName)
                .ThenBy(x => x.FirmName?.ToLower())
                .ToList();

            return new Tuple<List<ServiceContactModel>, Notification>(attorneys, Notification.Empty);
        }

        protected override ListModel<ServiceContactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel<ServiceContactModel>(null, alert);
            }
            return SearchMain(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<ServiceContactModel>>
        {
            [TsNull, CanBeNull]
            public string FirmName { get; set; }
            [TsNull, CanBeNull]
            public string GivenName { get; set; }
            [TsNull, CanBeNull]
            public string Surname { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Email)]
            public string Email { get; set; }
        }
    }
}