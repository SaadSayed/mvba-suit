import { COUNTRY_LIST } from '../../../app/constants/COUNTRY_LIST';
import { Select } from '../Select';
import { FormWidth } from '../interfaces';

export interface Props {
    name?: string;
    label?: string;
    placeholder?: string;
    onBlur?: () => void;
    id?: string;
}

// Consider if this field 
export const Country = (props: Props) => {
    return (
        <Select
            id={props.id ?? 'Country'}
            label={props.label ?? 'Country'}
            name={props.name ?? 'Country'}
            list={COUNTRY_LIST}
            formWidth={FormWidth.Medium}
            placeholder={props.placeholder ?? ''}
            onBlur={props.onBlur}
        />
    );
}