// using System;
// using System.Collections.Generic;
// using System.Linq;
//
// using JetBrains.Annotations;
//
// using MediatR;
//
// using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
// using SuitSystem.Core.Extensions;
// using SuitSystem.Core.Infrastructure.Messaging;
// using SuitSystem.Core.Persistence.RavenDb;
// using SuitSystem.Core.Service.EnterpriseData;
//
// namespace SuitSystem.Core.RavenDataUpdaters
// {
// 	[UsedImplicitly]
// 	public class RavenDataUpdater_0070_SetDateAddedOnAccountsWherePossible : IRavenDataUpdater
// 	{
// 		private readonly IMediator _mediator;
// 		private readonly IRavenDbRepository _ravenDbRepository;
//
// 		[System.Diagnostics.DebuggerStepThrough]
// 		public RavenDataUpdater_0070_SetDateAddedOnAccountsWherePossible(
// 			IRavenDbRepository ravenDbRepository,
// 			IMediator mediator)
// 		{
// 			_ravenDbRepository = ravenDbRepository;
// 			_mediator = mediator;
// 		}
//
// 		public bool CanBeReRun => false;
//
// 		public void Update()
// 		{
// 			Console.WriteLine(GetType().Name + " starts...");
//
// 			var jurisdictions = _mediator.GetAllJurisdictions().Where(x => !x.Inactive);
// 			var numUpdated = 0;
// 			foreach (var jurisdiction in jurisdictions)
// 			{
// 				List<EnterprisePropertyAccount> items;
// 				using (var session = _ravenDbRepository.OpenSessionForQuery)
//                 {
//                     var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
//                         .Where(x => x.JurisdictionKey == jurisdiction.Key);
// 					items = session.GetAllFrom(query)
// 						.ToList();
// 				}
//
// 				using (var session = _ravenDbRepository.OpenSessionForUpdate)
// 				{
// 					session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout: false);
// 					foreach (var item in items)
//                     {
//                         var oldestDate = TryGetOldestDate(item);
//                         if (oldestDate is null)
//                         {
//                             continue;
//                         }
//
//                         item.DateAdded = oldestDate.Item1;
//                         numUpdated++;
// 						session.Store(item);
// 					}
//
// 					session.SaveChanges("set account DateAdded");
// 				}
// 			}
//
// 			Console.WriteLine("Updated "+numUpdated+" accounts.");
// 			Console.WriteLine(GetType().Name + " ends...");
// 		}
//
//         [CanBeNull]
//         private static Tuple<DateTime, string> TryGetOldestDate(EnterprisePropertyAccount item)
//         {
//             var allDates = TryGetDates(item);
//             if (!allDates.Any())
//             {
//                 return null;
//             }
//
//             var oldestDate = allDates.First();
//             return oldestDate;
//         }
//
//         private static IList<Tuple<DateTime, string>> TryGetDates(EnterprisePropertyAccount item)
//         {
//             if (item.DateAdded.HasValue)
//             {
//                 return new List<Tuple<DateTime, string>>();
//             }
//
//             if (!item.History.Any())
//             {
//                 return new List<Tuple<DateTime, string>>();
//             }
//
//             var eventDates = item.History
//                 .Where(x => x.EventDate.HasValue)
//                 .Select(x => new Tuple<DateTime, string>(x.EventDate.Value, "History Event Date"))
//                 .ToList();
//
//             var addressDates = item.History
//                 .Where(x => PropertyAccountHistoryType.GetFor(x.TypeCode) == PropertyAccountHistoryType.AddressHistory)
//                 .Where(x => !(x.OwnerDetails?.Address?.AddressAddDate is null))
//                 .Select(x => new Tuple<DateTime, string>(x.OwnerDetails.Address.AddressAddDate.Value, "Address Add Date"))
//                 .ToList();
//
//             var allDates = eventDates.Concat(addressDates).OrderBy(x => x.Item1).ToList();
//             return allDates;
//         }
//     }
// }