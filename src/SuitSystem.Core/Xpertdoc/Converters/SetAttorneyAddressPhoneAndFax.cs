using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class SetAttorneyAddressPhoneAndFax : RequestHandler<SetAttorneyAddressPhoneAndFax.Request>
	{
		private readonly IMediator _mediator;


		[DebuggerStepThrough]
		public SetAttorneyAddressPhoneAndFax(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private void Set([CanBeNull] Jurisdiction attorneyJurisdiction, AttorneyModelForTemplates attorney, Attorney nonNullAttorney)
		{
			var branchOffice = attorneyJurisdiction?.BranchOffice;
			var useAttorneyOfficeAddress = branchOffice is null && !(nonNullAttorney.Office.MailingAddress is null);
			if (useAttorneyOfficeAddress)
			{
				var office = nonNullAttorney.Office;
				var officeMailingAddress = office.MailingAddress;
				attorney.Address = _mediator.Send(new ConvertToContactDetails.Request(officeMailingAddress)).Result;

				if (!(office.PhoneNumber is null) && office.PhoneNumber.IsValid())
				{
					attorney.Address.PhoneNumber = office.PhoneNumber.ToString();
				}
				else
				{
					attorney.Address.PhoneNumber = "";
				}

				if (!(office.FaxPhoneNumber is null) && office.FaxPhoneNumber.IsValid())
				{
					attorney.Address.FaxNumber = office.FaxPhoneNumber.ToString();
				}
				else
				{
					attorney.Address.FaxNumber = "";
				}
			}
			else
			{
				// use the branch office address
				attorney.Address = _mediator.Send(new ConvertToContactDetails.Request(branchOffice.MailingAddress, branchOffice.PhoneNumber, branchOffice.FaxPhoneNumber)).Result;
			}
			attorney.PhoneNumber = nonNullAttorney.Phone?.ToString() ?? "";
			attorney.FaxNumber = "";
        }

		protected override void Handle(Request request)
		{
			Set(request.AttorneyJurisdiction, request.Attorney, request.Source);
        }
        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Jurisdiction AttorneyJurisdiction { get; }
            public AttorneyModelForTemplates Attorney { get; }
            public Attorney Source { get; }

            public Request([CanBeNull] Jurisdiction attorneyJurisdiction, AttorneyModelForTemplates attorney, Attorney source)
            {
                AttorneyJurisdiction = attorneyJurisdiction;
                Attorney = attorney;
                Source = source;
            }
        }
    }
}