using System;
using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Case = SuitSystem.Core.Domain.Case;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToDefendantModelForTemplates : RequestHandler<ConvertToDefendantModelForTemplates.Request, DefendantModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToDefendantModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<DefendantModelForTemplates>
		{
			public Defendant Source { get; }
			public Case Case { get; }
			public int? TaxYearToBeExcluded { get; }
			public TaxRecordSource TaxRecordSource { get; }
			public DocumentType DocumentType { get; }
			public IReadOnlyList<Tract> SelectedTracts { get; }
			public SelectedData SelectedData { get; }

			public Request([NotNull] Defendant source, [NotNull] Case @case, SelectedData selectedData, int? taxYearToBeExcluded, [NotNull] TaxRecordSource taxRecordSource, [CanBeNull] DocumentType documentType, [NotNull] IReadOnlyList<Tract> selectedTracts)
			{
				Source = source;
				Case = @case;
				SelectedData = selectedData;
				TaxYearToBeExcluded = taxYearToBeExcluded;
				TaxRecordSource = taxRecordSource;
				DocumentType = documentType;
				SelectedTracts = selectedTracts;
			}
		}

		public DefendantModelForTemplates Convert(Defendant source, Case @case, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData selectedData)
		{
			var defendant = new DefendantModelForTemplates();

			var county = source.ServiceAddress?.County.IsNullOrEmpty(true) != false
				             ? new County()
				             : _mediator.Send(new TryGetCountyByName.Request(source.ServiceAddress.County)).Result??new County();
            var executingOfficerName = source.GetExecutingOfficer(county);

            var answer = source.Answers.LastOrDefault();

			if (source.DefendantType == SuitDefendantType.FederalGovernment)
			{
				defendant.IsFederalGovernment = true;

				var attorney = _mediator.Send(new GetUsAttorney.Request(@case)).Result;
				if (!(attorney is null))
				{
					source.ServiceAddress = attorney.Address.MapTo<AddressWithCountryAndCounty>();
					if (source.ServiceAddress?.Street.IsNullOrEmpty(true) == false)
					{
						source.ServiceAddress.CountryType = Country.UnitedStates;
					}
					defendant.District = attorney.District;
					defendant.Division = attorney.Division;
				}
			}

			defendant.IsPropertyOwner = source.Capacity == Capacity.PersonalLiability || source.Capacity == Capacity.NoPersonalLiability;
			defendant.IsPropertyLienholder = source.Capacity == Capacity.Lienholder || source.Capacity == Capacity.JudgmentLienholder;
			defendant.IsPurchaser = source.Capacity == Capacity.Purchaser;

			defendant.IsIndividual = source.DefendantType == SuitDefendantType.Individual;
			defendant.IsStateOfTexas = source.DefendantType == SuitDefendantType.StateOfTexas;

			var serviceType = source.GetServiceType().OrDefault();
			var addressWithCountry = source.GetMailingAddress();
			var contactDetails = _mediator.Send(new ConvertToContactDetails.Request(addressWithCountry)).Result;
			contactDetails.County = null;
			defendant.MailingAddressAsString = serviceType == ServiceType.CitationByPosting || serviceType == ServiceType.CitationByPublication
				                                   ? "Address Unknown"
				                                   : contactDetails.FormatUsingNewlineSeparator();

			defendant.ServiceAddress = _mediator.Send(new ConvertToContactDetails.Request(source.ServiceAddress)).Result;
			defendant.ServiceAddressNoCounty = _mediator.Send(new ConvertToContactDetails.Request(source.ServiceAddress)).Result;
			defendant.ServiceAddressState = source.GetAddressState();
			defendant.Alias = source.Alias;
            if (documentType == DocumentType.OrderOfSale)
            {
                // to make sure that defendant gets correct tract number when they only have interest in Nth tract
                // bugz: 121728
                var ordered = selectedTracts.OrderBy(x => x.DisplayOrderNumber).ToList();
                var defendantTractsIndexes = new List<int>();
                for (var i = 0; i < ordered.Count; i++)
                {
                    var tract = ordered[i];
                    if (tract.Defendants.Contains(source))
                    {
                        defendantTractsIndexes.Add(i+1);
                    }
                }
                defendant.AssociatedTractNumbers = defendantTractsIndexes.GroupNumbersAsText();
            }
            else
            {
                defendant.AssociatedTractNumbers = source.GetLinkedTracts().GetSortedDisplayOrderNumbers().GroupNumbersAsText();
            }

            defendant.AssociatedTractLiabilityIsInterestIn = source.Capacity == Capacity.PersonalLiability || source.Capacity == Capacity.NoPersonalLiability;
			var answerAttorney = answer?.Attorney;

			defendant.Attorney = selectedData.CaseAttorneyLookup.Get(answerAttorney);
			defendant.DescriptionWithCapacity = source.GetDescriptionWithCapacity().ToString();
			defendant.DescriptionWithCapacityAndServiceType = source.GetDescriptionWithCapacity()+" - "+ GetServiceTypeDescription(source.ServiceType);
			defendant.Description = source.GetDescription().ToString();
			defendant.DefendantType = source.DefendantType.Description.ToLower();
			defendant.ExecutionCountyName = source.GetExecutionCounty(@case);
			defendant.ExecutingOfficerName = executingOfficerName;
			defendant.NeedSelectExecutingOfficer = executingOfficerName.Contains("/");
			defendant.HasServiceAddress = !source.ServiceAddress.IsNullOrEmpty();
			defendant.HasMailingAddress = !source.MailingAddress.IsNullOrEmpty();
			defendant.MailingAddress = _mediator.Send(new ConvertToContactDetails.Request(source.MailingAddress)).Result;
			defendant.HasAnswer = (answer?.AnswerType??null).OrDefault().HasAnswer;
			SetHasAttorney(defendant, answer?.AnswerType);
			defendant.HasPersonalLiability = source.Capacity.OrDefault().Type == CapacityType.PersonalLiability;
			defendant.HasPhoneNumber = !(source.Phone is null) && source.Phone.ToString() != "";
			defendant.PhoneNumber = source.Phone?.ToString() ?? "";
			defendant.HasLienReference = !string.IsNullOrEmpty(source.LienReference);
			defendant.HasServiceParty = !string.IsNullOrEmpty(source.ServiceParty);
			defendant.IsBeingServedByRule106 = GetServiceBlockType(source.ServiceType, ServiceType.Rule106.Key);
			defendant.IsBeingServedByPrivateProcessServer = source.ServiceType == ServiceType.PrivateProcessServer;
			defendant.IsBeingServedByPosting = source.ServiceType == ServiceType.CitationByPosting;
			defendant.IsBeingServedByPublication = source.ServiceType == ServiceType.CitationByPublication;
			defendant.IsBeingServedBySecretaryOfState = source.ServiceType == ServiceType.SecretaryOfState;
			var isInactiveCorporation = source.DefendantType.IsBusiness
			                            && source.DefendantType != SuitDefendantType.GenericBusiness
			                            && source.BusinessStatus == BusinessStatus.InActive;
			defendant.IsInactiveTexasCorporation = isInactiveCorporation
			                                       && source.DefendantType != SuitDefendantType.LimitedLiabilityCompany
			                                       && source.BusinessState?.StateCode == SystemDefaults.DefaultStateCode;
			defendant.IsInactiveForeignCorporation = isInactiveCorporation
			                                         && source.DefendantType != SuitDefendantType.LimitedLiabilityCompany
			                                         && source.BusinessState?.StateCode != SystemDefaults.DefaultStateCode;
			defendant.IsInactiveTexasLLC = isInactiveCorporation
			                               && source.DefendantType == SuitDefendantType.LimitedLiabilityCompany
			                               && source.BusinessState?.StateCode == SystemDefaults.DefaultStateCode;
			defendant.IsInactiveForeignLLC = isInactiveCorporation
			                                 && source.DefendantType == SuitDefendantType.LimitedLiabilityCompany
			                                 && source.BusinessState?.StateCode != SystemDefaults.DefaultStateCode;
			defendant.BusinessIncorporationState = source.BusinessState is null ? "" : source.BusinessState.Description;
			defendant.IsForeignCorporateFiduciary = source.DefendantType == SuitDefendantType.ForeignCorporateFiduciary;
			defendant.LienReference = source.LienReference;
			defendant.Name = source.Name;
			defendant.NameWithAlias = source.GetNameWithAlias();
			defendant.NeedsAffidavit = source.NeedsAffidavit();
			defendant.SecretaryOfState = defendant.IsBeingServedBySecretaryOfState ? source.SecretaryOfStateType.Key : "";
			defendant.ServiceDescription = source.GetServiceDescription().ToString();
			defendant.ShortServiceDescription = source.GetShortServiceDescription().ToString();
			defendant.ServiceParty = source.ServiceParty;
			defendant.ServicePartyType = source.ServicePartyType.OrDefault().Description;
			defendant.ServicePartyDescription = source.GetServicePartyDescription();
			defendant.HasServicePartyDescription = !string.IsNullOrEmpty(defendant.ServicePartyDescription);
			defendant.Tracts = _mediator.Send(new ConvertToTractModelForTemplatesListOrderedByTractNumber.Request(source.GetLinkedTracts().OrderBy(x => x.DisplayOrderNumber).ToList(), taxRecordSource, taxYearToBeExcluded, documentType)).Result;
			defendant.IsBeingServedByPersonalService = GetServiceBlockType(source.ServiceType, ServiceType.PersonalService.Key);
			defendant.IsBeingServedByCertifiedMail = GetServiceBlockType(source.ServiceType, ServiceType.CertifiedMail.Key);

			if (defendant.ServiceAddress.State.StateCode != SystemDefaults.DefaultStateCode ||
			    defendant.ServiceAddress.State.StateCode == SystemDefaults.DefaultStateCode &&
			    defendant.IsBeingServedBySecretaryOfState)
			{
				// suppress county on all OOS, and Texas SOS
				defendant.ServiceAddress.County = null;
			}

			return defendant;
		}

        private static string GetServiceTypeDescription(ServiceType source)
        {
            if (source == ServiceType.SecretaryOfState || 
                source == ServiceType.PrivateProcessServer ||
                source == ServiceType.Rule106)
            {
                return "Personal Service";
            }
            return source.OrDefault().Description;
        }

        public static void SetHasAttorney(DefendantModelForTemplates defendant, [CanBeNull] AnswerType answerType)
		{
			defendant.HasAttorney = defendant.Attorney?.Name.IsNullOrEmpty(true) == false && answerType != AnswerType.Prose;
		}

		private static bool GetServiceBlockType(ServiceType source, string blockType)
		{
			return source.OrDefault().ServiceBlockTypes.Contains(blockType);
		}

		protected override DefendantModelForTemplates Handle(Request request)
		{
			return Convert(request.Source, request.Case, request.TaxYearToBeExcluded, request.TaxRecordSource, request.DocumentType, request.SelectedTracts, request.SelectedData);
		}
	}
}