using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Pacer
{
	[UsedImplicitly]
	public sealed class MapPacerDataRequest : INotification
	{
		public BankruptcyCase BankruptcyCase { get; }
		public PacerDataGroup Group { get; }
		public bool KeepPartialCourt { get; }
		public bool AnyMatched { get; set; }

		[DebuggerStepThrough]
		public MapPacerDataRequest(BankruptcyCase bankruptcyCase, PacerDataGroup group, bool keepPartialCourt)
		{
			BankruptcyCase = bankruptcyCase;
			Group = group;
			KeepPartialCourt = keepPartialCourt;
		}
	}
}