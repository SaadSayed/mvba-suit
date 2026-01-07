using System;
using System.Security.Principal;

using JetBrains.Annotations;

using log4net;

namespace SuitSystem.Core.Service
{
    public sealed class AppPoolUserImpersonator : IDisposable
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        [CanBeNull]
        private readonly WindowsImpersonationContext _context;

        //source: http://stackoverflow.com/questions/125096/can-i-turn-off-impersonation-just-in-a-couple-instances
        public AppPoolUserImpersonator()
        {
            try
            {
                var windowsIdentity = WindowsIdentity.GetCurrent();
                // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                if (windowsIdentity.IsSystem == false)
                {
                    _context = WindowsIdentity.Impersonate(IntPtr.Zero);
                }
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error(exception.Message, exception);
            }
        }

        public void Dispose()
        {
            try
            {
                _context?.Undo();
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error(exception.Message, exception);
            }
        }
    }
}