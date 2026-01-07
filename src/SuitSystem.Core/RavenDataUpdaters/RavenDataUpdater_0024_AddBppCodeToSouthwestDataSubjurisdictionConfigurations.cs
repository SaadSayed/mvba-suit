using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0024_AddBppCodeToSouthwestDataSubjurisdictionConfigurations : IRavenDataUpdater
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0024_AddBppCodeToSouthwestDataSubjurisdictionConfigurations(
			IRavenDbRepository ravenDbRepository,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_mediator = mediator;
		}

		public bool CanBeReRun => false;

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts...");

			var southwestDataJurisdictionKeys = new HashSet<string>(new []{"L030","L077AD","L102","L102AD","L165AD","L195AD","L200","L215"});

			var jurisdictions = _mediator.GetAllJurisdictions().Where(x => !x.Inactive);
			var numUpdated = 0;
			foreach (var jurisdiction in jurisdictions)
			{

				if (!southwestDataJurisdictionKeys.Contains(jurisdiction.Key))
				{
					continue;
				}
				var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(jurisdiction.Key);

                if (jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes is null || jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Count ==0)
				{
					continue;
				}

				foreach (var config in jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes)
				{
					config.OurOtherCode = "BPP";
				}

				if (jurisdiction.Key == "L102AD")
				{
					UpdateL102(jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes);
				}

				if (jurisdiction.Key == "L165AD")
				{
					UpdateL165AD(jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes);
				}


				using (var session = _ravenDbRepository.OpenSessionForUpdate)
				{
					numUpdated++;
					session.Store(jurisdictionDataloadMappingCodes);

					session.SaveChanges("add bpp codes to southwest data configurations");
				}
			}

			Console.WriteLine("Updated "+numUpdated+" jurisdictions.");
			Console.WriteLine(GetType().Name + " ends...");
		}

		private static void UpdateL102(IEnumerable<DataloadMappingCode> subjurisdictionMappingCodes)
		{
			foreach (var mapping in subjurisdictionMappingCodes)
			{
				var code = "BPP";
				switch (mapping.TheirCode)
				{
					case "12":
						code = "CP3";
						break;
					case "13":
					case "13-RBK":
						code = "CP1";
						break;
					case "14":
						code = "CP2";
						break;
					case "16":
						code = "CP6";
						break;
					case "34":
					case "34-RBK":
						code = "SP5";
						break;
					case "35":
						code = "SP1";
						break;
					case "36":
					case "36-RBK":
						code = "SP2";
						break;
					case "37":
						code = "SP3";
						break;
					case "42":
					case "42-RB":
					case "42-RBK":
						code = "SP4";
						break;
				}

				mapping.OurOtherCode = code;
			}
		}
		private static void UpdateL165AD(IEnumerable<DataloadMappingCode> subjurisdictionMappingCodes)
		{
			foreach (var mapping in subjurisdictionMappingCodes)
			{
				var code = "BPP";
				switch (mapping.TheirCode)
				{
					case "CTM":
					case "CTM-R":
					case "CTM-RBK":
						code = "CP1";
						break;
					case "SCM":
					case "SCM-R":
					case "SCM-RBK":
						code = "SP1";
						break;
					case "HOS":
					case "HOS-R":
					case "HOS-RBK":
						code = "HP1";
						break;
					case "RDC":
					case "RDC-R":
					case "RDC-RBK":
						code = "RP1";
						break;
				}

				mapping.OurOtherCode = code;
			}
		}
	}
}