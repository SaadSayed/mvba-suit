using System;
using System.Data;
using System.Data.Common;

using JetBrains.Annotations;

using log4net;

using MvbaCore;
using MvbaCore.Extensions;

using NHibernate;
using NHibernate.Engine;
using NHibernate.SqlTypes;
using NHibernate.UserTypes;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Domain.UserTypes
{
	public class NamedConstantUserType<T> : IUserType
		where T : NamedConstant<T>
    {
        public new bool Equals(object x, object y)
		{
			if (ReferenceEquals(x, y))
			{
				return true;
			}
			if (x is null || y is null)
			{
				return false;
			}

			return x.Equals(y);
		}

		public int GetHashCode(object x)
		{
			return x is null ? typeof(NamedConstant<T>).GetHashCode() + 397 : x.GetHashCode();
		}

        [CanBeNull]
        public object NullSafeGet(DbDataReader rs, string[] names, ISessionImplementor session, object owner)
		{
			var value = NHibernateUtil.String.NullSafeGet(rs, names[0], session);

			if (value is null)
			{
				return null;
			}
			var key = value.ToString();
			try
			{
				return NamedConstant<T>.GetFor(key).OrDefault();
			}
            catch (Exception ex)
            {
                LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel).Log(NotificationSeverity.Error, ex);
                return null;
            }
        }

		public void NullSafeSet(DbCommand cmd, object value, int index, ISessionImplementor session)
		{
			if (value is null)
			{
				((IDataParameter)cmd.Parameters[index]).Value = DBNull.Value;
			}
			else
			{
				var namedConstant = (NamedConstant<T>)value;
				((IDataParameter)cmd.Parameters[index]).Value = namedConstant.Key;
			}
		}

		public object DeepCopy(object value)
		{
			return value;
		}

		public object Replace(object original, object target, object owner)
		{
			return original;
		}

		public object Assemble(object cached, object owner)
		{
			return cached;
		}

		public object Disassemble(object value)
		{
			return value;
		}

		public SqlType[] SqlTypes => new[] { NHibernateUtil.String.SqlType };
		public Type ReturnedType => typeof(NamedConstant<T>);
		public bool IsMutable => false;
	}
}