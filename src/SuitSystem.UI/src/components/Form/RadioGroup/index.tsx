import { DropDownListItemModel } from '../../../TypeScript/DropDownListItemModel';
import { KeyValue } from '../../../TypeScript/KeyValue';
import { ListItem } from '../../../TypeScript/ListItem';
import { IListOption } from '../../../app/interfaces/IListOption';
import { unionToString } from '../../../app/utilities/types/unionToString';
import Wrapper from '../helpers/Wrapper';
import { IRHFComponentProps } from '../interfaces';
import { listOptionTypeGaurd } from '../utils';
import List from './List';

export interface IOwnProps<T> extends IRHFComponentProps<T> {
    list: IListOption[] | KeyValue[] | DropDownListItemModel[] | ListItem[];
    layout?: 'horizontal' | 'vertical' | 'horizontal-stacked';
}

export const RadioGroup = <T, >(props: IOwnProps<T>) => { 
    const list = listOptionTypeGaurd(props.list);
    const name = unionToString<T>(props.name);
    return (
        <Wrapper
            {...props}
        >
            <List list={list} name={name} layout={props.layout} />
        </Wrapper>
    );
};
