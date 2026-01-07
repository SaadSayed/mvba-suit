using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class UpdateAccountDataAngular : RequestHandler<UpdateAccountDataAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateAccountDataAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Update(Request request, EnterprisePropertyAccount enterprisePropertyAccount)
        {
            MapData(request, enterprisePropertyAccount);
            _ravenDbSaveService.Save(enterprisePropertyAccount);

            var oneOffEnterprisePropertyAccount = _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(enterprisePropertyAccount.EnterprisePropertyAccountId)).Result;
            if (!(oneOffEnterprisePropertyAccount is null))
            {
                MapData(request, oneOffEnterprisePropertyAccount);
                _ravenDbSaveService.Save(oneOffEnterprisePropertyAccount);
            }

            return Alert.Success("Account " + enterprisePropertyAccount.EnterprisePropertyAccountId + " updated.");
        }

        private void MapData<T>(Request request, T propertyAccount)
            where T : IHaveAccountData
        {
            var owner = new Owner
            {
                Name = request.AssessedName
            };
            if (!(request.OwnerAddress is null))
            {
                owner.Address = request.OwnerAddress.MapTo<Address>();
                // ReSharper disable once PossibleNullReferenceException
                owner.Address.State = request.OwnerAddress.State.SelectedValue?.Key;
            }
            else
            {
                owner.Address = new Address();
            }

            owner.Address.AddressType = AddressType.MVBA.Key;

            var currentDateTime = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            owner.Address.AddressAddDate = currentDateTime;
            if (!owner.Equals(propertyAccount.CurrentOwner)) // .Equals() ignores ReturnDate and EffectiveDate
            {
                owner.Address.EffectiveDate = currentDateTime;
                owner.Address.ReturnDate = null; // b/c the user changed it

                var currentUser = _mediator.CurrentUser();
                var addressChangedByLoginName = currentUser.LoginName;
                if (!(propertyAccount.MvbaOwner?.Address is null))
                {
                    propertyAccount.MvbaOwner.Address.ChangedByLoginName = addressChangedByLoginName;
                }

                propertyAccount.History.Add(new PropertyAccountHistory
                {
                    CreateDate = currentDateTime,
                    EventDate = currentDateTime,
                    User = addressChangedByLoginName,
                    TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
                    Description = "Address updated manually by " + currentUser.DisplayName + ".",
                    OwnerDetails = propertyAccount.CurrentOwner
                });
                propertyAccount.MvbaOwner = owner;
            }
            else
            {
                // no apparent change, preserve return info if any
                if (!(propertyAccount.MvbaOwner?.Address is null))
                {
                    owner.Address.ReturnDate = propertyAccount.MvbaOwner.Address.ReturnDate;
                    owner.Address.ReturnType = propertyAccount.MvbaOwner.Address.ReturnType;
                    owner.Address.ReturnedByLoginName = propertyAccount.MvbaOwner.Address.ReturnedByLoginName;
                    propertyAccount.MvbaOwner = owner;
                }
            }

            if (request.PropertyType != propertyAccount.PropertyType)
            {
                var currentUser = _mediator.CurrentUser();
                var addressChangedByLoginName = currentUser.LoginName;
                var oldPropertyType = PropertyAccountType.GetFor(propertyAccount.PropertyType).Description;
                var newPropertyType = PropertyAccountType.GetFor(request.PropertyType).Description;
                propertyAccount.History.Add(new PropertyAccountHistory
                {
                    CreateDate = currentDateTime,
                    EventDate = currentDateTime,
                    User = addressChangedByLoginName,
                    TypeCode = PropertyAccountHistoryType.AccountDataHistory.Description,
                    Description = $"Property Type changed from {oldPropertyType} to {newPropertyType}."
                });
                propertyAccount.PropertyType = request.PropertyType;
            }

            if (request.GeoNumber != propertyAccount.GeoNumber)
            {
                var currentUser = _mediator.CurrentUser();
                var addressChangedByLoginName = currentUser.LoginName;
                propertyAccount.History.Add(new PropertyAccountHistory
                {
                    CreateDate = currentDateTime,
                    EventDate = currentDateTime,
                    User = addressChangedByLoginName,
                    TypeCode = PropertyAccountHistoryType.AccountDataHistory.Description,
                    Description = $"Geo Number changed from {propertyAccount.GeoNumber} to {request.GeoNumber}.",
                });
                propertyAccount.GeoNumber = request.GeoNumber;
            }

            if (request.LegalDescription != propertyAccount.LegalDescription)
            {
                var currentUser = _mediator.CurrentUser();
                var addressChangedByLoginName = currentUser.LoginName;
                propertyAccount.History.Add(new PropertyAccountHistory
                {
                    CreateDate = currentDateTime,
                    EventDate = currentDateTime,
                    User = addressChangedByLoginName,
                    TypeCode = PropertyAccountHistoryType.AccountDataHistory.Description,
                    Description = "Legal Description changed from " + propertyAccount.LegalDescription + " to " + request.LegalDescription + ".",
                });
                propertyAccount.LegalDescription = request.LegalDescription;
            }

            // per discussion w/Weston, don't let user change AccountNumber 
            // Account number should only be changed through dataload related change.
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
            var updateAlert = Update(request, enterprisePropertyAccount);

            return updateAlert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            public string AssessedName { get; set; }
            public AddressRequestModel OwnerAddress { get; set; }
            public string GeoNumber { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(PropertyAccountType))]
            public string PropertyType { get; set; }
            public string LegalDescription { get; set; }
        }
    }
}