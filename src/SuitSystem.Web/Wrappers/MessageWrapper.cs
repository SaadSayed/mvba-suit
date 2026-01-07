using SuitSystem.Core;
using SuitSystem.Core.Service;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Wrappers
{
    public class MessageWrapper : IMessageWrapper
    {
        private readonly AuditControllerBase _messageContainer;

        [System.Diagnostics.DebuggerStepThrough]
        public MessageWrapper(AuditControllerBase messageContainer)
        {
            _messageContainer = messageContainer;
        }

        public Alert Message
        {
            get => _messageContainer.Alert;
            set => _messageContainer.Alert = value;
        }
    }
}