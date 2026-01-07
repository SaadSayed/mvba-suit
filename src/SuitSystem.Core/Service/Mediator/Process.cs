using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using log4net;

using MvbaCore;

namespace SuitSystem.Core.Service.Mediator
{
    public interface IProcessStep<in TProcessState>
    {
        [NotNull]
        Func<TProcessState, Notification> Execute { get; }
        string Name { get; }
        bool CanExecute([NotNull] TProcessState state);
    }

    public class ProcessStep<TProcessState> : IProcessStep<TProcessState>
    {
        public ProcessStep(string name, Func<TProcessState, Notification> execute, params Func<TProcessState, bool>[] preconditions)
        {
            Name = name;
            Preconditions = preconditions;
            Execute = execute;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public IEnumerable<Func<TProcessState, bool>> Preconditions { get; }

        public string Name { get; }

        public bool CanExecute(TProcessState state)
        {
            return Preconditions.All(x => x(state));
        }

        public Func<TProcessState, Notification> Execute { get; }
    }

    public class Process<TProcessState>
    {
	    private static readonly ILog logger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly IProcessStep<TProcessState>[] _steps;

        public Process(params IProcessStep<TProcessState>[] steps)
        {
            _steps = steps;
        }

        public static Process<TProcessState> For<TClassContainingStepFunctions>(TClassContainingStepFunctions parent)
        {
            var functions = parent.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
                .Where(x => x.ReturnType == typeof(ProcessStep<TProcessState>))
                .Where(x => x.GetParameters().Length == 0)
                .Select(x => x.Invoke(parent, null))
                .Cast<IProcessStep<TProcessState>>()
                .ToArray();
            if (functions.Length == 0)
            {
                throw new ArgumentException("Unexpectedly failed to find any process steps for " + parent.GetType().Name + ".");
            }
            return new Process<TProcessState>(functions);
        }

        public Notification Execute(TProcessState state)
        {
            if (_steps.Length != _steps.Select(x => x.Name).Distinct().Count())
            {
                var duplicates = _steps.GroupBy(x => x.Name).Where(x => x.Count() > 1).Select(x => x.Key).ToList();
                throw new ArgumentException("The following step(s) must have unique names: " + duplicates.Join(", "));
            }
            var executed = new List<string>(); // List so we know the execution order in the event of an exception
            bool anyExecuted;
            do
            {
                anyExecuted = false;
                foreach (var step in _steps)
                {
                    if (executed.Contains(step.Name))
                    {
                        continue;
                    }
                    if (!step.CanExecute(state))
                    {
                        continue;
                    }
                    Notification notification;
                    try
                    {
                        notification = step.Execute(state);
//                        Console.Error.WriteLine("Executed " + step.Name);
                    }
                    catch (Exception exception)
                    {
                        var errorMessage = "Exception " + exception.Message + " executing " + step.Name + ". Already executed: " + string.Join(", ", executed.Select(x => x.GetType().Name == nameof(String) ? x : x.GetType().Name));
                        Console.Error.WriteLine(errorMessage);
	                    logger.Error("MassMail: "+errorMessage+" \n"+exception.StackTrace);
                        return Notification.ErrorFor(errorMessage);
                    }
                    if (!notification.IsValid)
                    {
	                    var errorMessage = "Error executing " + step.Name + ". Already executed: " + string.Join(", ", executed.Select(x => x.GetType().Name == nameof(String) ? x : x.GetType().Name));
	                    logger.Error("MassMail: "+errorMessage+" - "+notification);
                        return notification;
                    }
                    anyExecuted = true;
                    executed.Add(step.Name);
                }
            } while (anyExecuted);
            var message = executed.Count + " of " + _steps.Length + " steps executed.";
//            Console.Error.WriteLine(message);
//	        logger.Log(NotificationSeverity.Info, "MassMail: "+message);
            return Notification.InfoFor(message);
        }
    }
}