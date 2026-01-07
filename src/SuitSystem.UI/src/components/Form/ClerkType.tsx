import { Select } from './Select';
import { FormWidth } from './interfaces';

export interface Props {
    name?: string;
    label?: string;
    placeholder?: string;
    onBlur?: () => void;  
    id?: string;
}

export const CLERK_TYPE_LIST = [
    { value: 'County Clerk', label: 'County Clerk' },
    { value: 'District Clerk', label: 'District Clerk' },
]

export const ClerkType = (props: Props) => {
    return (
        <Select
            id={props.id ?? 'ClerkType'}
            label={props.label ?? 'Clerk Type'}
            name={props.name ?? 'ClerkType'}
            list={CLERK_TYPE_LIST}
            formWidth={FormWidth.Medium}
            placeholder={props.placeholder ?? ''}
            onBlur={props.onBlur}
        />
    );
}