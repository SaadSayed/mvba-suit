import { IListOption } from '../../../app/interfaces/IListOption';
import Wrapper from '../helpers/Wrapper';
import { IRHFComponentProps } from '../interfaces';
import { Select as SelectInput  } from './Select';
import { useId } from '@fluentui/react-components';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { View } from './View';
import { unionToString } from '../../../app/utilities/types/unionToString';

export interface IDropDownProps<T> extends IRHFComponentProps<T> {
    list: IListOption[];
    onChange?: (values: IListOption[]) => void;
}


export const Select = <T,>(props: IDropDownProps<T>) => {
    const { isView } = useGlobalFormContext();
    const name = unionToString(props.name);
    const id = useId(props.id ? props.id : name.replace(/\s/gm, '-'));
    if (isView || props.isViewOnly) {
        return <View name={name} label={props.label} list={props.list} />;
    }
    return (
        <Wrapper label={props.label} name={name} id={id} isDisabled={props.isDisabled} setIsDisabled={props.setIsDisabled} info={props.info}>
            <SelectInput  {...props} />
        </Wrapper>
    );
};
