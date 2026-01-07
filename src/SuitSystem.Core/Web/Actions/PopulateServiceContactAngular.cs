using System;
using System.Globalization;
using System.Text;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Models.JSON;

using TexasCourtFiling.Domain.eFileTexas;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class PopulateServiceContactAngular : RequestHandler<PopulateServiceContactAngular.Request, ServiceContactModel>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateServiceContactAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ServiceContactModel Populate(Request request)
        {
            string serialized = null;
            try
            {
                var bytes = Convert.FromBase64String(request.Encoded);
                serialized = Encoding.ASCII.GetString(bytes);
                var jsonReaderWriter = new JsonReaderWriter
                {
                    UseTypePropertyToMapConcreteObjects = true,
                    UsePrivateSetters = true
                };
                var serviceContactType = jsonReaderWriter.DeserializeFromString<ServiceContact>(serialized);
                var serviceContact = new ServiceContactModel
                {
                    EFileTexasServiceContactEmail = serviceContactType.Email ?? "Yes",
                    EFileTexasServiceContactGuid = serviceContactType.ServiceContactID,
                    EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime().ToString(CultureInfo.CurrentCulture),
                    Alert = Alert.Empty()
                };
                return serviceContact;
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error(exception.Message + " exception deserializing ServiceContact: " + (serialized ?? request.Encoded));
                var serviceContact = new ServiceContactModel
                {
                    Alert = Alert.Failure("Error reading the service contact information.")
                };
                return serviceContact;
            }
        }

        protected override ServiceContactModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ServiceContactModel
                {
                    Alert = alert
                };
            }
            return Populate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ServiceContactModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Encoded { get; set; } = "";
        }
    }
}