import { ReactNode } from "react";
import { IListOption } from "../../../app/interfaces/IListOption";
import { IRadioListOption } from "../../../app/interfaces/IRadioListOption";
import * as yup from 'yup';

export interface FormInputReturn<T> {
    component: ReactNode
    defaultValue: {
        [Key in keyof T]: string
    }
    validation: {
       [Key in keyof T]:  yup.StringSchema
    }
}

export interface FormInputDefinition {
    component?: 'input' | 'textarea';
    label: string;
    name: string;
    defaultValue?: string
    validation?: 'required'| 'none';
}

export interface FormBuilderProps {
    inputs: FormInputDefinition[]
    onSubmit: <T>(data: T) => void;

}