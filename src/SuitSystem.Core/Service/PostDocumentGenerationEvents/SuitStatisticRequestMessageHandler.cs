using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;
using MvbaCore.Services;

using NHibernate.Exceptions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Service.PostDocumentGenerationEvents
{
	[UsedImplicitly]
	public class SuitStatisticRequestMessageHandler : IMessageHandler
	{
		private readonly IFileSystemService _fileSystemService;
		private readonly IRepository _repository;
		private readonly IStatisticCreator _statisticCreator;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitStatisticRequestMessageHandler(
			IUnitOfWork unitOfWork,
			IStatisticCreator statisticCreator,
			IRepository repository,
			IFileSystemService fileSystemService,
			IMediator mediator)
		{
			_unitOfWork = unitOfWork;
			_statisticCreator = statisticCreator;
			_repository = repository;
			_fileSystemService = fileSystemService;
			_mediator = mediator;
		}

		public bool CanHandle(MessageRequest messageRequest)
		{
			return messageRequest.Priority == (int)MessagePriority.SuitStatisticRecord;
		}

		public Tuple<bool?,Notification> Handle(MessageRequest header, string dataFilePath)
		{
			try
			{
				using (var stream = _fileSystemService.OpenRead(dataFilePath))
				{
					var request = JsonReaderWriter.DeserializeFromJsonStream<SuitStatisticRequest>(stream);
					if (_repository.ExecuteScalar(new CountCasesWithIdScalarQuery(request.CaseId)) == 0)
					{
						return new Tuple<bool?,Notification>(null, Notification.Empty);
					}

					var result = Execute(request);
					if (!result.HasErrors)
					{
						_unitOfWork.Commit();
					}
					return new Tuple<bool?,Notification>(!result.HasErrors, result);
				}
			}
			catch (GenericADOException )
			{
				_unitOfWork.Reinitialize();
				return new Tuple<bool?,Notification>(null, Notification.Empty);
			}
		}

		public void Quiesce()
		{
			// nothing to do
		}

		private Notification Execute(SuitStatisticRequest request)
		{
			var @case = _mediator.GetSuitCase(request.CaseId);
			var documentType = DocumentType.GetFor(request.DocumentType);
			var tracts = @case.Tracts.Where(x => request.TractIds.Contains(x.Id)).ToArray();
			var defendants = @case.Defendants.Where(x => request.DefendantIds.Contains(x.Id)).ToArray();
			var createDate = request.CreateDate;
			var createdBy = _mediator.GetUserAndResolveAlias(request.CreatedById);
			var caseEventTypes = request.CaseEventTypes.Select(SuitCaseEventType.GetFor).ToArray();

			CalculationDate taxCalculationDate = request.EventDate ?? createDate;
			_mediator.Send(new UpdateSuitCaseTaxes.Request(@case, documentType.OrDefault().Category.IncludeSuitFees, taxCalculationDate)).Wait();

			_statisticCreator.CreateStatistics(
				@case,
				request.LetterType ?? "",
				documentType,
				tracts,
				defendants,
				null,
				createDate,
				createdBy,
				request.EventDate,
				caseEventTypes);
			return Notification.Empty;
		}
	}
}