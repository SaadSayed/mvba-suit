using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class MergeSuitTractsAngular : RequestHandler<MergeSuitTractsAngular.Request, MergeTractsListAngularModel>
    {
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public MergeSuitTractsAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private MergeTractsListAngularModel Merge(Case @case, ICollection<int> tractPropertyAccountIds, string legalDescription, string deedReference, decimal marketValue)
        {
            var alert = DoMerge(@case, tractPropertyAccountIds, legalDescription, deedReference, marketValue);

            var response = _mediator.Send(new SetupMergeSuitTractsAngular.Request(@case.Id.ToString())).Result;
            response.Alert = alert.IsSuccess() ? Alert.Success("Tracts were successfully merged") : alert;
            return response;
        }

        private Alert DoMerge(Case @case, ICollection<int> tractPropertyAccountIds, string legalDescription, string deedReference, decimal marketValue)
        {

            if (@case.Inactive)
            {
                return Alert.Failure("Case is inactive.");
            }

            var propertyAccounts = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Where(x => tractPropertyAccountIds.Contains(x.Id)).ToList();

            if (!propertyAccounts.Any())
            {
                return Alert.Failure("No Property Accounts to merge");
            }

            var tracts = propertyAccounts.Select(x => x.Tract).ToHashSet();
            if (tracts.Any(x => x.SaleTracts.Any()))
            {
                return Alert.Failure("Cannot Merge Tracts that belong to a Sale.");
            }

            if (tracts.Count == 1)
            {
                return Alert.Failure("Cannot Merge property accounts within the same tract.");
            }

            foreach (var tract in tracts)
            {
                var duplicates = tract.TractPropertyAccounts.Select(x => x.AccountNumber.TrimStart('0')).GroupBy(x => x).Where(grp => grp.Count() > 1).ToList();
                if (duplicates.Any())
                {
                    var selectedPropertyAccountNumbersOnTheTract = propertyAccounts.Where(x => x.Tract.Id == tract.Id).Select(x => x.AccountNumber.TrimStart('0')).ToList();
                    foreach (var duplicate in duplicates)
                    {
                        if (selectedPropertyAccountNumbersOnTheTract.Contains(duplicate.Key))
                        {
                            if (selectedPropertyAccountNumbersOnTheTract.Count(x => x == duplicate.Key) != duplicate.Count())
                            {
                                return Alert.Failure($"Cannot split Account Number {duplicate.Key} into multiple tracts");
                            }
                        }
                    }
                }
            }

            var mergedTractAccountNumber = _mediator.Send(new GetDisplayAccountNumberForMultipleTractPropertyAccounts.Request(propertyAccounts)).Result;
            Tract mergedTract;
            if (@case.Tracts.Any(x => x.AccountNumber == mergedTractAccountNumber))
            {
                mergedTract = @case.Tracts.First(x => x.AccountNumber == mergedTractAccountNumber);

                //unreference property accounts from existing tracts
                propertyAccounts.ForEach(x => x.Tract.TractPropertyAccounts.Remove(x));
                propertyAccounts.ForEach(x => mergedTract.TractPropertyAccounts.Add(x));
            }
            else
            {
                //unreference property accounts from existing tracts
                propertyAccounts.ForEach(x => x.Tract.TractPropertyAccounts.Remove(x));

                mergedTract = _mediator.Send(new ConvertToSuitCaseTract.Request(propertyAccounts)).Result;
                // Add merged tract
                @case.Tracts.Add(mergedTract);
            }

            mergedTract.LegalDescription = legalDescription;
            mergedTract.DeedReference = deedReference;
            mergedTract.MarketValue = marketValue;
            var lowestDisplayOrderNumber = tracts.OrderBy(x => x.DisplayOrderNumber).FirstOrDefault()?.DisplayOrderNumber ?? 0;

            // associate common defendants to the merged tract
            var defendants = tracts.SelectMany(x => x.Defendants).ToHashSet();
            defendants.ForEach(x => mergedTract.Defendants.Add(x));

            var tractWithNoAccounts = tracts.Where(x => !x.TractPropertyAccounts.Any()).ToList();
            //unreference defendants from existing tracts that have no accounts
            foreach (var tract in tractWithNoAccounts)
            {
                tract.Defendants.ToList().ForEach(x => x.UnlinkTract(tract));
            }

            tractWithNoAccounts.ForEach(x => x.Defendants.Clear());

            var coPlaintiffs = tracts.SelectMany(x => x.TractCoPlaintiffs).ToHashSet();
            coPlaintiffs.ForEach(x => mergedTract.TractCoPlaintiffs.Add(x));

            //unreference coplaintiffs from existing tracts that have no accounts
            foreach (var coPlaintiff in tractWithNoAccounts.SelectMany(x => x.TractCoPlaintiffs))
            {
                coPlaintiff.Tract.TractCoPlaintiffs.Remove(coPlaintiff);
            }

            tractWithNoAccounts.ForEach(x => x.TractCoPlaintiffs.Clear());

            tractWithNoAccounts.SelectMany(x => x.NonMvbaClients).ToList().ForEach(x =>
            {
                x.Tract.NonMvbaClients.Remove(x);
                mergedTract.NonMvbaClients.Add(x);
            });

            //Remove existing tracts
            foreach (var tract in tractWithNoAccounts)
            {
                tract.AccountNumber += "merged-"+Guid.NewGuid();
                _mediator.SaveToSqlServer(tract, false);

                _mediator.SaveToSqlServer(@case);
                var deleteAlert = _saveService.Delete<Tract>(tract.Id);
                
                if (!deleteAlert.IsSuccess())
                {
                    return deleteAlert;
                }
                @case.Tracts.Remove(tract);
            }

            // Rename remaining tracts that were affected by the merge
            var tractWithAccounts = tracts.Where(x => x.TractPropertyAccounts.Any()).ToList();
            tractWithAccounts.ForEach(x => x.AccountNumber = _mediator.Send(new GetDisplayAccountNumberForMultipleTractPropertyAccounts.Request(x.TractPropertyAccounts)).Result);

            var mergedTractDisplayOrderNumber = lowestDisplayOrderNumber <= 0 ? 1 : lowestDisplayOrderNumber;

            mergedTract.DisplayOrderNumber = mergedTractDisplayOrderNumber;
            @case.Tracts.Where(x => x.DisplayOrderNumber >= mergedTractDisplayOrderNumber && x.Id != mergedTract.Id).ForEach(x => x.DisplayOrderNumber = x.DisplayOrderNumber + 1);

            var saveAlert = _mediator.SaveToSqlServer(mergedTract);
            if (saveAlert.IsSuccess())
            {
                _mediator.SaveToSqlServer(@case);
            }

            return saveAlert;
        }

        protected override MergeTractsListAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new MergeTractsListAngularModel
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked

            var tractPropertyAccountIds = new HashSet<int>();
            foreach (var id in request.ItemIds)
            {
                var tractPropertyAccount = _mediator.GetTractPropertyAccount(id); // checked
                tractPropertyAccountIds.Add(tractPropertyAccount.Id);
            }

            var marketValue = request.MarketValue.GetDollarAmount(); // checked

            return Merge(@case, tractPropertyAccountIds, request.LegalDescription, request.DeedReference, marketValue);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MergeTractsListAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(TractPropertyAccount)), ValidationFieldLabel("Tract")]
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNull, CanBeNull]
            public string LegalDescription { get; set; }
            [TsNull, CanBeNull]
            public string DeedReference { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
            public string MarketValue { get; set; } = "";
        }
    }
}