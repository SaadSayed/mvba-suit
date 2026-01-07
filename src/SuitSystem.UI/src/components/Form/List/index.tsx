import {
    createTableColumn,
    TableColumnDefinition,
    TableColumnSizingOptions
} from '@fluentui/react-components';
import {
    IListOption,
    IListOptionWithId
} from '../../../app/interfaces/IListOption';
import { IRHFComponentProps } from '../interfaces';
import Wrapper from '../helpers/Wrapper';
import { Controller, useFormContext } from 'react-hook-form';
import { unionToString } from '../../../app/utilities/types/unionToString';
import { DataGrid } from '../../DataGrid';
import { transformListOptionToId } from '../../../app/utilities/listOption/transformListOptionToId';
import useGlobalFormContext from '../../../hooks/useFormContext';

export interface IListFormProps<T> extends IRHFComponentProps<T> {
    list: IListOption[];
    hideFiilter?: boolean;
}

export const List = <T,>(props: IListFormProps<T>) => {
    const { label } = props;

    // Convert IListOption[] to IListOptionWithId[]
    const list = props.list.map(transformListOptionToId);
    const name = unionToString(props.name);
   const { methods, isView, currentValues } = useGlobalFormContext();
    const { control } = useFormContext();

    const columns: TableColumnDefinition<IListOptionWithId>[] = [
        createTableColumn<IListOptionWithId>({
            columnId: `${name}`,
            compare: (a: IListOptionWithId, b: IListOptionWithId) =>
                a.label.localeCompare(b.label),
            renderHeaderCell: () => <span>{label}</span>,
            renderCell: (item: IListOptionWithId) => <span>{item.label}</span>
        })
    ];

    const columnSizingOptions: TableColumnSizingOptions = {
        [`${name}`]: { idealWidth: 800 }
    };

    return (
        <>
            <Wrapper label="" name={name}>
                <Controller
                    control={control}
                    name={name}
                    render={({ field: { onChange, value, ref } }) => {
                        // when in view mode, we just want to show the labels of the selected items
                        if (isView) {
                            const selectedOptions = list.filter((option) =>
                                value.includes(option.id)
                            );
                            const labels = selectedOptions.map(
                                (option) => option.label
                            );
                            return <span>{labels.join(', ')}</span>;
                        }
                        return (
                            <>
                                <DataGrid
                                    columns={columns}
                                    items={list}
                                    columnSizingOptions={columnSizingOptions}
                                    layout={{ autoResize: true }}
                                    filter={{ hideFilter: props.hideFiilter ? props.hideFiilter : list.length < 8 }}
                                    toolbar={{ hideToolbar: true }}
                                    selection={{ selectionMode: 'multiselect', selections: value, onSelect: onChange }}
                                />
                            </>
                        );
                    }}
                />
            </Wrapper>
        </>
    );
};
