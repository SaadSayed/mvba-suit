import { IRHFComponentProps, FormWidth } from "../interfaces";
import { Select } from "../Select";

export const MONTH_LIST = [
    { value: '1', label: "January" },
    { value: '2', label: "February" },
    { value: '3', label: "March" },
    { value: '4', label: "April" },
    { value: '5', label: "May" },
    { value: '6', label: "June" },
    { value: '7', label: "July" },
    { value: '8', label: "August" },
    { value: '9',label: "September" },
    { value: '10', label: "October" },
    { value: '11', label: "November" },
    { value: '12', label: "December" },
];

export const MonthSelector = <T, >(props: IRHFComponentProps<T>) => {
    return <>
        <Select<T>
            name={props.name}
            label={props.label || ''}
            list={MONTH_LIST}
            placeholder={props.placeholder || 'Select Month'}
            formWidth={props.formWidth || FormWidth.XSmall}
            isDisabled={props.isDisabled}
            info={props.info}
        />
    </>;
}