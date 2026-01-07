using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Tests.Dataload.CaseIndexer
{
    [TestFixture]
    public class When_asked_to_UpdateIndex : DataloadTestBase
    {
        [Test, Retry(2)]
        public void Given_tracts_in_more_than_10_suits_change_at_once__should_save_tract_changes_to_ravendb()
        {
            // ------------- setup cases and tracts

            nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);

            var items = new List<DomainEntity>();
            foreach (var _ in Enumerable.Range(1, 100))
            {
                var (@case, tract) = CreateCaseAndTract();
                items.Add(@case);
                items.Add(tract);
            }

            // ------------- make changes

            var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
            var repository = IoCUtility.GetInstance<IRepository>();

            foreach (var item in items)
            {
                if (!(item is Tract tract))
                {
                    continue;
                }

                tract.AccountNumber = "U-571-"+tract.AccountNumber;
                repository.Save(tract);
                repository.Save(tract.Case);
            }

            unitOfWork.Commit();

            // ------------- check the changes

            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            foreach (var item in items)
            {
                if (!(item is Tract tract))
                {
                    continue;
                }

                using (var session = ravenDbRepository.OpenSessionForQuery)
                {
                    var ravenTract = session.Load<RavenSuitCaseTract>(RavenSuitCaseTract.GetRavenId(tract.Id).ToFullyQualifiedRavenDbId<RavenSuitCaseTract>());
                    ravenTract.AccountNumber.ShouldStartWith("U-571-");
                }
            }
        }

        private static Tuple<Case, Tract> CreateCaseAndTract()
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            var repository = IoCUtility.GetInstance<IRepository>();
            var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();

            var @case = new Case
            {
                ControlNumber = mediator.Send(new GetNewControlNumber.Request()).Result,
                SuitType = SuitType.Suit,
                DateCreated = DateTime.Now
            };
            repository.Save(@case);

            var tract = new Tract
            {
                Case = @case,
                AccountNumber = Guid.NewGuid().ToString()
            };
            repository.Save(tract);
            @case.Tracts.Add(tract);

            unitOfWork.Commit();

            return new Tuple<Case, Tract>(@case, tract);
        }
    }
}