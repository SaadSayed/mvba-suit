using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Service.EnterpriseData
{
	namespace SuitSystem.Core.Service.EnterpriseData
	{
		public interface IHaveFieldsThatTheClientDoesNotHave : IHaveEnterprisePropertyAccountId
		{
			string Comments { get; }
			[CanBeNull]
			List<PropertyAccountHold> Holds { get; }
			[CanBeNull]
			List<PropertyAccountHistory> History { get; }
			[CanBeNull]
			Owner MvbaOwner { get; }
			Address MvbaSitusAddress{ get; }
			LegalInfo LegalInfo { get; }
			string LegalInfoSource { get; }
			string MvbaBankruptcyCaseNumber { get; }
			string BankruptcyInformationSource { get; }
			DateTime? MvbaJudgmentDate { get; }
			string MvbaSuitCauseNumber { get; }
			string SuitInformationSource { get; }
			string SitusAddressSource { get; }
		}
	}}