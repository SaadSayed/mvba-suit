using System;
using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;
using Defendant = SuitSystem.Core.Domain.Defendant;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToAttorneyModelForTemplates : RequestHandler<ConvertToAttorneyModelForTemplates.Request, AttorneyModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToAttorneyModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<AttorneyModelForTemplates>
		{
			public Attorney Attorney { get; }
			public Case Case { get; }
			public bool IncludeSignature { get; }
			public NonMvbaAttorney NonMvbaAttorney { get; }
			public RepresentationType RepresentationType { get; }
			public IEnumerable<Defendant> Defendants { get; }
			public string NonDefendantName { get; }
			public DocumentType DocumentType { get; }

			public Request([NotNull] NonMvbaAttorney nonMvbaAttorney, [CanBeNull] Case @case, [NotNull] RepresentationType representationType, [NotNull] DocumentType documentType, [CanBeNull] IEnumerable<Defendant> defendants, string nonDefendantName = "")
			{
				NonMvbaAttorney = nonMvbaAttorney;
				Case = @case;
				RepresentationType = representationType;
				DocumentType = documentType;
				Defendants = defendants;
				NonDefendantName = nonDefendantName;
			}

			public Request([CanBeNull] Attorney attorney, [CanBeNull] Case @case, DocumentType documentType, bool includeSignature=false)
			{
				Attorney = attorney;
				Case = @case;
				DocumentType = documentType;
				IncludeSignature = includeSignature;
			}
		}

		private AttorneyModelForTemplates Convert(NonMvbaAttorney source, RepresentationType representationType, IEnumerable<Defendant> defendants = null, string nonDefendantName = "")
		{
			var attorney = source.MapTo<AttorneyModelForTemplates>();
			attorney.FirmName = source.FirmName == source.Address?.CareOf ? null : source.FirmName; // users sometimes type firm name in both fields
			attorney.FaxNumber = source.Fax?.ToString();
			attorney.PhoneNumber = source.Phone?.ToString();
			attorney.PhoneNumberExtension = source.Phone?.Extension;
			attorney.HasAddress = !(source.Address is null);
			attorney.Address = _mediator.ToContactDetails(source.Address);
			if (string.IsNullOrEmpty(attorney.Address.PhoneNumber))
			{
				attorney.Address.PhoneNumber = attorney.PhoneNumber ?? "";
			}
			if (string.IsNullOrEmpty(attorney.Address.FaxNumber))
			{
				attorney.Address.FaxNumber = attorney.FaxNumber ?? "";
			}
			attorney.SignatureName = attorney.Name;
			attorney.ServiceContactEmail = source.EFileTexasServiceContactEmail == "Yes" ? null : source.EFileTexasServiceContactEmail;
			attorney.HasServiceContactEmail = !(attorney.ServiceContactEmail is null);
			IList<Defendant> defendantsServed = null;
			if (!(defendants is null))
			{
				defendantsServed = defendants.Where(x => x.ServiceType == ServiceType.CitationByPublication || x.ServiceType == ServiceType.CitationByPosting).ToArray();
				attorney.PartiesRepresented.Add(representationType, nonDefendantName ?? "", 0, defendantsServed);
			}

			attorney.HasSignatureFont = false;
			if (representationType == RepresentationType.AdLitem)
			{
				attorney.AttorneysForText = "Attorney Ad Litem";
			}
			else
			{
				attorney.AttorneysForText = attorney.PartiesRepresented.GetPartyTypesRepresented(source);
				if (string.IsNullOrEmpty(attorney.AttorneysForText) && !(defendantsServed is null) && defendantsServed.Any())
				{
					attorney.AttorneysForText = source.AttorneysForText + " " + defendantsServed.ChooseSingularOrPlural("Defendant", "Defendants");
				}
			}

			return attorney;
		}

		public AttorneyModelForTemplates Convert(Attorney source, Case @case, bool includeSignature)
		{
			var nonNullAttorney = source.ToNonNull();
			var attorney = nonNullAttorney.MapTo<AttorneyModelForTemplates>();
			// ReSharper disable once ConstantConditionalAccessQualifier
			attorney.HasAddress = !(nonNullAttorney.Office?.MailingAddress is null);
			attorney.SignatureName = nonNullAttorney.Signature ?? attorney.Name ?? "";
			attorney.Gender = nonNullAttorney.Gender == Gender.Male ? "his" : "her";
			attorney.SignatureFont = nonNullAttorney.SignatureFont ?? attorney.SignatureFont ?? "";
			attorney.ServiceContactEmail = nonNullAttorney.EFileTexasServiceContactEmail == "Yes" ? null : nonNullAttorney.EFileTexasServiceContactEmail;
			attorney.HasServiceContactEmail = !(attorney.ServiceContactEmail is null);
			attorney.HasSignatureFont = !string.IsNullOrEmpty(nonNullAttorney.SignatureFont);
			attorney.IncludeSignatureFont = includeSignature;
			attorney.EmailAddress = nonNullAttorney.EmailAddress;
			attorney.Email = nonNullAttorney.SignatureEmail ?? attorney.EmailAddress;
			attorney.SignatureEmail = nonNullAttorney.SignatureEmail ?? attorney.SignatureEmail;
            attorney.PhoneNumberExtension = source.Phone?.Extension;
    		attorney.Initials = nonNullAttorney.Initials;

            var attorneyJurisdiction = @case?.TryGetAttorneyJurisdiction();
			_mediator.Send(new SetAttorneyAddressPhoneAndFax.Request(attorneyJurisdiction, attorney, nonNullAttorney)).Wait();
			attorney.FirmName = SystemDefaults.CompanyName;
			return attorney;
		}


		protected override AttorneyModelForTemplates Handle(Request request)
		{
			if (!(request.NonMvbaAttorney is null))
			{
				return Convert(request.NonMvbaAttorney, request.RepresentationType, request.Defendants, request.NonDefendantName);
			}

			return Convert(request.Attorney, request.Case, request.IncludeSignature);
		}
	}
}