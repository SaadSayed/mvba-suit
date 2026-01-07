import { IRHFComponentProps } from '../interfaces';
import {Date } from './Date';
import Wrapper from '../helpers/Wrapper';

/**
 * DatePicker
 * @param props
 * @returns
 */

export type DatePickerFormat = "MM/dd/yyyy" | "M/d/yyyy" ;

export interface IDatePickerProps<T> extends IRHFComponentProps<T> {
    format?: DatePickerFormat
}


export const DatePicker = <T, >(props: IDatePickerProps<T>) => {
    return (
        <Wrapper {...props}>
            <Date {...props} />
        </Wrapper>
    );
};
