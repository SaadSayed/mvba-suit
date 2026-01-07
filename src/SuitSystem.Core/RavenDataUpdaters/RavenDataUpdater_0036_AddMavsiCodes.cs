using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0036_AddMavsiCodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;
        private static readonly string JurisdictionCode = "L056";

        [System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0036_AddMavsiCodes(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name+" starts...");

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
                var subjurisdictionCodes = GetSubjurisdictionCodes().ToList();
                var holdCodes = GetHoldCodes().ToList();
                var propertyTypeCodes = GetPropertyTypeCodes().ToList();
                var paidIndicatorCodes = GetPaidIndicatorCodes().ToList();
                var map = new JurisdictionDataloadMappingCodes
                {
                    JurisdictionKey = JurisdictionCode,
                    SubjurisdictionMappingCodes = subjurisdictionCodes,
                    HoldMappingCodes = holdCodes,
                    PropertyTypeMappingCodes = propertyTypeCodes,
                    PaidIndicatorCodes = paidIndicatorCodes,
                };

                session.Store(map);

                session.SaveChanges("initialize jurisdiction dataload mapping codes");
			}

			Console.WriteLine("ends...");
		}


		private static IEnumerable<DataloadMappingCode> GetPaidIndicatorCodes()
        {
            return new List<DataloadMappingCode>();
        }


		private static IEnumerable<DataloadMappingCode> GetSubjurisdictionCodes()
		{
		   return new[] 
		   {
				new DataloadMappingCode{JurisdictionKey = JurisdictionCode, TheirCode = "02", OurCode = "AAA"}
		   };
		}

		private static IEnumerable<DataloadMappingCode> GetHoldCodes()
        {
            return new List<DataloadMappingCode>();
		}

		private static IEnumerable<DataloadMappingCode> GetPropertyTypeCodes()
        {
            var list = new[]
            {
                new DataloadMappingCode { JurisdictionKey = JurisdictionCode, TheirCode = "1", OurCode = PropertyAccountType.Real.DataloadFileCode },
                new DataloadMappingCode { JurisdictionKey = JurisdictionCode, TheirCode = "2", OurCode = PropertyAccountType.Real.DataloadFileCode },
                new DataloadMappingCode { JurisdictionKey = JurisdictionCode, TheirCode = "4", OurCode = PropertyAccountType.Oil.DataloadFileCode },
                new DataloadMappingCode { JurisdictionKey = JurisdictionCode, TheirCode = "5", OurCode = PropertyAccountType.Other.DataloadFileCode },
                new DataloadMappingCode { JurisdictionKey = JurisdictionCode, TheirCode = "6", OurCode = PropertyAccountType.Other.DataloadFileCode },
                new DataloadMappingCode { JurisdictionKey = JurisdictionCode, TheirCode = "8", OurCode = PropertyAccountType.Other.DataloadFileCode },
            };
            return list;
        }
		public bool CanBeReRun => false;
	}
}