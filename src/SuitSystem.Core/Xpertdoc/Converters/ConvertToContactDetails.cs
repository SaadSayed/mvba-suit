using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using AddressWithCounty = SuitSystem.Core.Domain.AddressWithCounty;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToContactDetails : RequestHandler<ConvertToContactDetails.Request, ContactDetails>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToContactDetails(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private ContactDetails Convert(Request request)
		{
            // ReSharper disable UseObjectOrCollectionInitializer
            var contactDetails = new ContactDetails();
            contactDetails.CareOf = request.CareOf;
			contactDetails.Street = request.Street;
			contactDetails.City = request.City;
			contactDetails.State = _mediator.Send(new ConvertToContactDetailState.Request(request.State)).Result;
			contactDetails.ZipCode = request.ZipCode;
			contactDetails.ZipPlus = request.ZipPlus;
			contactDetails.FaxNumber = request.Fax ?? "";
			contactDetails.PhoneNumber = request.Phone ?? "";
            // ReSharper restore UseObjectOrCollectionInitializer

			if (request.HasCountry)
			{
				var country = request.CountryType.OrDefault();
				contactDetails.CountryName = country.IsSupportedByEFileTexas ? country.Description : request.CountryName ?? "";
				contactDetails.PostalCode = request.PostalCode;
				contactDetails.IsForeign = country != Country.UnitedStates;
			}

			if (request.HasCounty)
			{
				contactDetails.County = request.County;
			}

			return contactDetails;
		}

		protected override ContactDetails Handle(Request request)
		{
			return Convert(request);
		}

		[System.Diagnostics.DebuggerStepThrough]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
		public sealed class Request : IRequest<ContactDetails>
		{
			public Request([CanBeNull] Address source, [CanBeNull] Phone telephoneNumber=null, [CanBeNull] Phone faxNumber=null)
				: this(source, telephoneNumber?.ToString(), faxNumber?.ToString())
			{
			}

			public Request([CanBeNull] Address source, [CanBeNull] string telephoneNumber, [CanBeNull] string faxNumber)
				: this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus, telephoneNumber, faxNumber)
			{
			}

			public Request(string careOf, string street, string city, State state, string zipCode, string zipPlus, string phone, string fax)
			{
				CareOf = careOf;
				Street = street;
				City = city;
				State = state;
				ZipCode = zipCode;
				ZipPlus = zipPlus;
				Phone = phone;
				Fax = fax;
			}

			public Request([CanBeNull] Common.Messaging.SuitSystem.Messages.Address source)
				: this(source?.CareOf, source?.Street, source?.City, State.GetFor(source?.State), source?.ZipCode, source?.ZipPlus, "", "")
			{
			}

			public Request([CanBeNull] AddressWithCountry source, [CanBeNull] Phone telephoneNumber, [CanBeNull] Phone faxNumber)
				: this(source.ToNonNull(), telephoneNumber?.ToString(), faxNumber?.ToString())
			{
			}

			public Request([NotNull] AddressWithCountry source, [CanBeNull] string telephoneNumber, [CanBeNull] string faxNumber)
				: this(source.CareOf, source.Street, source.City, source.State, source.ZipCode, source.ZipPlus, telephoneNumber, faxNumber)
			{
				CountryName = source.CountryName;
				CountryType = source.CountryType;
				PostalCode = source.PostalCode;
				HasCountry = true;
			}

			public Request([CanBeNull] AddressWithCountry source)
				: this(source.ToNonNull(), "", "")
			{
			}

			public Request([CanBeNull] AddressWithCounty source, [CanBeNull] Phone telephoneNumber, [CanBeNull] Phone faxNumber)
				: this(source.ToNonNull(), telephoneNumber?.ToString(), faxNumber?.ToString())
			{
			}

			public Request([NotNull] AddressWithCounty source, [CanBeNull] string telephoneNumber, [CanBeNull] string faxNumber)
				: this(source.CareOf, source.Street, source.City, source.State, source.ZipCode, source.ZipPlus, telephoneNumber, faxNumber)
			{
				County = source.County;
				HasCounty = true;
			}

			public Request([CanBeNull] AddressWithCounty source)
				: this(source.ToNonNull(), "", "")
			{
			}

			public Request([CanBeNull] AddressWithCountryAndCounty source, [CanBeNull] Phone telephoneNumber, [CanBeNull] Phone faxNumber)
				: this(source.ToNonNull(), telephoneNumber?.ToString(), faxNumber?.ToString())
			{
			}

			public Request([NotNull] AddressWithCountryAndCounty source, [CanBeNull] string telephoneNumber, [CanBeNull] string faxNumber)
				: this(source.CareOf, source.Street, source.City, source.State, source.ZipCode, source.ZipPlus, telephoneNumber, faxNumber)
			{
				CountryName = source.CountryName;
				CountryType = source.CountryType;
				PostalCode = source.PostalCode;
				HasCountry = true;
				County = source.County;
				HasCounty = true;
            }

            public Request([NotNull] RavenUsAddress source, [CanBeNull] string telephoneNumber, [CanBeNull] string faxNumber)
                : this(source.CareOf, source.Street, source.City, source.State, source.ZipCode, source.ZipPlus, telephoneNumber, faxNumber)
            {
            }

            public Request([NotNull] RavenAddressWithCountryAndCounty source, [CanBeNull] string telephoneNumber, [CanBeNull] string faxNumber)
				: this(source.CareOf, source.Street, source.City, source.State, source.ZipCode, source.ZipPlus, telephoneNumber, faxNumber)
			{
				CountryName = source.CountryName;
				CountryType = source.CountryType;
				PostalCode = source.PostalCode;
				HasCountry = true;
				County = source.County;
				HasCounty = true;
			}

			public Request([CanBeNull] AddressWithCountryAndCounty source)
				: this(source.ToNonNull(), "", "")
			{
            }

            public Request([CanBeNull] RavenUsAddress source)
                : this(source.ToNonNull(), "", "")
            {
            }

            public Request([CanBeNull] RavenAddressWithCountryAndCounty source)
				: this(source.ToNonNull(), "", "")
			{
			}

			public string CareOf { get; }
			public string City { get; }
			public string CountryName { get; }
			public Country CountryType { get; }
			public string County { get; }
			public string Fax { get; }
			public bool HasCountry { get; }
			public bool HasCounty { get; }
			public string Phone { get; }
			public string PostalCode { get; }
			public State State { get; }
			public string Street { get; }
			public string ZipCode { get; }
			public string ZipPlus { get; }
		}
	}
}