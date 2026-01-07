using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration
{
    public static class TemplateGeneratorQueries
    {
        [NotNull]
        public static IList<DocumentGenerationStepResult> ExecuteDocumentGenerationSteps2<TInterfaceType>(this IEnumerable<DocumentType> documentTypes, Func<Tuple<DocumentType, TInterfaceType>, DocumentGenerationStepResult> action, IList<TInterfaceType> templateGenerationStepTypes)
        {
            var stepsToPerformInOrder = documentTypes.GetStepsToPerformInOrder(templateGenerationStepTypes).ToList();
            var validationSteps = stepsToPerformInOrder.GetValidationSteps();

            var errorsEncounteredDuringValidation = validationSteps.PerformWhileValid(action).ToList();
            if (errorsEncounteredDuringValidation.Any())
            {
                return errorsEncounteredDuringValidation;
            }

            var workingSteps = stepsToPerformInOrder.GetWorkingSteps();
            var errorsEncounteredDuringGeneration = workingSteps.PerformWhileValid(action).ToList();
            return errorsEncounteredDuringGeneration;
        }

        public static IList<DocumentGenerationStepResult> ExecuteDocumentGenerationSteps<TInterfaceType>(this IEnumerable<DocumentType> documentTypes, Func<Tuple<DocumentType, TInterfaceType>, IEnumerable<DocumentGenerationStepResult>> action, IList<TInterfaceType> templateGenerationStepTypes)
        {
            var stepsToPerformInOrder = documentTypes.GetStepsToPerformInOrder(templateGenerationStepTypes).ToList();
            var validationSteps = stepsToPerformInOrder.GetValidationSteps();

            var errorsEncounteredDuringValidation = validationSteps.PerformWhileValid(action).ToList();
            if (errorsEncounteredDuringValidation.Any())
            {
                return errorsEncounteredDuringValidation;
            }

            var workingSteps = stepsToPerformInOrder.GetWorkingSteps();
            var errorsEncounteredDuringGeneration = workingSteps.PerformWhileValid(action).ToList();
            return errorsEncounteredDuringGeneration;
        }

        private static IEnumerable<Tuple<DocumentType, TInterfaceType>> GetStepsToPerformInOrder<TInterfaceType>(this IEnumerable<DocumentType> documentTypes, IList<TInterfaceType> templateGenerationStepTypes)
        {
            var steps = (
                    from documentType in documentTypes
                    where !(documentType is null)
                    from stepInterface in documentType.InterfaceTypesOfStepsToPerformInOrder
                    from step in templateGenerationStepTypes
// ReSharper disable once UseMethodIsInstanceOfType
                    where stepInterface.IsAssignableFrom(step.GetType())
                    select new Tuple<DocumentType, TInterfaceType>(documentType, step))
                .ToList();
            return steps;
        }

        private static IEnumerable<Tuple<DocumentType, TInterfaceType>> GetValidationSteps<TInterfaceType>(this IEnumerable<Tuple<DocumentType, TInterfaceType>> stepsToPerformInOrder)
        {
            var validationSteps = stepsToPerformInOrder
                .Where(x => x.Item2 is IVerifyTemplateGenerationStep)
                .ToList();
            return validationSteps;
        }

        private static IEnumerable<Tuple<DocumentType, TInterfaceType>> GetWorkingSteps<TInterfaceType>(this IEnumerable<Tuple<DocumentType, TInterfaceType>> stepsToPerformInOrder)
        {
            var workingSteps = stepsToPerformInOrder
                .Where(x => !(x.Item2 is IVerifyTemplateGenerationStep))
                .ToList();
            return workingSteps;
        }

        private static IEnumerable<DocumentGenerationStepResult> PerformWhileValid<TInterfaceType>(this IEnumerable<Tuple<DocumentType, TInterfaceType>> steps, Func<Tuple<DocumentType, TInterfaceType>, DocumentGenerationStepResult> action)
        {
// ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var stepsForaDocumentType in steps.GroupBy(x => x.Item1))
            {
                var result = stepsForaDocumentType
                    .Select(action)
                    .FirstOrDefault(step => !step.Result.IsValid);
                if (!(result is null))
                {
                    yield return result;
                }
            }
        }

        private static IEnumerable<DocumentGenerationStepResult> PerformWhileValid<TInterfaceType>(this IEnumerable<Tuple<DocumentType, TInterfaceType>> steps, Func<Tuple<DocumentType, TInterfaceType>, IEnumerable<DocumentGenerationStepResult>> action)
        {
            foreach (var stepsForaDocumentType in steps.GroupBy(x => x.Item1))
            {
                foreach (var step in stepsForaDocumentType)
                {
                    var results = action(step);
                    var result = results.FirstOrDefault(x => !x.Result.IsValid);
                    if (!(result is null))
                    {
                        yield return result;
                        break;
                    }
                }
            }
        }
    }
}