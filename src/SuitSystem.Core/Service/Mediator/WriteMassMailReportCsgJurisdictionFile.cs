using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class WriteMassMailReportCsgJurisdictionFile : RequestHandler<WriteMassMailReportCsgJurisdictionFile.Request, Tuple<string, Notification>>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public WriteMassMailReportCsgJurisdictionFile(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Tuple<string, Notification>>
		{
			public Request(DateTime fileNameDateTime, Jurisdiction jurisdiction, string outputDirectory, RavenWorkOrder workOrder)
			{
				FileNameDateTime = fileNameDateTime;
				Jurisdiction = jurisdiction;
				OutputDirectory = outputDirectory;
				WorkOrder = workOrder;
			}

			public DateTime FileNameDateTime { get; }
			public Jurisdiction Jurisdiction { get; }
			public string OutputDirectory { get; }
			public RavenWorkOrder WorkOrder { get; }
		}

		protected override Tuple<string, Notification> Handle(Request request)
		{
			return WriteJurisdictionFile(request.FileNameDateTime, request.OutputDirectory, request.Jurisdiction, request.WorkOrder);
		}

		private Tuple<string, Notification> WriteJurisdictionFile(DateTime fileNameDateTime, string outputDirectory, Jurisdiction jurisdiction, RavenWorkOrder ravenWorkOrder)
		{
			var orderedColumns = MassMailReportJurisdictionFileColumn.GetAll().OrderBy(y => y.ColumnOrder).ToList();
			var values = orderedColumns.Select(y => y.GetValue(jurisdiction, ravenWorkOrder)).ToArray();
			var headers = orderedColumns.Select(x => x.Key).ToArray();
			var record = new Record(values, headers);
			var records = new[] { record };

			var fileName = "MassMail_" + jurisdiction.JurisdictionCode + "_" + fileNameDateTime.DisplayAs_19760923_UNDERSCORE_211532() + "__Jurisdiction.CSG.txt";
			var filePath = Path.Combine(outputDirectory, fileName);
			var notification = _mediator.WritePipeDelimitedFile(records, true, filePath);
			if (!notification.IsValid)
			{
				return new Tuple<string, Notification>(null, notification);
			}
			return new Tuple<string, Notification>(filePath, Notification.Empty);
		}

		public class MassMailReportJurisdictionFileColumn : NamedConstant<MassMailReportJurisdictionFileColumn>
		{
			public static readonly MassMailReportJurisdictionFileColumn JurisdictionCode = new MassMailReportJurisdictionFileColumn("JURISDICTION_CODE", 1, (j, w) => j.JurisdictionCode);
			public static readonly MassMailReportJurisdictionFileColumn Name = new MassMailReportJurisdictionFileColumn("NAME", 2, (j, w) => j.ContractLongName);
			public static readonly MassMailReportJurisdictionFileColumn AddressInfo = new MassMailReportJurisdictionFileColumn("ADDRESS_INFO", 3, (j, w) => w.ReturnAddress?.CareOf.EmptyToNull()??j.MailingAddress?.CareOf ?? "");
			public static readonly MassMailReportJurisdictionFileColumn Street = new MassMailReportJurisdictionFileColumn("STREET", 4, (j, w) => w.ReturnAddress is null ? "" : w.ReturnAddress.Street);
			public static readonly MassMailReportJurisdictionFileColumn City = new MassMailReportJurisdictionFileColumn("CITY", 5, (j, w) => w.ReturnAddress is null ? "" : w.ReturnAddress.City);
			public static readonly MassMailReportJurisdictionFileColumn State = new MassMailReportJurisdictionFileColumn("STATE", 6, (j, w) => (w.ReturnAddress is null ? "" : w.ReturnAddress.State?.StateCode ?? "").ToUpper());
			public static readonly MassMailReportJurisdictionFileColumn ZipCode = new MassMailReportJurisdictionFileColumn("ZIPCODE", 7, (j, w) => w.ReturnAddress is null ? "" : w.ReturnAddress.ZipCode);
			public static readonly MassMailReportJurisdictionFileColumn ZipPlus = new MassMailReportJurisdictionFileColumn("ZIPPLUS", 8, (j, w) => w.ReturnAddress is null ? "" : w.ReturnAddress.ZipPlus);
			public static readonly MassMailReportJurisdictionFileColumn DeliveryPoint = new MassMailReportJurisdictionFileColumn("DELIVERY_POINT", 9, (j, w) => w.DeliveryPoint);
			public static readonly MassMailReportJurisdictionFileColumn CheckDigit = new MassMailReportJurisdictionFileColumn("CHECK_DIGIT", 10, (j, w) => w.CheckDigit);
			public static readonly MassMailReportJurisdictionFileColumn BranchStreet = new MassMailReportJurisdictionFileColumn("BRANCH_STREET", 11, (j, w) => w.LetterHeadAddress is null ? "" : w.LetterHeadAddress.Street);
			public static readonly MassMailReportJurisdictionFileColumn BranchCity = new MassMailReportJurisdictionFileColumn("BRANCH_CITY", 12, (j, w) => w.LetterHeadAddress is null ? "" : w.LetterHeadAddress.City);
			public static readonly MassMailReportJurisdictionFileColumn BranchState = new MassMailReportJurisdictionFileColumn("BRANCH_STATE", 13, (j, w) => (w.LetterHeadAddress is null ? "" : w.LetterHeadAddress.State?.StateCode ?? "").ToUpper());
			public static readonly MassMailReportJurisdictionFileColumn BranchZipCode = new MassMailReportJurisdictionFileColumn("BRANCH_ZIPCODE", 14, (j, w) => w.LetterHeadAddress is null ? "" : w.LetterHeadAddress.ZipCode);
			public static readonly MassMailReportJurisdictionFileColumn BranchZipPlus = new MassMailReportJurisdictionFileColumn("BRANCH_ZIPPLUS", 15, (j, w) => w.LetterHeadAddress is null ? "" : w.LetterHeadAddress.ZipPlus);
			public static readonly MassMailReportJurisdictionFileColumn LetterName = new MassMailReportJurisdictionFileColumn("LETTER_NAME", 16, (j, w) => w.LetterName);
			public static readonly MassMailReportJurisdictionFileColumn PayName = new MassMailReportJurisdictionFileColumn("PAY_NAME", 17, (j, w) => w.PayName);
			public static readonly MassMailReportJurisdictionFileColumn Phone = new MassMailReportJurisdictionFileColumn("PHONE", 18, (j, w) => w.LetterPhone);
			public static readonly MassMailReportJurisdictionFileColumn CreditCardStatement = new MassMailReportJurisdictionFileColumn("CREDIT_CARD_STMT", 19, (j, w) => w.CreditCardStatement?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim());
			// ReSharper disable once StringLiteralTypo
			public static readonly MassMailReportJurisdictionFileColumn PayInPersonStatement = new MassMailReportJurisdictionFileColumn("PAY_IN_PRESON_STMT" /*sic*/, 20, (j, w) => w.PayInPersonStatement?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim());
			public static readonly MassMailReportJurisdictionFileColumn SpecialParagraph1 = new MassMailReportJurisdictionFileColumn("SPECIAL_PARA_1", 21, (j, w) => w.SpecialParagraph1?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim());
			public static readonly MassMailReportJurisdictionFileColumn SpecialParagraph2 = new MassMailReportJurisdictionFileColumn("SPECIAL_PARA_2", 22, (j, w) => w.SpecialParagraph2?.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim());

			private MassMailReportJurisdictionFileColumn(string key, int columnOrder, Func<Jurisdiction, RavenWorkOrder, string> getValue)
			{
				ColumnOrder = columnOrder;
				GetValue = getValue;
				Add(key, this);
			}

			public int ColumnOrder { get; }
			public Func<Jurisdiction, RavenWorkOrder, string> GetValue { get; }
		}
	}
}