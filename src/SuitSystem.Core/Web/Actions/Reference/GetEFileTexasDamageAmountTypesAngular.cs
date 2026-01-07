using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetEFileTexasDamageAmountTypesAngular : RequestHandler<GetEFileTexasDamageAmountTypesAngular.Request, EFileTexasModelWithType>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IDropDownListValueService _dropDownListValueService;

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasDamageAmountTypesAngular(
            IDropDownListValueService dropDownListValueService,
            IMediator mediator)
        {
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
        }

        private EFileTexasModelWithType Get(County county, Request request)
        {
            var eFileTexasConfigurations = GetEFileTexasConfigurationValues(new GetEFileTexasDamageAmountCodes.Request(request.CourtCode, request.CaseCategoryCode));
            var eFileTexas = new EFileTexasModelWithType();
            foreach (var damageAmountType in _dropDownListValueService.GetDamageAmountTypesOrderedByDisplayOrderNumber())
            {
                var codeWithTypeModel = new CodeWithTypeModel
                {
                    Type = damageAmountType.Key,
                    Description = damageAmountType.DisplayDescription
                };
                if (!eFileTexasConfigurations.Item2.IsValid)
                {
                    codeWithTypeModel.Code.Alert = Alert.Failure(eFileTexasConfigurations.Item2.ToString());
                }

                eFileTexas.Codes.Add(codeWithTypeModel);
            }

            if (!eFileTexasConfigurations.Item2.IsValid)
            {
                return eFileTexas;
            }

            eFileTexas.Values = eFileTexasConfigurations.Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();
            foreach (var damageAmountCode in eFileTexas.Codes)
            {
                var eFileTexasDamageAmountTypeConfiguration = county.EFileTexasDamageAmountTypeConfigurations.FirstOrDefault(x => x.DamageAmountType.Key == damageAmountCode.Type);
                if (!(eFileTexasDamageAmountTypeConfiguration is null))
                {
                    var code = request.CompareNameOnly
                        ? eFileTexas.Values.FirstOrDefault(x => x.Value == eFileTexasDamageAmountTypeConfiguration.Name)
                        : eFileTexas.Values.FirstOrDefault(x => x.Key == eFileTexasDamageAmountTypeConfiguration.Code && x.Value == eFileTexasDamageAmountTypeConfiguration.Name);
                    if (!(code is null))
                    {
                        damageAmountCode.Code.Key = code.Key;
                        damageAmountCode.Code.Value = code.Value;
                    }
                    else
                    {
                        damageAmountCode.Code.Alert = SetCodeNotFoundAlert(eFileTexasDamageAmountTypeConfiguration.Name);
                    }
                }
            }

            return eFileTexas;
        }

        private Tuple<IList<T>, Notification> GetEFileTexasConfigurationValues<T>(IRequest<Tuple<IList<T>, Notification>> request)
            where T : IEFileTexasCode
        {
            Tuple<IList<T>, Notification> eFileTexasConfigurations;
            try
            {
                eFileTexasConfigurations = _mediator.Send(request).Result;
            }
            catch (Exception exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                eFileTexasConfigurations = _mediator.Send(request).Result;
            }

            return eFileTexasConfigurations;
        }

        private static Alert SetCodeNotFoundAlert(string code)
        {
            return Alert.Failure(code);
        }

        private static CodeModel GetCodeModel(string code, string name, bool required = false)
        {
            return new CodeModel
            {
                Key = code,
                Value = name,
                Required = required
            };
        }

        protected override EFileTexasModelWithType Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EFileTexasModelWithType
                {
                    Alert = alert
                };
            }
            var county = _mediator.GetCounty(request.CountyId); // checked

            return Get(county, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasModelWithType>
        {
            // ReSharper disable once EmptyConstructor
            public Request()
            {
                // for json
            }

            public string CourtCode { get; set; }
            public string CaseCategoryCode { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; set; } = "";
            public bool CompareNameOnly { get; set; }
        }
    }
}