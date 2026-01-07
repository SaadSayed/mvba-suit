import { createContext } from "react";
import { UseFormReturn } from "react-hook-form";
import { IFormComment } from "../app/interfaces/IFormComment";

export enum FormAlignment {
    Horizontal = 'horizontal',
    Vertical = 'vertical'
}

export interface IFormContext {
    isDisabled: boolean;
    isModal: boolean;
    isView: boolean;
    // eslint-disable-next-line
    defaultValues: any;
    // eslint-disable-next-line
    currentValues: any;
    methods: UseFormReturn;
    updateComment?: (comment: string, id: string) => void;
}

// eslint-disable-next-line
const FormContext = createContext<IFormContext>({
} as IFormContext)
export default FormContext;