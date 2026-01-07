import * as yup from 'yup';
import { claimantValidationSchema } from './validation';

export type IBankrtuptcyDocumentClaimantsFormData = yup.Asserts<
    typeof claimantValidationSchema
>;
export type IBankrtuptcyDocumentClaimantsFormNames =
    keyof IBankrtuptcyDocumentClaimantsFormData;

export interface IClaimantTract {
    id: string;
    label: string;
    caseBaseTax: string;
    caseTotalDue: string;
    caseYearsDue: string;
    claimBaseTax: string;
    claimTotalDue: string;
    claimYearsDue: string;
}
