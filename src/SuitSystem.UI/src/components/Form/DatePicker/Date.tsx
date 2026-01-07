import { FormWidth } from '../interfaces';
import { Controller, useFormContext } from 'react-hook-form';
import { DatePicker as FluentDatePicker } from '@fluentui/react-datepicker-compat';
import { unionToString } from '../../../app/utilities/types/unionToString';
import { IDatePickerProps } from '.';
import { useStore } from '../../../app/stores/store';

const onFormatDate = (date?: Date): string => {
    if (!date) return '';
    const month = date.getMonth() + 1;
    const day = date.getDate();
    const displayDay = day < 10 ? `${day}` : day;
    const displayMonth = month < 10 ? `${month}` : month;
    const year = date.getFullYear();
    return !date ? '' : displayMonth + '/' + displayDay + '/' + year;
};

const onFormatLongDate = (date?: Date): string => {
    if (!date) return '';
    const month = date.getMonth() + 1;
    const day = date.getDate();
    const displayDay = day < 10 ? `0${day}` : day;
    const displayMonth = month < 10 ? `0${month}` : month;
    const year = date.getFullYear();
    return !date ? '' : displayMonth + '/' + displayDay + '/' + year;
};

/**
 * DatePicker
 * @param props
 * @returns
 */
export const Date = <T,>(props: IDatePickerProps<T>) => {
    const { control } = useFormContext();
    const { layoutStore } = useStore();
    const width = props.formWidth ? props.formWidth : FormWidth.XSmall;
    const name = unionToString(props.name);
    return (
        <Controller
            control={control}
            name={name}
            render={({ field: { onChange, value, onBlur, ref, disabled } }) => {
                return (
                    <FluentDatePicker
                        allowTextInput
                        placeholder="Select a date..."
                        id={name}
                        formatDate={
                            props.format === 'MM/dd/yyyy'
                                ? onFormatLongDate
                                : onFormatDate
                        }
                        value={value}
                        disabled={disabled}
                        onBlur={onBlur}
                        onSelectDate={onChange}
                        ref={ref}
                        size={layoutStore.fontSize}
                        style={{ width }}
                    />
                );
            }}
        />
    );
};
