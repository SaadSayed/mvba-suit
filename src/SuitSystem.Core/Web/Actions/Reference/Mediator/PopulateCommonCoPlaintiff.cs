using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Collections;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateCommonCoPlaintiff : RequestHandler<PopulateCommonCoPlaintiff.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateCommonCoPlaintiff(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Alert Populate([NotNull] IHavePopulateCommonCoPlaintiffFields source, [NotNull] CommonCoPlaintiff coPlaintiff)
        {
            if (!source.IsValid<CommonCoPlaintiff>(out var alert))
            {
                return alert;
            }

            {
                var coPlaintiffType = _mediator.GetCoPlaintiffType(source.CoPlaintiffTypeId); // checked
                coPlaintiff.CoPlaintiffType = coPlaintiffType;
            }

            coPlaintiff.Name = source.Name;
            coPlaintiff.ScheduleDisplayType = ScheduleDisplayType.GetFor(source.ScheduleDisplayType); // checked
            coPlaintiff.ContactPersonName = source.ContactPersonName;
            coPlaintiff.ContactPersonTitle = source.ContactPersonTitle;
            coPlaintiff.IncludeInPetition = source.IncludeInPetition;
            coPlaintiff.IncludeInJudgment = source.IncludeInJudgment;
            coPlaintiff.IncludeInLetters = source.IncludeInLetters;
            coPlaintiff.Address = ConvertAddress(source) ?? new Address();

            // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
            if (!string.IsNullOrEmpty(source.PetitionLanguage))
            {
                // ReSharper disable once PossibleNullReferenceException
                coPlaintiff.PetitionLanguage = source.PetitionLanguage.Replace("\r\n", " ").Trim();
            }
            else
            {
                coPlaintiff.PetitionLanguage = "";
            }

            // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
            if (!string.IsNullOrEmpty(source.JudgmentLanguage))
            {
                // ReSharper disable once PossibleNullReferenceException
                coPlaintiff.JudgmentLanguage = source.JudgmentLanguage.Replace("\r\n", " ").Trim();
            }
            else
            {
                coPlaintiff.JudgmentLanguage = "";
            }


            var newCounties = source.CountyKeys.Count == 0
                ? new List<County>()
                : _repository.GetAll(new GetMultipleDomainEntitiesByKey<County>(source.CountyKeys));

            var collectionSynchronizer = new CollectionSynchronizer<County>(newCounties, coPlaintiff.Counties);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(coPlaintiff.Counties.Add);
            collectionSynchronizer.Removed.ForEach(x => coPlaintiff.Counties.Remove(x));

            return Alert.Empty();
        }

        [CanBeNull]
        private Address ConvertAddress([NotNull] IHavePopulateCommonCoPlaintiffFields source)
        {
            var address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;
            return address.Street is null && address.ZipCode is null ? null : address;
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.CommonCoPlaintiff);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] IHavePopulateCommonCoPlaintiffFields source, [NotNull] CommonCoPlaintiff commonCoPlaintiff)
            {
                Source = source;
                CommonCoPlaintiff = commonCoPlaintiff;
            }

            [NotNull]
            public IHavePopulateCommonCoPlaintiffFields Source { get; }
            [NotNull]
            public CommonCoPlaintiff CommonCoPlaintiff { get; }
        }
    }
}