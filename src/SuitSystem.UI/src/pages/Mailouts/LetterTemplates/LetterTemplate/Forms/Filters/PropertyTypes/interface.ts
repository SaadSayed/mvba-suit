import { IListOption } from "../../../../../../../app/interfaces/IListOption";
import { propertyTypesValidationSchema } from "./validation";
import * as yup from 'yup';

export type IPropertyTypesFormData = yup.Asserts<typeof propertyTypesValidationSchema>;
export type IPropertyTypesFormNames = keyof IPropertyTypesFormData;

export type IPropertyType = 'real' | ' personal' | 'oil' | 'mobilehome' | 'other' | 'unknown'

export interface IPropertyTypes { 
    propertyTypes: IListOption[];
}