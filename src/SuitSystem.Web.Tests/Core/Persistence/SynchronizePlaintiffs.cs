using System;
using System.Linq;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Web.Tests.Core.Persistence
{
	[TestFixture]
	[Explicit]
	public class SynchronizePlaintiffs
	{
		private AddTractParties _partyUpdater;
		private IRepository _repository;
		private ISaveService _saveService;
		private IUnitOfWork _unitOfWork;

		[SetUp]
		public void BeforeEachTest()
		{
			_repository = IoCUtility.GetInstance<IRepository>();
			_saveService = IoCUtility.GetInstance<ISaveService>();
			_partyUpdater = IoCUtility.GetInstance<AddTractParties>();
			_unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
		}

		[TearDown]
		public void AfterEachTest()
		{
			if (!(_unitOfWork is null))
			{
				_unitOfWork.Dispose();
				_unitOfWork = null;
			}
		}

		[Test][Retry(2)]
		public void Synchronize()
		{
			var cases = _repository.GetAll<Case>().Where(x => x.SuitType == SuitType.Suit);
			foreach (var @case in cases)
			{
				Console.WriteLine("Processing Case {0}", @case.GetCaseNumber());
				var partiesToDelete = @case.Parties.Where(x => x.PartyType == SuitCaseEntityType.Plaintiff).ToList();
				foreach (var party in partiesToDelete)
				{
					_saveService.Delete<Party>(party.Id);
                    @case.Parties.Remove(party);
                }

				foreach (var tract in @case.Tracts)
				{
					_partyUpdater.Exec(tract, @case, @case.Parties.ToArray());
				}
				_unitOfWork.Commit();
			}
		}
	}
}