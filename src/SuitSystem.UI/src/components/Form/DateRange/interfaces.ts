import { IRHFConfigProps } from "../interfaces";


export interface IDateRangeProps<T> extends IRHFConfigProps {
    endDateName: T;
    name: T;
    label: string;
}