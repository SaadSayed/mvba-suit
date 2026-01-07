using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class WorkingSetType : NamedConstant<WorkingSetType>
	{
		public static readonly string CaseCannotBeRemovedFromTheSaleErrorMessage = "Case: {0} cannot be removed from the Sale, as one or more tracts are associated with the Sale.";

		[DefaultKey]
		public static readonly WorkingSetType Normal = new WorkingSetType("normal",
			"Normal",
			"CaseSet",
			(mediator, referenceId) => mediator.TryGetCaseSet(referenceId),
			HasCaseSet,
			CreateCaseSet,
			DeleteCaseSet,
			DeleteCaseFromWorkingSet,
			DeleteCaseFromCaseSet,
			AddCaseToCaseSet,
			true,
			GetCaseSetsUsingCase,
			CanCaseBeRemovedFromCaseSet,
			GetCaseSetsContainingCase,
			UpdateCaseSetDisplayOrderNumbers,
			SaveCaseSet,
			RemoveCaseSetFromMyWorkingSets);
		public static readonly WorkingSetType Sale = new WorkingSetType("sale",
			"Sale",
			"Sale",
			(mediator, referenceId) => mediator.TryGetSale(referenceId),
			HasSale,
			CreateSale,
			DeleteSale,
			DeleteCaseFromSale,
			DeleteCaseFromSale,
			AddCaseToSale,
			false,
			GetSalesUsingCase,
			CanCaseBeRemovedFromSale,
			GetSalesContainingCase,
			UpdateSaleDisplayOrderNumbers,
			SaveSale,
			RemoveSaleFromMyWorkingSets);
		public static readonly WorkingSetType Setting = new WorkingSetType("setting",
			"Setting",
			"Setting",
			(mediator, referenceId) => mediator.TryGetSetting(referenceId),
			HasSetting,
			CreateSetting,
			DeleteSetting,
			DeleteCaseFromSetting,
			DeleteCaseFromSetting,
			AddCaseToSetting,
			true,
			GetSettingsUsingCase,
			CanCaseBeRemovedFromSetting,
			GetSettingsContainingCase,
			UpdateSettingDisplayOrderNumbers,
			SaveSetting,
			RemoveSettingFromMyWorkingSets);
		private readonly Func<IMediator, int, IWorkingSetContainer> _getWorkingSetContainer;

		private WorkingSetType(string key,
			string description,
			string controllerName,
			Func<IMediator, int, IWorkingSetContainer> getIWorkingSetFromRepository,
			Func<IRepository, WorkingSetContainer, Tuple<bool,Alert>> hasContainer,
            Func<ISaveService, IMediator, ISystemService, WorkingSet, WorkingSetContainer, Alert> createContainer,
			Action<IRepository, IMediator, ISystemService, WorkingSet> deleteContainer,
			Action<IRepository, IMediator, ISystemService, WorkingSet, Case> deleteFromWorkingSet,
			Action<IRepository, IMediator, ISystemService, IWorkingSetContainer, Case> deleteFromIWorkingSet,
			Func<IMediator, WorkingSet, Case, Alert> addToWorkingSet,
			bool canDeleteCaseOrRemoveFromWorkingSet,
			Func<IRepository, Case, IEnumerable<IWorkingSetContainer>> getWorkingSetsUsingCase,
			Func<IWorkingSetContainer, Case, Alert> canCaseBeRemovedFromTheWorkingSet,
			Func<IRepository, Case, IEnumerable<IWorkingSetContainer>> getWorkingSetsContainingCase,
			Action<IRepository, IWorkingSetContainer, IDisplayOrderService, IReadOnlyCollection<int>> updateDisplayOrderNumbers,
			Func<IMediator, IWorkingSetContainer, Alert> saveWorkingSetContainer,
			Func<IRepository, IMediator, ISaveService, int, Alert> removeFromMyWorkingSets)
		{
			UpdateDisplayOrderNumbers = updateDisplayOrderNumbers;
			SaveWorkingSetContainer = saveWorkingSetContainer;
			RemoveFromMyWorkingSets = removeFromMyWorkingSets;
			_getWorkingSetContainer = getIWorkingSetFromRepository;
			HasWorkingSetContainer = hasContainer;
			CreateWorkingSetContainer = createContainer;
			DeleteWorkingSetContainer = deleteContainer;
			Description = description;
			ControllerName = controllerName;
			DeleteFromWorkingSet = deleteFromWorkingSet;
			DeleteFromIWorkingSet = deleteFromIWorkingSet;
			AddToWorkingSet = addToWorkingSet;
			CanDeleteCaseOrRemoveFromWorkingSet = canDeleteCaseOrRemoveFromWorkingSet;
			GetWorkingSetsUsingCase = getWorkingSetsUsingCase;
			CanCaseBeRemovedFromTheWorkingSet = canCaseBeRemovedFromTheWorkingSet;
			GetWorkingSetsContainingCase = getWorkingSetsContainingCase;
			Add(key, this);
		}

		public Func<IMediator, WorkingSet, Case, Alert> AddToWorkingSet { get; }
		public Func<IWorkingSetContainer, Case, Alert> CanCaseBeRemovedFromTheWorkingSet { get; }
		public bool CanDeleteCaseOrRemoveFromWorkingSet { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string ControllerName { get; }
        public Func<ISaveService, IMediator, ISystemService, WorkingSet, WorkingSetContainer, Alert> CreateWorkingSetContainer { get; }
		public Action<IRepository, IMediator, ISystemService, IWorkingSetContainer, Case> DeleteFromIWorkingSet { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public Action<IRepository, IMediator, ISystemService, WorkingSet, Case> DeleteFromWorkingSet { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public Action<IRepository, IMediator, ISystemService, WorkingSet> DeleteWorkingSetContainer { get; }
		public string Description { get; }

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public Func<IRepository, Case, IEnumerable<IWorkingSetContainer>> GetWorkingSetsContainingCase { get; }
		public Func<IRepository, Case, IEnumerable<IWorkingSetContainer>> GetWorkingSetsUsingCase { get; }
		public Func<IRepository, WorkingSetContainer, Tuple<bool,Alert>> HasWorkingSetContainer { get; }
		public Func<IRepository, IMediator, ISaveService, int, Alert> RemoveFromMyWorkingSets { get; }
		public Func<IMediator, IWorkingSetContainer, Alert> SaveWorkingSetContainer { get; }
		public Action<IRepository, IWorkingSetContainer, IDisplayOrderService, IReadOnlyCollection<int>> UpdateDisplayOrderNumbers { get; }

		private static Alert AddCaseToCaseSet([NotNull] IMediator mediator, [NotNull] WorkingSet workingSet, [NotNull] Case @case)
		{
			return mediator.Send(new AddSuitCaseToCaseSet.Request(workingSet, @case)).Result;
		}
		
		private static Alert AddCaseToSale([NotNull] IMediator mediator, [NotNull] WorkingSet workingSet, [NotNull] Case @case)
		{
			return mediator.Send(new AddSuitCaseToSale.Request(workingSet, @case)).Result;
		}
		
		private static Alert AddCaseToSetting([NotNull] IMediator mediator, [NotNull] WorkingSet workingSet, [NotNull] Case @case)
		{
			return mediator.Send(new AddSuitCaseToSetting.Request(workingSet, @case)).Result;
		}

		private static Alert CanCaseBeRemovedFromCaseSet(IWorkingSetContainer workingSetContainer, Case @case)
		{
			return Alert.Empty();
		}

		private static Alert CanCaseBeRemovedFromSale(IWorkingSetContainer workingSetContainer, Case @case)
		{
			var sale = (Sale)workingSetContainer;
			var cases = sale.Tracts.Select(x => x.Tract.Case);
			return cases.Contains(@case) ? Alert.Failure(string.Format(CaseCannotBeRemovedFromTheSaleErrorMessage, @case.GetCaseNumber())) : Alert.Empty();
		}

		private static Alert CanCaseBeRemovedFromSetting(IWorkingSetContainer workingSetContainer, Case @case)
		{
			return Alert.Empty();
		}

		private static Alert CreateCaseSet(ISaveService saveService, IMediator mediator, ISystemService systemService, WorkingSet workingSet, WorkingSetContainer container)
		{
			var caseSet = (CaseSet)workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId) ?? new CaseSet();
			var alert = mediator.SaveToSqlServer(caseSet);
			if (!alert.IsSuccess())
			{
				return alert;
			}
			workingSet.ReferenceId = caseSet.Id;
			return alert;
		}

		private static Alert CreateSale(ISaveService saveService, IMediator mediator, ISystemService systemService, WorkingSet workingSet, WorkingSetContainer container)
		{
			var sale = (Sale)workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId) ?? new Sale();
			if (container.SaleDate.HasValue)
			{
				sale.SaleDate = container.SaleDate.Value;
			}
			sale.County = container.County;
			sale.SaleOfficer = saveService.Repository.GetAll(new GetLawOfficersByCountyQuery(container.County)).OrderBy(x => x.LawOfficerType.DisplayOrderNumber).FirstOrDefault();
		    sale.CreatedBy = mediator.CurrentUser();
		    sale.CreateDate = systemService.CurrentDateTime;
			sale.SaleType = SaleType.CatalogOnly;

			var alert = mediator.SaveToSqlServer(sale);
			if (!alert.IsSuccess())
			{
				return alert;
			}
			workingSet.ReferenceId = sale.Id;
			return alert;
		}

		private static Alert CreateSetting(ISaveService saveService, IMediator mediator, ISystemService systemService, WorkingSet workingSet, WorkingSetContainer container)
		{
			var setting = (Setting)workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId) ?? new Setting();
			if (container.JudgmentDate.HasValue)
			{
				setting.SettingDate = container.JudgmentDate.Value;
			}
			setting.SettingType = container.SettingType;
			setting.SettingTime = container.JudgmentTime;
            // ReSharper disable once AssignNullToNotNullAttribute
            setting.County = container.County;
			setting.SettingLocationType = container.SettingLocationType;
			if (container.SettingLocationType == SettingLocationType.IndividualCourt)
			{
				setting.CourtType = container.CourtType;
				setting.Court = container.Court;
				setting.OtherLocation = null;
			}
			else if (container.SettingLocationType == SettingLocationType.SettingLocation)
			{
				setting.CourtType = null;
				setting.Court = null;
				setting.OtherLocation = container.OtherLocation;
			}
            setting.CreatedBy = mediator.CurrentUser();
            setting.CreateDate = systemService.CurrentDateTime;

			var alert = mediator.SaveToSqlServer(setting);
			if (!alert.IsSuccess())
			{
				return alert;
			}
			workingSet.ReferenceId = setting.Id;
			return alert;
		}

		private static void DeleteCaseFromWorkingSet(IRepository repository, IMediator mediator, ISystemService systemService, WorkingSet workingSet, Case @case)
		{
			var caseSet = (CaseSet)workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
			DeleteCaseFromCaseSet(repository, mediator, systemService, caseSet, @case);
		}

		private static void DeleteCaseFromCaseSet(IRepository repository, IMediator mediator, ISystemService systemService, IWorkingSetContainer workingSetContainer, Case @case)
		{
			var caseSetCases = repository.GetAll(new GetCaseSetCasesByCaseQuery(@case));
			var caseSetCase = caseSetCases.FirstOrDefault(x => x.CaseSet.Id == workingSetContainer.Id);
			workingSetContainer.RemoveCase(@case);
			if (!(caseSetCase is null))
			{
				repository.Delete(caseSetCase);
			}
		}

		private static void DeleteCaseFromSale(IRepository repository, IMediator mediator, ISystemService systemService, WorkingSet workingSet, Case @case)
		{
			var sale = (Sale)workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
			DeleteCaseFromSale(repository, mediator, systemService, sale, @case);
		}

		private static void DeleteCaseFromSale(IRepository repository, IMediator mediator, ISystemService systemService, IWorkingSetContainer workingSetContainer, Case @case)
		{
			var saleCases = repository.GetAll(new GetSaleCasesByCaseQuery(@case));
			var saleCase = saleCases.FirstOrDefault(x => x.Sale.Id == workingSetContainer.Id);
			if (!(saleCase is null))
			{
				if (workingSetContainer.RemoveCase(@case))
				{
					repository.Delete(saleCase);
				}
			}
		}

		private static void DeleteCaseFromSetting(IRepository repository, IMediator mediator, ISystemService systemService, WorkingSet workingSet, Case @case)
		{
			var setting = (Setting)workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
			DeleteCaseFromSetting(repository, mediator, systemService, setting, @case);
		}

		private static void DeleteCaseFromSetting(IRepository repository, IMediator mediator, ISystemService systemService, IWorkingSetContainer workingSetContainer, Case @case)
		{
			var judgmentCases = repository.GetAll(new GetJudgmentCasesByCaseQuery(@case));
			var judgmentCase = judgmentCases.FirstOrDefault(x => x.Setting.Id == workingSetContainer.Id);
			workingSetContainer.RemoveCase(@case);
			if (!(judgmentCase is null))
			{
				repository.Delete(judgmentCase);
				var caseEvent = new CaseEvent
				                {
					                CreateDate = systemService.CurrentDateTime,
					                CreatedBy = mediator.CurrentUser(),
					                Event = SuitCaseEventType.RemovedFromSetting,
					                EventDate = systemService.CurrentDateTime,
					                ReferenceId = workingSetContainer.Id,
					                Details = workingSetContainer.SearchName
				                };

                mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
            }
		}

		private static void DeleteCaseSet(IRepository repository, IMediator mediator, ISystemService systemService, WorkingSet workingSet)
		{
			DeleteContainerInternal<CaseSet>(repository, mediator, systemService, workingSet);
		}

		private static void DeleteContainerInternal<T>(IRepository repository, IMediator mediator, ISystemService systemService, WorkingSet workingSet) where T : DomainEntity<T>
		{
			var container = workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
// ReSharper disable once PossibleNullReferenceException
			foreach (var @case in container.GetOrderedCases())
			{
				workingSet.WorkingSetType.DeleteFromIWorkingSet(repository, mediator, systemService, container, @case);
			}
			repository.Delete((T)container);
		}

		private static void DeleteSale(IRepository repository, IMediator mediator, ISystemService systemService, WorkingSet workingSet)
		{
			DeleteContainerInternal<Sale>(repository, mediator, systemService, workingSet);
		}

		private static void DeleteSetting(IRepository repository, IMediator mediator, ISystemService systemService, WorkingSet workingSet)
		{
			DeleteContainerInternal<Setting>(repository, mediator, systemService, workingSet);
		}

		private static IEnumerable<IWorkingSetContainer> GetCaseSetsContainingCase(IRepository repository, Case @case)
		{
			return GetCaseSetsUsingCase(repository, @case);
		}

		private static IEnumerable<IWorkingSetContainer> GetCaseSetsUsingCase(IRepository repository, Case @case)
		{
			return repository.GetAll(new GetCaseSetsForCase(@case));
		}

		private static IEnumerable<IWorkingSetContainer> GetSalesContainingCase(IRepository repository, Case @case)
		{
			return repository.GetAll(new GetSalesForCase(@case));
		}

		private static IEnumerable<IWorkingSetContainer> GetSalesUsingCase(IRepository repository, Case @case)
		{
			return @case.Tracts.SelectMany(x => x.SaleTracts).Select(x => x.Sale).Distinct();
		}

		private static IEnumerable<IWorkingSetContainer> GetSettingsContainingCase(IRepository repository, Case @case)
		{
			return GetSettingsUsingCase(repository, @case);
		}

		private static IEnumerable<IWorkingSetContainer> GetSettingsUsingCase(IRepository repository, Case @case)
		{
			return repository.GetAll(new GetSettingsForCase(@case));
		}

		[CanBeNull]
		public IWorkingSetContainer GetWorkingSetContainer(IMediator mediator, int id)
		{
			return _getWorkingSetContainer(mediator, id);
		}

		private static Tuple<bool,Alert> HasCaseSet(IRepository repository, WorkingSetContainer container)
		{
			return new Tuple<bool, Alert>(false, Alert.Empty());
		}

		private static Tuple<bool,Alert> HasSale(IRepository repository, WorkingSetContainer container)
		{
			if (!container.SaleDate.HasValue)
			{
                var alert = Alert.Failure("Sale Date cannot be empty");
				return new Tuple<bool, Alert>(false, alert);
			}
			var sale = repository.TryGet(new GetSaleByCountyAndSaleDate(container.County, container.SaleDate.Value));
			var value = !(sale is null);
			return new Tuple<bool, Alert>(value, Alert.Empty());
		}

		private static Tuple<bool,Alert> HasSetting(IRepository repository, WorkingSetContainer container)
		{
			if (!container.JudgmentDate.HasValue)
			{
                var alert = Alert.Failure("Judgment Date cannot be empty");
				return new Tuple<bool, Alert>(false, alert);
			}
			var judgment = repository.TryGet(new GetSettingByTypeCountyCourtDateTime(container.SettingType, container.County, container.SettingLocationType, container.CourtType, container.Court, container.OtherLocation, container.JudgmentDate.Value, container.JudgmentTime));
			var value = !(judgment is null);
			return new Tuple<bool, Alert>(value, Alert.Empty());
		}

		private static Alert RemoveCaseSetFromMyWorkingSets(IRepository repository, IMediator mediator, ISaveService saveService, int workingSetId)
		{
			var alert = Alert.Empty();
			var workingSet = mediator.GetWorkingSet(workingSetId);
			if (!(workingSet is null))
			{
				var caseSet = workingSet.ReferenceId== 0 ? null : mediator.GetCaseSet(workingSet.ReferenceId);
				if (!(caseSet is null))
				{
					alert = saveService.Delete<CaseSet>(workingSet.ReferenceId);
					if (alert.IsSuccess())
					{
						alert = saveService.Delete<WorkingSet>(workingSet.Id);
					}
				}
				else
				{
                    alert = saveService.Delete<WorkingSet>(workingSet.Id);
				}
			}

			return alert;
		}

		private static Alert RemoveSaleFromMyWorkingSets(IRepository repository, IMediator mediator, ISaveService saveService, int workingSetId)
		{
			var alert = Alert.Empty();
			var workingSet = mediator.TryGetWorkingSet(workingSetId);
			if (!(workingSet is null))
			{
				// leave the sale but remove the user's working set that references the sale
				alert = saveService.Delete<WorkingSet>(workingSet.Id);
			}

			return alert;
		}

		private static Alert RemoveSettingFromMyWorkingSets(IRepository repository, IMediator mediator, ISaveService saveService, int workingSetId)
		{
			var alert = Alert.Empty();
			var workingSet = mediator.TryGetWorkingSet(workingSetId);
			if (!(workingSet is null))
			{
				// leave the setting but remove the user's working set that references the setting
				alert = saveService.Delete<WorkingSet>(workingSet.Id);
			}
			return alert;
		}

		private static Alert SaveCaseSet(IMediator mediator, IWorkingSetContainer container)
		{
			var caseSet = (CaseSet)container;
			return mediator.SaveToSqlServer(caseSet);
		}

		private static Alert SaveSale(IMediator mediator, IWorkingSetContainer container)
		{
			var sale = (Sale)container;
			return mediator.SaveToSqlServer(sale);
		}

		private static Alert SaveSetting(IMediator mediator, IWorkingSetContainer container)
		{
			var setting = (Setting)container;
			return mediator.SaveToSqlServer(setting);
		}

		private static void UpdateCaseSetDisplayOrderNumbers(IRepository repository, IWorkingSetContainer container, IDisplayOrderService displayOrderService, IReadOnlyCollection<int> caseIds)
		{
			var caseSet = (CaseSet)container;
			if (!caseSet.Cases.Any())
			{
				return;
			}
			var caseIdLookup = caseSet.Cases.Select(x => x.Case.Id).ToHashSet();
			var caseSetCaseIds = caseIds.Where(x=>caseIdLookup.Contains(x)).Select(x => caseSet.Cases.First(y => y.Case.Id == x).Id).ToList();
			displayOrderService.ReAssignDisplayOrder(caseSetCaseIds, caseSet.Cases);
		}

		private static void UpdateSaleDisplayOrderNumbers(IRepository repository, IWorkingSetContainer container, IDisplayOrderService displayOrderService, IReadOnlyCollection<int> caseIds)
		{
			var sale = (Sale)container;
			if (!sale.Cases.Any())
			{
				return;
			}

			var caseIdLookup = sale.Cases.Select(x => x.Case.Id).ToHashSet();
			var saleCaseIds = caseIds.Where(x=>caseIdLookup.Contains(x)).Select(x => sale.Cases.First(y => y.Case.Id == x).Id).ToList();
			displayOrderService.ReAssignDisplayOrder(saleCaseIds, sale.Cases);
		}

		private static void UpdateSettingDisplayOrderNumbers(IRepository repository, IWorkingSetContainer container, IDisplayOrderService displayOrderService, IReadOnlyCollection<int> caseIds)
		{
			var setting = (Setting)container;
			if (!setting.Cases.Any())
			{
				return;
			}
			
			var caseIdLookup = setting.Cases.Select(x => x.Id).ToHashSet();
			var settingCaseIds = caseIds.Where(x=>caseIdLookup.Contains(x)).Select(x => setting.Cases.First(y => y.Id == x).Id).ToList();
			displayOrderService.ReAssignDisplayOrder(settingCaseIds, setting.Cases);
		}
	}

	public sealed class WorkingSetContainer : ISaleWorkingSetContainer, ISettingWorkingSetContainer
	{
		[CanBeNull]
		public StateCourt Court { get; set; }
		public CourtType CourtType { get; set; }
		public SettingType SettingType { get; set; }
		public SettingLocationType SettingLocationType { get; set; }
		public string OtherLocation { get; set; }
		public string HourClock { get; set; }
		public DateTime? JudgmentDate { get; set; }
		public int? JudgmentTime { get; set; }
		public DateTime? SaleDate { get; set; }
		[CanBeNull]
		public County County { get; set; }
		// ReSharper disable once PossibleInvalidOperationException
		DateTime ISaleWorkingSetContainer.Date => SaleDate.Value;
		// ReSharper disable once PossibleInvalidOperationException
		DateTime ISettingWorkingSetContainer.Date => JudgmentDate.Value;
		int? ISettingWorkingSetContainer.Time => JudgmentTime;
	}

	public interface ISaleWorkingSetContainer
	{
		County County { get; }
		DateTime Date { get; }
	}

	public interface ISettingWorkingSetContainer
	{
		County County { get; }
		CourtType CourtType { get; }
		StateCourt Court { get; }
		SettingType SettingType { get; }
		SettingLocationType SettingLocationType { get; }
		string OtherLocation { get; }
		DateTime Date { get; }
		int? Time { get; }
	}
}