using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;

using EtlGate;

using JetBrains.Annotations;

using NHibernate.Criterion;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.CaseIndexWindowsService;

namespace SuitSystem.Tests.Core.Fakes
{
	public class RepositoryFake : IRepository
	{
		private readonly Dictionary<int, List<object>> _storage = new Dictionary<int, List<object>>();
		private long _nextId = 100000-1;
		private readonly Dictionary<Type, string> _getAllCalled = new Dictionary<Type, string>();

		public void Flush()
		{
			_storage.Clear();
		}

        public void DeleteFromStorageOnly<T>(T entity)
            where T : DomainEntity<T>
        {
            if (entity.Id == 0)
            {
                return;
            }
            if (_storage.TryGetValue(entity.Id, out var items))
            {
                items.RemoveAll(x => x.GetType() == typeof(T));
                RemoveChildObjects(entity);
            }
        }

        public void DeleteAll<T>(IEnumerable<T> items) where T : DomainEntity<T>
		{
			foreach (var item in items)
			{
				Delete(item);
			}
		}

		public void Delete<T>(T entity) where T : DomainEntity<T>
		{
			if (entity.Id == 0)
			{
				return;
			}
			if (_storage.TryGetValue(entity.Id, out var items))
			{
                items.RemoveAll(x => x.GetType() == typeof(T));

                var properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);

                var propertyNames = properties.Select(x => x.Name).ToArray();
                var propertyContents = properties.Select(x => GetValue(x, entity)).ToArray();
                IoCUtility.GetInstance<ICaseIndexer>().DeleteFromIndex(entity, propertyContents, propertyNames);

                RemoveChildObjects(entity);
            }
        }

        private void RemoveChildObjects(object entity)
        {
            if (entity.GetType() == typeof(BankruptcyTract))
            {
                var bankruptcyTract = (BankruptcyTract)entity;
                foreach (var bankruptcyPropertyAccount in bankruptcyTract.BankruptcyPropertyAccounts)
                {
                    if (_storage.TryGetValue(bankruptcyPropertyAccount.Id, out var items))
                    {
                        items.RemoveAll(x => x.GetType() == typeof(BankruptcyPropertyAccount));
                        RemoveChildObjects(bankruptcyPropertyAccount);
                    }
                }
            }
            else if (entity.GetType() == typeof(BankruptcyPropertyAccount))
            {
                var propertyAccount = (BankruptcyPropertyAccount)entity;
                foreach (var bankruptcyTaxRecord in propertyAccount.BankruptcyTaxRecords)
                {
                    if (_storage.TryGetValue(bankruptcyTaxRecord.Id, out var items))
                    {
                        items.RemoveAll(x => x.GetType() == typeof(BankruptcyTaxRecord));
                        RemoveChildObjects(bankruptcyTaxRecord);
                    }
                }
                foreach (var bankruptcyClaim in propertyAccount.BankruptcyClaims)
                {
                    if (_storage.TryGetValue(bankruptcyClaim.Id, out var items))
                    {
                        items.RemoveAll(x => x.GetType() == typeof(BankruptcyClaim));
                        RemoveChildObjects(bankruptcyClaim);
                    }
                }
                foreach (var bankruptcyClaimTaxRecord in propertyAccount.BankruptcyClaimTaxRecords)
                {
                    if (_storage.TryGetValue(bankruptcyClaimTaxRecord.Id, out var items))
                    {
                        items.RemoveAll(x => x.GetType() == typeof(BankruptcyClaimTaxRecord));
                        RemoveChildObjects(bankruptcyClaimTaxRecord);
                    }
                }
            }
        }

        [CanBeNull]
        private static object GetValue<T>(PropertyInfo x, T entity) where T : DomainEntity<T>
        {
            try
            {
                return x.GetValue(entity, null);
            }
            catch
            {
                return null;
            }
        }

        public int? ExecuteScalar(string query)
		{
			throw new NotImplementedException();
		}

        public bool Exists<T>(int id)
            where T : DomainEntity<T>
        {
            return !((object)TryGet<T>(id) is null);
        }
        
        public T Get<T>(int id) where T : DomainEntity<T>
		{
			var item = TryGet<T>(id);
			if ((object)item is null)
			{
				throw new ArgumentOutOfRangeException(nameof(id), id, "Failed to find " + typeof(T).Name + " with id " + id);
			}
			return item;
		}

        public T TryGet<T>(int id) where T : DomainEntity<T>
		{
			if (!_storage.TryGetValue(id, out var items))
			{
				return null;
			}

            if (!items.Any())
			{
				return null;
			}

			var sameType = items.Where(x => x.GetType() == typeof(T))
			                    .Cast<T>().ToList();
			if (!sameType.Any())
			{
                // Assert.Fail("DB item  with id "+id+" is type "+items.First().GetType().Name+" not "+typeof(T).Name);
				return null;
			}

			var item = sameType.Single();
			return item;
		}

		public T Get<T>(IDomainQuery<T> whereQuery) where T : DomainEntity<T>
		{
			var item = TryGet(whereQuery);
			if ((object)item is null)
			{
				throw new ArgumentOutOfRangeException(nameof(whereQuery), "Failed to find " + typeof(T).Name);
			}
			return item;
		}

		public T TryGet<T>(IDomainQuery<T> whereQuery) where T : DomainEntity<T>
		{
			var items = GetAllNoCheck<T>();
			var func = whereQuery.GetExpression(QueryProcessorType.Linq).Compile();
			var firstOrDefault = items.FirstOrDefault(func);
			return firstOrDefault;
		}

		public int ExecuteScalar<T>(IScalarQuery<T> query) where T : BasicDomainEntity
		{
			var items = GetAllNoCheck<T>();
			var func = query.LinqQuery;
			var list = items.Where(func).ToList();
			return list.Count;
		}

		public IReadOnlyList<T> GetAll<T>() where T : BasicDomainEntity
 		{
// #if DEBUG
// 			if (_getAllCalled.ContainsKey(typeof(T)))
// 			{
// 				var simplifiedStackTrace = _getAllCalled[typeof(T)]
// 					.Split(System.Environment.NewLine.ToArray(), StringSplitOptions.RemoveEmptyEntries)
// 					.Where(x => x.Contains("SuitSystem."))
// 					.Join(System.Environment.NewLine);
// 				throw new Exception("GetAll called multiple times for type " + typeof(T)+" previous was from:"+ simplifiedStackTrace);
// 			}
// 			
// 			_getAllCalled.Add(typeof(T), System.Environment.StackTrace);
// #endif
			return GetAllNoCheck<T>();
		}

		public IReadOnlyList<T> GetAllNoCheck<T>() where T : BasicDomainEntity
		{
			var result = _storage.Values.SelectMany(x => x)
			                     .Where(x => x.GetType() == typeof(T))
			                     .Cast<T>()
			                     .ToList();
			return result;
		}

		public IReadOnlyList<T> GetAll<T>(IDomainQuery<T> whereQuery) where T : BasicDomainEntity
		{
			var items = GetAllNoCheck<T>();
			var func = whereQuery.GetExpression(QueryProcessorType.Linq).Compile();
			var list = items.Where(func).ToList();
			return list;
		}

		public IReadOnlyList<T> GetAll<T>(string query, params KeyValuePair<string, object>[] queryParameters) 
		{
			throw new NotImplementedException();
		}

		public IReadOnlyList<TProjectionDto> GetAll<TDataType, TProjectionDto>(QueryOver<TDataType> query) where TDataType : BasicDomainEntity
		{
			throw new NotImplementedException();
		}

		void IRepository.Save<T>(T entity)
		{
			if (entity.Id == 0)
			{
				entity.Id = (int)Interlocked.Increment(ref _nextId);
                _storage.Add(entity.Id, new List<object> { entity });
            }
            else if (!_storage.ContainsKey(entity.Id))
            {
                throw new Exception("Tried to update " + typeof(T).Name + " having id " + entity.Id + " but that entity is not in the repository.");
            }

			var user = entity as User;
			if (!(user is null) && string.IsNullOrEmpty(user.Key))
			{
				user.Key = User.CreateKey(user.LoginName);
			}
			var legalAssistant = entity as LegalAssistant;
			if (!(legalAssistant is null) && string.IsNullOrEmpty(legalAssistant.Key))
			{
				legalAssistant.Key = User.CreateKey(legalAssistant.LoginName);
			}
			var attorney = entity as Attorney;
			if (!(attorney is null) && string.IsNullOrEmpty(attorney.Key))
			{
				attorney.Key = User.CreateKey(attorney.LoginName);
			}

			UpdateBidirectionalLinks(entity);
            IoCUtility.GetInstance<ICaseIndexer>().UpdateIndex(new []{entity});
		}

		public void SaveOrUpdate<T>(T entity) where T : DomainEntity<T>
		{
			((IRepository)this).Save(entity);
		}

		public IReadOnlyList<T> GetAll<T>(IDomainCriterion<T> restrictions) where T : BasicDomainEntity
		{
			var items = GetAllNoCheck<T>();
			var func = restrictions.UnitTestExpression.Compile();
			var list = items.Where(func).ToList();
			return list;
		}

		private void UpdateBidirectionalLinks<T>(DomainEntity<T> entity) where T : DomainEntity<T>
		{
			var name = entity.GetType().Name;
			switch (name)
			{
				case nameof(BankruptcyCase):
				{
					var bankruptcyCase = entity as BankruptcyCase;
					Debug.Assert(!(bankruptcyCase is null), nameof(bankruptcyCase) + " is null");
					foreach (var @case in bankruptcyCase.Cases)
					{
						@case.Bankruptcies.Add(bankruptcyCase);
					}
				}
					break;
                case nameof(Party):
                    break;
				case nameof(Case):
				{
					var @case = entity as Case;
					Debug.Assert(!(@case is null), nameof(@case) + " is null");
					foreach (var bankruptcyCase in @case.Bankruptcies)
					{
						bankruptcyCase.Cases.Add(@case);
					}

                    foreach (var tract in @case.Tracts.Where(x => x.Id == 0))
                    {
                        SaveOrUpdate(tract);
                    }
                }
					break;
				case nameof(TractPropertyAccount):
				{
					var tractPropertyAccount = entity as TractPropertyAccount;
					Debug.Assert(!(tractPropertyAccount is null), nameof(tractPropertyAccount) + " is null");
                    // ReSharper disable once ConstantConditionalAccessQualifier
                    tractPropertyAccount.Tract?.TractPropertyAccounts.Add(tractPropertyAccount);

                    foreach (var tractTaxRecord in tractPropertyAccount.TractTaxRecords.Where(x => x.Id == 0))
                    {
                        SaveOrUpdate(tractTaxRecord);
                    }
                }
					break;
				case nameof(BankruptcyPropertyAccount):
				{
					var bankruptcyPropertyAccount = entity as BankruptcyPropertyAccount;
					Debug.Assert(!(bankruptcyPropertyAccount is null), nameof(bankruptcyPropertyAccount) + " is null");
					bankruptcyPropertyAccount.BankruptcyTract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);
				}
					break;
				case nameof(Jurisdiction):
				{
					var jurisdiction = entity as Jurisdiction;
// ReSharper disable PossibleNullReferenceException
					foreach (var subjurisdiction in jurisdiction.Subjurisdictions)
// ReSharper restore PossibleNullReferenceException
					{
						subjurisdiction.Jurisdiction = jurisdiction;
					}
				}
					break;
				case nameof(Subjurisdiction):
				{
					var subjurisdiction = entity as Subjurisdiction;
					Debug.Assert(!(subjurisdiction is null), nameof(subjurisdiction) + " is null");
					subjurisdiction.Jurisdiction.Subjurisdictions.Add(subjurisdiction);
				}
					break;
				case nameof(TractTaxRecord):
				{
					var tractTaxRecord = entity as TractTaxRecord;
					Debug.Assert(!(tractTaxRecord is null), nameof(tractTaxRecord) + " is null");
					tractTaxRecord.TractPropertyAccount.TractTaxRecords.Add(tractTaxRecord);
				}
					break;
				case nameof(BankruptcyTaxRecord):
				{
					var bankruptcyTaxRecord = entity as BankruptcyTaxRecord;
					Debug.Assert(!(bankruptcyTaxRecord is null), nameof(bankruptcyTaxRecord) + " is null");
					bankruptcyTaxRecord.BankruptcyPropertyAccount.BankruptcyTaxRecords.Add(bankruptcyTaxRecord);
				}
					break;
				case nameof(JudgmentTaxRecord):
				{
					var judgmentTaxRecord = entity as JudgmentTaxRecord;
					Debug.Assert(!(judgmentTaxRecord is null), nameof(judgmentTaxRecord) + " is null");
					judgmentTaxRecord.TractPropertyAccount.JudgmentTaxRecords.Add(judgmentTaxRecord);
				}
					break;
				case nameof(BankruptcyClaimTaxRecord):
				{
					var bankruptcyClaimTaxRecord = entity as BankruptcyClaimTaxRecord;
					Debug.Assert(!(bankruptcyClaimTaxRecord is null), nameof(bankruptcyClaimTaxRecord) + " is null");
					bankruptcyClaimTaxRecord.BankruptcyPropertyAccount.BankruptcyClaimTaxRecords.Add(bankruptcyClaimTaxRecord);
				}
					break;
				case nameof(Defendant):
				{
					var defendant = entity as Defendant;
					Debug.Assert(!(defendant is null), nameof(defendant) + " is null");
                    defendant.Case.Defendants.Add(defendant);
                    }
					break;
				case nameof(Tract):
				{
					var tract = entity as Tract;
					Debug.Assert(!(tract is null), nameof(tract) + " is null");
					foreach (var defendant in tract.Defendants)
					{
						defendant.LinkTract(tract);
					}
					foreach (var tractPropertyAccount in tract.TractPropertyAccounts)
					{
						tractPropertyAccount.Tract = tract;
                        if (tractPropertyAccount.Id == 0)
                        {
                            SaveOrUpdate(tractPropertyAccount);
                        }
					}
				}
					break;
				case nameof(BankruptcyTract):
				{
					var bankruptcyTract = entity as BankruptcyTract;
					Debug.Assert(!(bankruptcyTract is null), nameof(bankruptcyTract) + " is null");
					foreach (var bankruptcyPropertyAccount in bankruptcyTract.BankruptcyPropertyAccounts)
					{
						bankruptcyPropertyAccount.BankruptcyTract = bankruptcyTract;
					}
				}
					break;
				case nameof(Answer):
				{
					var answer = entity as Answer;
					Debug.Assert(!(answer is null), nameof(answer) + " is null");
					foreach (var defendant in answer.Defendants)
					{
						defendant.Answers.Add(answer);
					}
					answer.Case.Answers.Add(answer);
				}
					break;
				case nameof(Sale):
				{
					var sale = entity as Sale;
					var field = typeof(Case).GetField("_saleCases", BindingFlags.NonPublic | BindingFlags.Instance);
					Debug.Assert(!(sale is null), nameof(sale) + " is null");
					foreach (var saleCase in sale.Cases)
					{
						Debug.Assert(!(field is null), nameof(field) + " is null");
						var list = (IList<SaleCase>)field.GetValue(saleCase.Case);
						if (list is null)
						{
							list = new List<SaleCase>();
							field.SetValue(saleCase.Case, list);
						}
						if (saleCase.Id == 0)
						{
							var repository = this as IRepository;
							repository.Save(saleCase);
						}

                        if (list.All(x => x.Id != saleCase.Id))
                        {
                            list.Add(saleCase);
                        }
                    }
					var field1 = typeof(Tract).GetField("_saleTracts", BindingFlags.NonPublic | BindingFlags.Instance);
// ReSharper disable PossibleNullReferenceException
					foreach (var saleTract in sale.Tracts)
// ReSharper restore PossibleNullReferenceException
					{
						// ReSharper disable PossibleNullReferenceException
						var list = (IList<SaleTract>)field1.GetValue(saleTract.Tract);
						if (list is null)
						{
							list = new List<SaleTract>();
							field1.SetValue(saleTract.Tract, list);
						}
						if (!list.Contains(saleTract))
						{
							list.Add(saleTract);
						}
					}
				}
					break;
				case nameof(SaleCase):
				{
					var saleCase = entity as SaleCase;
					var field = typeof(Case).GetField("_saleCases", BindingFlags.NonPublic | BindingFlags.Instance);
// ReSharper disable PossibleNullReferenceException
					var list = (IList<SaleCase>)field.GetValue(saleCase.Case);
					if (list is null)
					{
						list = new List<SaleCase>();
						field.SetValue(saleCase.Case, list);
					}
					if (!list.Contains(saleCase))
					{
						list.Add(saleCase);
					}
				}
					break;
				case nameof(SaleTract):
				{
					var saleTract = entity as SaleTract;
					var field = typeof(Tract).GetField("_saleTracts", BindingFlags.NonPublic | BindingFlags.Instance);
// ReSharper disable PossibleNullReferenceException
					var list = (IList<SaleTract>)field.GetValue(saleTract.Tract);
// ReSharper restore PossibleNullReferenceException
					if (list is null)
					{
						list = new List<SaleTract>();
						field.SetValue(saleTract.Tract, list);
					}
					if (!list.Contains(saleTract))
					{
						list.Add(saleTract);
					}
				}
					break;
				case nameof(Setting):
				{
					var setting = entity as Setting;
// ReSharper disable PossibleNullReferenceException
					foreach (var settingCase in setting.Cases)
// ReSharper restore PossibleNullReferenceException
					{
						if (settingCase.Id == 0)
						{
							var repository = this as IRepository;
							var settingCasesField = typeof(Case).GetField("_settingCases", BindingFlags.NonPublic | BindingFlags.Instance);
// ReSharper disable PossibleNullReferenceException
							var settingCases = (IList<SettingCase>)settingCasesField.GetValue(settingCase.Case) ?? new List<SettingCase>();
// ReSharper restore PossibleNullReferenceException
							settingCases.Add(settingCase);
							repository.Save(settingCase);
						}
						settingCase.Setting = setting;
					}
				}
					break;
				case nameof(SettingCase):
				{
					var settingCase = entity as SettingCase;
					var field = typeof(Setting).GetField("_cases", BindingFlags.NonPublic | BindingFlags.Instance);
// ReSharper disable PossibleNullReferenceException
					var list = (IList<SettingCase>)field.GetValue(settingCase.Setting);
// ReSharper restore PossibleNullReferenceException
					if (list is null)
					{
						list = new List<SettingCase>();
						field.SetValue(settingCase.Setting, list);
					}
					if (!list.Contains(settingCase))
					{
						list.Add(settingCase);
					}
				}
					break;
				case nameof(CaseSet):
				{
					var caseSet = entity as CaseSet;
// ReSharper disable PossibleNullReferenceException
					foreach (var caseSetCase in caseSet.Cases)
// ReSharper restore PossibleNullReferenceException
					{
						if (caseSetCase.Id == 0)
						{
							var repository = this as IRepository;
							repository.Save(caseSetCase);
						}
						caseSetCase.CaseSet = caseSet;
					}
				}
					break;
				case nameof(CaseSetCase):
				{
					var caseSetCase = entity as CaseSetCase;
					var field = typeof(CaseSet).GetField("_cases", BindingFlags.NonPublic | BindingFlags.Instance);
// ReSharper disable PossibleNullReferenceException
					var list = (IList<CaseSetCase>)field.GetValue(caseSetCase.CaseSet);
// ReSharper restore PossibleNullReferenceException
					if (list is null)
					{
						list = new List<CaseSetCase>();
						field.SetValue(caseSetCase.CaseSet, list);
					}
					if (!list.Contains(caseSetCase))
					{
						list.Add(caseSetCase);
					}
				}
					break;
				case nameof(User):
				{
					var user = entity as User;
					// ReSharper disable PossibleNullReferenceException
					foreach (var userSelectedCase in user.SelectedCases)
						// ReSharper restore PossibleNullReferenceException
					{
						userSelectedCase.User = user;
					}
				}
					break;
				case nameof(UserSelectedCase):
				{
					var userSelectedCase = entity as UserSelectedCase;
					// ReSharper disable PossibleNullReferenceException
					userSelectedCase.User.SelectedCases.Add(userSelectedCase);
					// ReSharper restore PossibleNullReferenceException
				}
					break;
			}
		}

		public void WhatDoIHave()
		{
			Console.WriteLine("-- Repository contains the following:");
			foreach (var list in _storage)
			{
				foreach (var item in list.Value)
				{
					Console.WriteLine("\t"+item.GetType()+" with id "+list.Key);
				}
			}
			Console.WriteLine("-- end repository contents");
		}

		public IReadOnlyList<Record> ExecuteRawSqlQuery(IRawSqlQuery query, int? timeout = null)
		{
			throw new NotImplementedException();
		}

		public void ClearGetAllCalledTracking()
		{
			_getAllCalled.Clear();
		}
	}
}