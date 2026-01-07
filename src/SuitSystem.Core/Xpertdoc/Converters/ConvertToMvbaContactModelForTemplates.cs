using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToMvbaContactModelForTemplates : RequestHandler<ConvertToMvbaContactModelForTemplates.Request, MvbaContactModelForTemplates>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<MvbaContactModelForTemplates>
		{
			[NotNull]
			public Jurisdiction Jurisdiction { get; }

			public Request([NotNull] Jurisdiction jurisdiction)
			{
				Jurisdiction = jurisdiction;
			}
		}
		public static MvbaContactModelForTemplates Convert(Jurisdiction jurisdiction)
		{
			return new MvbaContactModelForTemplates
				       {
					       ContactOfficeName = jurisdiction.SuitContactOffice?.MailingAddress.City,
					       ContactPerson = jurisdiction.MvbaContactPerson,
					       HasContactPerson = !string.IsNullOrEmpty(jurisdiction.MvbaContactPerson),
					       ContactPhone = (jurisdiction.SuitAlternatePhone ?? jurisdiction.SuitContactOffice?.PhoneNumber)?.ToString() ?? "",
					       BranchOfficeContactPhone = jurisdiction.BranchOffice?.PhoneNumber.ToString() ?? ""
				       };
		}

		protected override MvbaContactModelForTemplates Handle(Request request)
		{
			return Convert(request.Jurisdiction);
		}
	}
}