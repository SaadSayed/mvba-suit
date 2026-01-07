using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Domain
{
    [DomainEntityUIDescription("Co-Plaintiff Amount")]
    // ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
    public class TractCoPlaintiffAmount : DomainEntity<TractCoPlaintiffAmount>, ICanSetTractCoPlaintiff
    {
        private decimal? _currentTotalDue;
        public virtual decimal BaseAmount { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public virtual decimal CollectionFee { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual CommonCoPlaintiffAmountType CommonCoPlaintiffAmountType { get; set; } = null; // not null in the db
        public virtual decimal CurrentTotalDue
        {
            get 
            {
                if (_currentTotalDue is null)
                {
                    var mediator = IoCUtility.GetInstance<IMediator>();
                    mediator.Send(new UpdateTractCoPlaintiffAmountCurrentTotalDues.Request(new []{this}, mediator.CurrentTaxCalculationDate()));
                }

                return _currentTotalDue ?? 0m;
            }
            set => _currentTotalDue = value;
        }
        [RequiresNonNullValueForPersistence]
        public virtual DateTime DelinquencyDate { get; set; }
        public virtual DateTime? DueDate { get; set; }
        public virtual decimal InterestDue { get; set; }
        public virtual decimal NextTotalDue { get; set; }
        public virtual decimal PenaltyDue { get; set; }

        [NaturalKey]
        [RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
        public virtual int Year { get; set; }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual TractCoPlaintiff TractCoPlaintiff { get; set; } = null; // not null in the db
    }
}