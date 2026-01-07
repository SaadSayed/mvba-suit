import { FormWidth } from '../interfaces';
import { Select } from '../Select';
import { PARTY_TYPE } from '../../../app/constants/PARTY_TYPE';

export interface Props {
    name?: string;
    label?: string;
    placeholder?: string;
    onBlur?: () => void;
    id?: string;
}

export const PartyType = (props: Props) => {
    const name = props.name ?? 'PartyType';
    return (
        <Select
            label={props.label ?? 'Party Type'}
            name={name}
            list={PARTY_TYPE}
            formWidth={FormWidth.XSmall}
            placeholder={props.placeholder ?? ''}
            onBlur={props.onBlur}
        />
    );
};
