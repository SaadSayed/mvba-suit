import { FormWidth } from '../interfaces';
import { Select } from '../Select';
import { PROPERTY_TYPES } from '../../../app/constants/PROPERTY_TYPES';
import { PROPERTY_TYPE_FORM_NAMES } from './interfaces';

export interface Props {
    name?: string;
    label?: string;
    placeholder?: string;
    onBlur?: () => void;
}

export const PropertyType = (props: Props) => {
    return (
        <Select
            label={props.label ?? 'Property Type:'}
            name={props.name ?? PROPERTY_TYPE_FORM_NAMES.PropertyType}
            list={PROPERTY_TYPES}
            formWidth={FormWidth.Small}
            placeholder={props.placeholder ?? ''}
            onBlur={props.onBlur}
        />
    );
};
