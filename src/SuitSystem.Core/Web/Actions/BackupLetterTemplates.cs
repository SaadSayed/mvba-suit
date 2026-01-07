using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class BackupLetterTemplates : RequestHandler<BackupLetterTemplates.Request, Alert>
    {
        internal const string BackupLetterTemplatesFileName = "letter_templates.json";
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BackupLetterTemplates(
            IDropDownListValueService dropDownListValueService,
            IMediator mediator)
        {
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
        }

        private Alert Backup()
        {
            var directory = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.BackupRavenObjectsDirectory);
            int count;
            using (new AppPoolUserImpersonator())
            {
                Directory.CreateDirectory(directory);
                var backupFileName = Path.Combine(directory, BackupLetterTemplatesFileName);
                var letterTemplates = _dropDownListValueService.GetLetterTemplatesOrderedByActiveThenByDisplayOrderNumber().ToList();
                count = letterTemplates.Count;
                JsonReaderWriter.SerializeToFile(letterTemplates, backupFileName);
            }

            return Alert.Success("Successfully backed-up " + count + " letter templates.");
        }

        protected override Alert Handle(Request request)
        {
            return Backup();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}