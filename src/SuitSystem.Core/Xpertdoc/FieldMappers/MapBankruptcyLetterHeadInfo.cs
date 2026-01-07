using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapBankruptcyLetterHeadInfo : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapBankruptcyLetterHeadInfo(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveBankruptcyLetterHeadInfo t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var claimant = selectedData.Claimant ?? selectedData.Claimants.FirstOrDefault();
			var jurisdiction = claimant?.Jurisdiction;
            // ReSharper disable UseObjectOrCollectionInitializer
            t.LetterHeadInfo = new LetterHeadInfoModelForTemplates();
            // ReSharper restore UseObjectOrCollectionInitializer
            t.LetterHeadInfo.LetterDate = templateData.LetterDate ?? _mediator.CurrentDateTime();
			t.LetterHeadInfo.LetterHeadOfficeAddress = new Address
			{
				Street = SystemDefaults.CompanyMailingAddressStreet,
				City = SystemDefaults.CompanyMailingAddressCity,
				State = State.GetFor(SystemDefaults.DefaultStateCode),
				ZipCode = SystemDefaults.CompanyMailingAddressZipCode
			}.ToLetterAddress();
			t.LetterHeadInfo.Name = jurisdiction?.PlaintiffLongName;
			t.LetterHeadInfo.Address = _mediator.Send(new ConvertToContactDetails.Request(jurisdiction?.MailingAddress)).Result;
			var signingAttorney = templateData.SigningAttorney;
			t.LetterHeadInfo.AttorneyEmail = signingAttorney?.EmailAddress;
			t.LetterHeadInfo.AttorneyName = signingAttorney?.Signature;
			t.LetterHeadInfo.AttorneyPhone = signingAttorney?.Phone?.ToString() ?? "";
			t.LetterHeadInfo.LetterHeadOfficeFax = SystemDefaults.CompanyFax;
			t.LetterHeadInfo.TaxCollectorName = jurisdiction?.TaxCollectorName;
			t.LetterHeadInfo.TaxCollectorTitle = jurisdiction?.TaxCollectorTitle;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveBankruptcyLetterHeadInfo;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.TemplateData, notification.SelectedData);
		}
	}
}