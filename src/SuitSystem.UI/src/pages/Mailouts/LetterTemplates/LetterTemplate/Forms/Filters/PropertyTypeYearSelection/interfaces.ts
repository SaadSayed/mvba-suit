import * as yup from 'yup';
import { constraintsValidationSchema } from './validation';
export type IPropertyTypeYearSelectionFormData = yup.Asserts<typeof constraintsValidationSchema>;
export type IPropertyTypeYearSelectionFormNames = keyof IPropertyTypeYearSelectionFormData;

// ILetter Type 
export interface IPropertyTypeYearSelection {
    realTaxBefore: string;
    realTaxAfter: string;
    personalTaxBefore: string;
    personalTaxAfter: string;
    oilTaxBefore: string;
    oilTaxAfter: string;
    mobileHomeTaxBefore: string;
    mobileHomeTaxAfter: string;
    otherTaxBefore: string;
    otherTaxAfter: string;
    unknownTaxBefore: string;
    unknownTaxAfter: string;
}