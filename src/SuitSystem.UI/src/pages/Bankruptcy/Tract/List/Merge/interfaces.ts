import * as yup from 'yup';
import { mergeValidationSchema } from './validation';

export type IMergeTractsFormData = yup.Asserts<typeof mergeValidationSchema>;
export type IMergeTractsFormNames = keyof IMergeTractsFormData;