using System;
using System.Security.Principal;
using System.Threading;

using JetBrains.Annotations;

namespace Tests.Fakes
{
	[UsedImplicitly]
	public class SystemServiceFake : ITestSystemService
	{
		private DateTime? _currentDateTime;
		private IPrincipal _currentUser;

		public IPrincipal CurrentUser => _currentUser ?? Thread.CurrentPrincipal;
		public DateTime CurrentDateTime
		{
			get
			{
				var random = new Random();
				// this should reduce date dependency breakages in tests
                var currentDateTime = _currentDateTime ?? DateTime.Now.AddDays(random.Next(365, 400));
                return currentDateTime;
			}
		}

		public string GetLoginName(IPrincipal principal)
		{
			if (principal is null)
			{
				principal = Thread.CurrentPrincipal;
			}
			var name = principal.Identity.Name;
			var loginName = name.Substring(name.IndexOf("\\", StringComparison.CurrentCulture) + 1);
			return loginName;
		}

		public void SetCurrentDateTime(DateTime? currentDateTime)
		{
			_currentDateTime = currentDateTime;
            if (_currentDateTime.HasValue && _currentDateTime.Value.Kind == DateTimeKind.Unspecified)
            {
                var dateTime = _currentDateTime.Value;
                _currentDateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second, DateTimeKind.Local);
            }
		}

		public void SetCurrentUser(IPrincipal user)
		{
			_currentUser = user;
		}
	}
}