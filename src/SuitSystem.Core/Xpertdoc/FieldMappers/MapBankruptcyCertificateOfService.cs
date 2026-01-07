using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

using IEnumerableTExtensions = System.Collections.Generic.IEnumerableTExtensions;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapBankruptcyCertificateOfService : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapBankruptcyCertificateOfService(
		    IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveBankruptcyCertificateOfService t, SelectedData selectedData)
		{
			var attorneys = _mediator.Send(new ConvertToBankruptcyAttorneyModelForTemplatesList.Request(selectedData.BankruptcyCase)).Result;

			var partiesForCertificateOfService = attorneys
				.Select(x =>
				{
					var formattedAddress = x.FormattedAddress;
					return string.Join(", ", new[] { x.Name, x.FirmName, formattedAddress }.Where(y => !string.IsNullOrEmpty(y)));
				})
				.Join("; ");
			if (!(selectedData.BankruptcyCase.Trustee is null))
			{
				var trustee = _mediator.Send(new ConvertToParticipantModelForTemplates.Request(selectedData.BankruptcyCase.Trustee)).Result;

				var trusteeInfo = trustee.Name + (trustee.FormattedAddress.Length > 0 ? ", " + trustee.FormattedAddress : "");
				partiesForCertificateOfService = IEnumerableTExtensions.IsNullOrEmpty(partiesForCertificateOfService) ? "" : partiesForCertificateOfService + "; ";
				partiesForCertificateOfService += trusteeInfo;
			}

			var bankruptcyCaseCourt = selectedData.BankruptcyCase.Court;
			if (bankruptcyCaseCourt.State == State.Texas && bankruptcyCaseCourt.District == "Western")
			{
				var debtorLanguage = GetDebtorLanguage(selectedData.BankruptcyCase.Debtors);

				t.DebtorServiceLanguage = debtorLanguage;
			}
			else
			{
				t.DebtorServiceLanguage = "";
			}

			t.PartiesForCertificateOfService = partiesForCertificateOfService;
			t.ServiceTypes = selectedData.BankruptcyCase.Attorneys.Where(x=>!(x.ServiceType is null)).Select(x => x.ServiceType).Concat(selectedData.BankruptcyCase.Trustee is null ? Array.Empty<BankruptcyServiceType>() : new[] { selectedData.BankruptcyCase.Trustee.ServiceType }).Distinct().Select(x => x.Description).ToList().CombineAsEnglishSentence(", ", " or ");
		}

		public static string GetDebtorLanguage(IEnumerable<Participant> debtors)
		{
			var debtorsGroupedByAddress = debtors
				.Where(x=>x.Address?.FormatUsingSeparator(" ").Length > 0)
				.Where(x=>!x.Attorneys.Any(y=>y.IsProSe))
				.GroupBy(x => x.Address??new Address())
				.ToList();
			var debtorLanguage = "";
			if (debtorsGroupedByAddress.Any())
			{
				debtorLanguage = debtorsGroupedByAddress
					                 .Select(x =>
					                 {
						                 var formattedAddress = x.Key.FormatUsingSeparator(" ");
						                 return x.Select(y => y.Name).ToList().CombineAsEnglishSentence() + (formattedAddress.Length > 0 ? ", " + formattedAddress : "");
					                 })
					                 .ToList().CombineAsEnglishSentence()
				                 + " by " + BankruptcyServiceType.Mail.Description;
			}

			return debtorLanguage;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveBankruptcyCertificateOfService;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.SelectedData);
		}
	}
}