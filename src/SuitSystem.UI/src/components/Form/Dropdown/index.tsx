import { IListOption } from '../../../app/interfaces/IListOption';
import Wrapper from '../helpers/Wrapper';
import { IRHFComponentProps } from '../interfaces';
import { Select } from './Select';

export interface IDropDownProps<T> extends IRHFComponentProps<T> {
    list: IListOption[];
    onChange?: (values: IListOption[]) => void;
}

export const Dropdown = <T,>(props: IDropDownProps<T>) => {
    return (
        <Wrapper
            label={props.label}
            name={props.name}
            isDisabled={props.isDisabled}
            setIsDisabled={props.setIsDisabled}
            info={props.info}
        >
            <Select {...props} />
        </Wrapper>
    );
};