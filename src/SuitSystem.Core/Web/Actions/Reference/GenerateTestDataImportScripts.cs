using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

using FluentNHibernate.Cfg;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using NHibernate;
using NHibernate.Metadata;
using NHibernate.Persister.Collection;
using NHibernate.Type;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings.Components;
using SuitSystem.Core.Domain.Mappings.Conventions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Utilities;

using Environment = NHibernate.Cfg.Environment;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GenerateTestDataImportScripts : RequestHandler<GenerateTestDataImportScripts.Request, Alert>
    {
        private static void GenerateSqlFile<T>(int fileSortNumber, Expression<Func<T, object>> manyToManyPropertyToExport = null)
            where T : DomainEntity
        {
            var sqlScript = GenerateInsertScript(manyToManyPropertyToExport);
            var fileName = GetScriptFileName<T>(fileSortNumber);
            File.WriteAllText(Path.Combine(PathUtility.DatabaseUpdateScripts, fileName), sqlScript);
        }

        private static string GetScriptFileName<T>(int fileSortNumber)
            where T : class
        {
            var fileName = RunDatabaseUpdateScripts.ScriptPrefix;
            fileName += fileSortNumber;
            fileName += "_Import_" + typeof(T) + ".sql";
            return fileName;
        }

        private static string  GenerateInsertScript<T>([CanBeNull] Expression<Func<T, object>> manyToManyPropertyToExport)
            where T : DomainEntity
        {
            var manyToManyPropertyNamesToExport = new Dictionary<string, object>();
            if (!(manyToManyPropertyToExport is null))
            {
                var propertyName = Reflection.GetPropertyName(manyToManyPropertyToExport);
                manyToManyPropertyNamesToExport.Add(propertyName, "");
            }

            var sessionFactory = GetSessionFactory();
            using (var session = sessionFactory.OpenSession())
            {
                var entities = session.QueryOver<T>().List();
                var metadata = sessionFactory.GetClassMetadata(typeof(T));
                var wroteSet = false;

                var sqlScript = new StringBuilder();
                foreach (var set in entities.OrderBy(x => x.Id).InSetsOf(500)) // can't insert more than 1000 at a time
                {
                    if (wroteSet)
                    {
                        sqlScript.AppendLine(""); // visual break between insert scripts
                    }

                    wroteSet = true;
                    var wroteColumnNamesStatement = false;
                    var wroteM2mColumnNamesStatement = false;
                    var m2mSqlScript = new StringBuilder();
                    foreach (var entity in set) // order by makes the file changes easy to find with diff
                    {
                        var columnsAndValues = GetColumnsAndValues(sessionFactory, metadata, entity, manyToManyPropertyNamesToExport);

                        var (columnNamesStatement, valuesStatement) = GenerateInsertStatement(typeof(T).Name, columnsAndValues.ToList());
                        if (!wroteColumnNamesStatement)
                        {
                            sqlScript.Append(columnNamesStatement);
                            wroteColumnNamesStatement = true;
                        }
                        else
                        {
                            sqlScript.AppendLine(","); // end previous values line
                        }

                        sqlScript.Append(valuesStatement);

                        if (manyToManyPropertyNamesToExport.Any())
                        {
                            foreach (var key in manyToManyPropertyNamesToExport.Keys)
                            {
                                if (manyToManyPropertyNamesToExport[key] is string)
                                {
                                    continue; // no data
                                }

                                var (tableName, data) = ((string tableName, List<Dictionary<string, object>> list))manyToManyPropertyNamesToExport[key];
                                foreach (var m2mColumnsAndValues in data)
                                {
                                    var (m2mColumnNamesStatement, m2mValuesStatement) = GenerateInsertStatement(tableName, m2mColumnsAndValues);
                                    if (!wroteM2mColumnNamesStatement)
                                    {
                                        m2mSqlScript.Append(m2mColumnNamesStatement);
                                        wroteM2mColumnNamesStatement = true;
                                    }
                                    else
                                    {
                                        m2mSqlScript.AppendLine(","); // end previous values line
                                    }

                                    m2mSqlScript.Append(m2mValuesStatement);
                                }
                            }
                        }
                    }

                    sqlScript.AppendLine(";"); // end final values line
                    if (wroteM2mColumnNamesStatement)
                    {
                        sqlScript.AppendLine(); // blank space before secondary table data
                        sqlScript.Append(m2mSqlScript);
                        sqlScript.AppendLine(";"); // end final values line
                    }
                } // sets

                var script = new StringBuilder();

                script.Append($@"declare @numRows int

select @numRows = count(*)
from [{typeof(T).Name}]

if (@numRows < 5)
begin
    delete from [{typeof(T).Name}];
    exec('
");

                script.Append(sqlScript.ToString().Replace("'", "''")); // escape the script for exec

                script.Append(@"
    ')
end");

                return script.ToString();
            }
        }

        private static Dictionary<string, object> GetColumnsAndValues<T>(ISessionFactory sessionFactory, IClassMetadata metadata, T entity, IDictionary<string, object> manyToManyPropertyNamesToExport)
        {
            var columnsAndValues = new Dictionary<string, object>
            {
                // Add identifier
                { metadata.IdentifierPropertyName, metadata.GetIdentifier(entity) }
            };

            for (var i = 0; i < metadata.PropertyNames.Length; i++)
            {
                var propertyName = metadata.PropertyNames[i];
                var propertyValue = metadata.GetPropertyValue(entity, propertyName);
                var propertyType = metadata.PropertyTypes[i];
                if (propertyType.IsCollectionType)
                {
                    HandleCollectionProperty(propertyName, propertyType, propertyValue, manyToManyPropertyNamesToExport, sessionFactory, entity, (int)metadata.GetIdentifier(entity));
                }
                else if (propertyType.IsEntityType)
                {
                    HandleEntityProperty(columnsAndValues, propertyName, propertyValue);
                }
                else if (propertyType is ComponentType componentType)
                {
                    HandleComponentProperty(columnsAndValues, componentType, propertyName, propertyValue, entity);
                }
                else
                {
                    columnsAndValues.Add(propertyName, propertyValue);
                }
            }

            return columnsAndValues;
        }

        private static void HandleCollectionProperty(string propertyName, IType propertyType, object propertyValue, IDictionary<string, object> manyToManyPropertyNamesToExport, ISessionFactory sessionFactory, object entity, int identifier)
        {
            // Skip collections
            if (!manyToManyPropertyNamesToExport.ContainsKey(propertyName))
            {
                return;
            }

            if (!(propertyType is CollectionType collectionType))
            {
                throw new InvalidOperationException($"Property '{propertyName}' is not a collection type.");
            }

            var role = collectionType.Role; // This is the role of the collection
            var collectionMetadata = sessionFactory.GetCollectionMetadata(role);
            // ReSharper disable once IdentifierTypo
            if (!(collectionMetadata is BasicCollectionPersister collectionPersister))
            {
                throw new InvalidOperationException($"Property '{propertyName}' is not a "+nameof(BasicCollectionPersister)+" type - don't know how to get the Table name from "+collectionMetadata.GetType());
            }

            var tableName = collectionPersister.TableName;

            var domainEntities = ((IEnumerable<DomainEntity>)propertyValue).ToList();
            if (!domainEntities.Any())
            {
                manyToManyPropertyNamesToExport.Remove(propertyName); // nothing to do here
                manyToManyPropertyNamesToExport[propertyName] = "";
                return;
            }

            var entityName = entity.GetType().Name;
            var otherTypeName = domainEntities.First().GetType().Name.Replace("Proxy", "");
            var list = new List<Dictionary<string, object>>();
            foreach (var domainEntity in domainEntities.OrderBy(x=>x.Id)) // order by makes the file changes easy to find with diff
            {
                var columnsAndValues = new Dictionary<string, object>
                {
                    { entityName+"_Id", identifier },
                    { otherTypeName + "_Id", domainEntity.Id }
                };
                list.Add(columnsAndValues);
            }

            var valueTuple = (tableName, list);
            manyToManyPropertyNamesToExport[propertyName] = valueTuple;
        }

        private static void HandleEntityProperty(IDictionary<string, object> columnsAndValues, string propertyName, object propertyValue)
        {
            if (propertyValue is null)
            {
                columnsAndValues.Add(propertyName + "_Id", null); // Handle null reference
            }
            else
            {
                var e = (DomainEntity)propertyValue;
                var referencedId = e.Id;
                columnsAndValues.Add(propertyName + "_Id", referencedId); // this is our convention
            }
        }

        private static void HandleComponentProperty<T>(IDictionary<string, object> columnsAndValues, ComponentType componentType, string propertyName, object propertyValue, T entity)
        {
            var componentPropertyNames = componentType.PropertyNames;
            for (var index = 0; index < componentType.PropertyNames.Length; index++)
            {
                var value = componentType.GetPropertyValue(propertyValue, index);
                if (entity is USAttorney)
                {
                    // federal attorney field names do not follow convention
                    columnsAndValues.Add($"{componentPropertyNames[index]}", value);
                }
                else
                {
                    columnsAndValues.Add($"{propertyName}{componentPropertyNames[index]}", value); // this is our convention
                }
            }
        }

        private static (string, string) GenerateInsertStatement(string tableName, IReadOnlyCollection<KeyValuePair<string, object>> keyValuesInOrder)
        {
            var scriptColumnNames = new StringBuilder();
            scriptColumnNames.Append($"   INSERT INTO [{tableName}] (");
            scriptColumnNames.Append(string.Join(", ", keyValuesInOrder.Select(k => $"[{k.Key}]")));
            scriptColumnNames.AppendLine(") VALUES");

            var scriptValues = new StringBuilder();
            scriptValues.Append("   (");
            {
                var valueStrings = new List<string>();
                foreach (var value in keyValuesInOrder.Select(x => x.Value))
                {
                    valueStrings.Add(FormatSqlValue(value));
                }

                scriptValues.Append(string.Join(", ", valueStrings));
            }
            scriptValues.Append(")");
            
            return (scriptColumnNames.ToString(), scriptValues.ToString());
        }

        private static string FormatSqlValue(object value)
        {
            if (value is null)
            {
                return "NULL";
            }

            if (value is string)
            {
                return $"'{value.ToString().Replace("'", "''")}'";
            }

            if (value is DateTime dateTime)
            {
                return $"'{dateTime:yyyy-MM-dd HH:mm:ss}'";
            }

            if (value is NamedConstant namedConstant)
            {
                return $"'{namedConstant.Key}'";
            }

            if (value is bool b)
            {
                return b ? "1" : "0";
            }

            return value.ToString();
        }

        private static ISessionFactory GetSessionFactory()
        {
            // adapted from SessionFactoryBuilder
            var sessionFactory = Fluently.Configure()
                .Database(IoCUtility.GetInstance<IMediator>().Send(new BuildMsSqlServerConfiguration.Request()).Result)
                .Mappings(mapping => mapping.FluentMappings
                    .AddFromAssemblyOf<AddressMap>()
                    .Conventions.Add<IdGenerationConvention>()
                    .Conventions.Add<CollectionAccessConvention>()
                    .Conventions.Add<ReferenceConvention>()
                    .Conventions.Add<ManyToManyConvention>())
                .ExposeConfiguration(c => c.SetProperty(Environment.BatchSize, "1"))
                .ExposeConfiguration(c => c.SetProperty(Environment.ShowSql, "false"))
                .ExposeConfiguration(c => c.SetProperty(Environment.CommandTimeout, TimeSpan.FromMinutes(2).TotalSeconds.ToString()))
                .BuildSessionFactory();
            return sessionFactory;
        }

        protected override Alert Handle(Request request)
        {
            GenerateSqlFile<Hold>(10);

            GenerateSqlFile<Office>(20);

            GenerateSqlFile<User>(30);
            GenerateSqlFile<Attorney>(32);
            GenerateSqlFile<LegalAssistant>(34);

            GenerateSqlFile<USAttorney>(40);
            GenerateSqlFile<County>(42);
            GenerateSqlFile<StateCourt>(44, x => x.Counties);

            GenerateSqlFile<Jurisdiction>(50, x => x.FilingCounties);
            GenerateSqlFile<JurisdictionPropertyType>(52);
            GenerateSqlFile<Entity>(54);
            GenerateSqlFile<Subjurisdiction>(56);
            GenerateSqlFile<SubjurisdictionCollectionFee>(58);

            var alert = Alert.Success("Scripts were successfully generated");
            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}