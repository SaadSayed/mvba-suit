import { useStore } from "../../../app/stores/store";
import { unionToString } from "../../../app/utilities/types/unionToString";
import { Select } from '../Select';
import { FormWidth } from '../interfaces';

export interface Props<T> {
    name?: T;
    label?: string;
    isDisabled?: boolean;
    placeholder?: string;
    onBlur?: () => void;
    id?: string;
}

export const County = <T, >(props: Props<T>) => {
    const {  commonStore } = useStore();
    const countyList = commonStore.countyList;
    const name = props.name ? unionToString(props.name) : 'County';
    return (
        <Select
            id={props.id ?? 'County'}
            label={props.label ?? 'County'}
            name={name}
            list={countyList}
            formWidth={FormWidth.Medium}
            placeholder={props.placeholder ?? ''}
            isDisabled={props.isDisabled ?? false}
            onBlur={props.onBlur}
        />
    );
}