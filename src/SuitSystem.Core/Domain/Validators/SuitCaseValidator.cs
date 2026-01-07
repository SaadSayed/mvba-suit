using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Validators;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Validators
{
	public sealed class ValidateSuitCaseRequest : INotification
	{
		public Case Case { get; }
		public Notification Notification { get; }

		public ValidateSuitCaseRequest(Case @case, Notification notification)
		{
			Case = @case;
			Notification = notification;
		}
	}

	[UsedImplicitly]
	public sealed class SuitCaseFileDateValidator : NotificationHandler<ValidateSuitCaseRequest>
	{
		public const string MissingCauseNumberAndCourtNumberMessage =
			"When Date Filed is entered, Cause Number and Court Number cannot be blank";

		public const string MissingCauseNumberMessage = "When Date Filed is entered, Cause Number cannot be blank";
		public const string MissingCourtNumberMessage = "When Date Filed is entered, Court Number cannot be blank";
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitCaseFileDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(Case @case)
		{
			if (@case.FileDate.HasValue)
			{
				var missingCauseNumber = @case.CauseNumber is null;
				var missingCourtNumber = @case.FilingCourt is null;
				if (missingCauseNumber && missingCourtNumber)
				{
					return Notification.ErrorFor(MissingCauseNumberAndCourtNumberMessage);
				}
				if (missingCauseNumber)
				{
					return Notification.ErrorFor(MissingCauseNumberMessage);
				}
				if (missingCourtNumber)
				{
					return Notification.ErrorFor(MissingCourtNumberMessage);
				}
			}

			return _mediator.Send(new ValidateNullableDate.Request(@case.FileDate, "Date Filed")).Result;
		}

		protected override void Handle(ValidateSuitCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.Case));
		}
	}

	[UsedImplicitly]
	public sealed class SuitCaseLatestPetitionAmendFileDateValidator : NotificationHandler<ValidateSuitCaseRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitCaseLatestPetitionAmendFileDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(Case @case)
		{
			return _mediator.Send(new ValidateNullableDate.Request(@case.LatestPetitionAmendFileDate, "Latest Petition Amended Date Filed")).Result;
		}

		protected override void Handle(ValidateSuitCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.Case));
		}
	}
	[UsedImplicitly]
	public sealed class SuitCaseLatestInterventionAmendFileDateValidator : NotificationHandler<ValidateSuitCaseRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitCaseLatestInterventionAmendFileDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(Case @case)
		{
			return _mediator.Send(new ValidateNullableDate.Request(@case.LatestInterventionAmendFileDate, "Latest Intervention Amended Date Filed")).Result;
		}

		protected override void Handle(ValidateSuitCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.Case));
		}
	}

	[UsedImplicitly]
	public sealed class SuitCaseAttorneysShouldNotMatchValidator : NotificationHandler<ValidateSuitCaseRequest>
	{
		private static Notification Validate(Case @case)
		{
			if (@case.SecondaryAttorney is null)
			{
				return Notification.Empty;
			}
			if (@case.SigningAttorney is null)
			{
				// this required field is resolved elsewhere
				return Notification.Empty;
			}
			if (@case.SecondaryAttorney.Id != @case.SigningAttorney.Id)
			{
				return Notification.Empty;
			}
			return Notification.ErrorFor("The signing attorney and secondary attorney cannot be the same person.");
		}

		protected override void Handle(ValidateSuitCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.Case));
		}
	}

	[UsedImplicitly]
	public sealed class SuitCaseJudgmentDateValidator : NotificationHandler<ValidateSuitCaseRequest>
	{
		public const string MissingDateFiledMessage = "Date Filed cannot be blank when there is a Judgment Date";
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitCaseJudgmentDateValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification Validate(Case @case)
		{
			if (@case.HasJudgment && !@case.FileDate.HasValue)
			{
				return Notification.ErrorFor(MissingDateFiledMessage);
			}

			return _mediator.Send(new ValidateNullableDate.Request(@case.JudgmentDate, "Judgment Date")).Result;
		}

		protected override void Handle(ValidateSuitCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.Case));
		}
	}

	[UsedImplicitly]
	public sealed class CountyCannotBeChangedWhenASuitCaseIsInSale : NotificationHandler<ValidateSuitCaseRequest>
	{
		public const string CountyCannotBeChangedWhenCaseIsInSaleMessage = "Filing county cannot be changed as the case is in one or more sale(s): {0}";

		private static Notification Validate(Case @case)
		{
			if (@case.SaleCases.Any(x => x.Sale.County != @case.FilingCounty))
			{
				var saleNames = @case.SaleCases.Select(sale => sale.Sale.SearchName).ToList().CombineAsEnglishSentence();
				return Notification.ErrorFor(CountyCannotBeChangedWhenCaseIsInSaleMessage, saleNames);
			}
			return Notification.Empty;
		}

		protected override void Handle(ValidateSuitCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.Case));
		}
	}

	[UsedImplicitly]
	public sealed class SuitCaseCauseNumberValidator : NotificationHandler<ValidateSuitCaseRequest>
	{
		public const string MissingCourtNumberMessage = "When Cause Number is entered, Court Number cannot be blank";

		private const string MissingFileDateAndCourtNumberMessage = "When Cause Number is entered, Date Filed and Court Number cannot be blank";

		private const string MissingFileDateMessage = "When Cause Number is entered, Date Filed cannot be blank";

		private static Notification Validate(Case @case)
		{
			if (!(@case.CauseNumber is null))
			{
				var missingFileDate = !@case.FileDate.HasValue;
				var missingCourtNumber = @case.FilingCourt is null;
				if (missingFileDate && missingCourtNumber)
				{
					return Notification.ErrorFor(MissingFileDateAndCourtNumberMessage);
				}
				if (missingFileDate)
				{
					return Notification.ErrorFor(MissingFileDateMessage);
				}
				if (missingCourtNumber)
				{
					return Notification.ErrorFor(MissingCourtNumberMessage);
				}
			}
			return Notification.Empty;
		}

		protected override void Handle(ValidateSuitCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.Case));
		}
	}

	[UsedImplicitly]
	public sealed class JudgmentDateCannotBeRemovedIfSuitCaseIsInSaleValidator : NotificationHandler<ValidateSuitCaseRequest>
	{
		public const string JudgmentDateCannotBeRemovedIfCaseIsInSaleErrorMessage = "Judgment date cannot be removed as the case is in one or more sales: {0}";

		private static Notification Validate(Case @case)
		{
			if (!@case.HasJudgment && @case.Tracts.SelectMany(x => x.SaleTracts).Any(x => x.Status != TractSaleStatus.Withdrawn))
			{
				return Notification.ErrorFor(JudgmentDateCannotBeRemovedIfCaseIsInSaleErrorMessage, @case.SaleCases.Select(x => x.Sale.SearchName).ToList().CombineAsEnglishSentence());
			}
			return Notification.Empty;
		}

		protected override void Handle(ValidateSuitCaseRequest notification)
		{
			notification.Notification.Add(Validate(notification.Case));
		}
	}

	public sealed class SuitCaseValidator : NotificationHandler<ValidateDomainEntityRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitCaseValidator(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void Validate(DomainEntity entity, Notification notification)
		{
			if (!(entity is Case @case))
			{
				return;
			}

			_mediator.Publish(new ValidateSuitCaseRequest(@case, notification)).Wait();
		}
		protected override void Handle(ValidateDomainEntityRequest notification)
		{
			Validate(notification.DomainEntity, notification.Notification);
		}
	}
}