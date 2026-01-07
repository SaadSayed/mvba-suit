import { List, Button } from '@fluentui/react-components';
import { IRHFComponentProps } from '../interfaces';
import { IListOption } from '../../../app/interfaces/IListOption';
import Wrapper from '../helpers/Wrapper';
import { Controller, useFormContext } from 'react-hook-form';
import { unionToString } from '../../../app/utilities/types/unionToString';
import DisplayLists, { useColumnStyles } from './DisplayLists';
import { CheckboxCheckedIcon, CheckboxUncheckedIcon } from '../../icons';
import { useState, useEffect } from 'react';
import ListSearch, {
    getFilteredList
} from '../../DataGrid/Filter/ListSearch';

export interface IDualListProps<T> extends IRHFComponentProps<T> {
    list: IListOption[];
    canFilter?: boolean;
    useListOption?: boolean;
    errorList?: IListOption[];
    fixedHeight?: boolean;
}

export const DualList = <T,>(props: IDualListProps<T>) => {
    const [items, setItems] = useState<IListOption[]>(props.list);
    const [searchTerm, setSearchTerm] = useState('');
    const styles = useColumnStyles();

    useEffect(() => {
        const filteredList = getFilteredList<IListOption>(
            props.list,
            searchTerm
        );
        setItems(filteredList);
    }, [searchTerm]);

    const { control } = useFormContext();
    const name = unionToString(props.name);
    return (
        <>
            <Wrapper {...props}>
                <Controller
                    control={control}
                    name={name}
                    render={({ field }) => {
                        return (
                            <>
                                <div className={styles.row}>
                                    <div className={styles.column}>
                                        <ListSearch
                                            searchTerm={searchTerm}
                                            setSearchTerm={setSearchTerm}
                                            label={'Filter by keyword'}
                                        />
                                    </div>
                                </div>
                                <div className={styles.row}>
                                    <Button
                                        icon={
                                            props.list.length ===
                                            field.value?.length ? (
                                                <CheckboxCheckedIcon />
                                            ) : (
                                                <CheckboxUncheckedIcon />
                                            )
                                        }
                                        appearance={'subtle'}
                                        onClick={(e) => {
                                            if (
                                                props.list.length ===
                                                field.value?.length
                                            ) {
                                                field.onChange([]);
                                            } else {
                                                field.onChange(
                                                    props.list.map(
                                                        ({ value }) => value
                                                    )
                                                );
                                            }
                                        }}
                                    >
                                        Select all
                                    </Button>
                                </div>
                                <List
                                    selectionMode="multiselect"
                                    selectedItems={field.value}
                                    onSelectionChange={(_, data) =>
                                        field.onChange(data.selectedItems)
                                    }
                                >
                                    <DisplayLists
                                        list={items}
                                        values={field.value as string[]}
                                    />
                                </List>
                            </>
                        );
                    }}
                />
            </Wrapper>
        </>
    );
};
