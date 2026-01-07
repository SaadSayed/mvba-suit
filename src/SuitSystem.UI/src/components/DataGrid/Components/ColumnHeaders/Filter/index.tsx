import {
    Menu,
    MenuPopover,
    MenuTrigger,
    ToolbarButton,
    List,
    SelectionItemId,
    Button,
    MenuDivider,
    makeStyles,
} from '@fluentui/react-components';
import {
    CheckboxCheckedIcon,
    CheckboxUncheckedIcon,
    FilterIcon,
    TextSortAscendingIcon,
    TextSortDescendingIcon
} from '../../../../icons';
import React, { useEffect } from 'react';
import { IListOption } from '../../../../../app/interfaces/IListOption';
import { Item } from './Item';
import { SortBy } from './interfaces';
import { use } from 'chai';

interface IOwnProps {
    list: IListOption[];
    onFilterChange: (selectedItems: SelectionItemId[]) => void;
    setSortBy?: (sortType: SortBy) => void;
    defaultSelections?: SelectionItemId[];
}

const useStyles = makeStyles({
    list: {
        padding: '8px'
    },
    buttons: {
        display: 'flex',
        gap: '8px',
        padding: '8px'
    }
});

const Filter = (props: IOwnProps) => {
    const [selections, setSelections] = React.useState<SelectionItemId[]>(props.defaultSelections || []);
    const [ autoUpdate, setAutoUpdate ] = React.useState<boolean>(false);
    const styles = useStyles();

    useEffect(() => {
        if (autoUpdate) {
            props.onFilterChange(selections);
        }
    }, [autoUpdate, selections]);

    const toggleSelectAll = (event: React.MouseEvent<HTMLButtonElement>) => {
        event.preventDefault();
        if (selections.length === props.list.length) {
            setSelections([]);
        } else {
            setSelections(props.list.map((item) => item.value));
        }
    };

    const clearFilter = () => {
        setSelections([]);
        props.onFilterChange([]);
        if (props.setSortBy) {
            props.setSortBy('none');
        }
    };

    return (
        <>
            <Menu>
                <MenuTrigger>
                    <ToolbarButton
                        appearance="subtle"
                        icon={<FilterIcon />}
                        aria-label="Filter"
                    />
                </MenuTrigger>
                <MenuPopover>
                    {props.setSortBy && (
                        <>
                            <div className={styles.buttons}>
                                <Button
                                    icon={<TextSortAscendingIcon />}
                                    onClick={() => props.setSortBy?.('asc')}
                                    size="small"
                                >
                                    Ascending
                                </Button>
                                <Button
                                    icon={<TextSortDescendingIcon />}
                                    onClick={() => props.setSortBy?.('desc')}
                                    size="small"
                                >
                                    Descending
                                </Button>
                            </div>
                        </>
                    )}

                    <Button
                        icon={
                            selections.length === props.list.length ? (
                                <CheckboxCheckedIcon />
                            ) : (
                                <CheckboxUncheckedIcon />
                            )
                        }
                        appearance="subtle"
                        onClick={toggleSelectAll}
                        aria-label="Select All"
                        size="small"
                    >
                        Select All
                    </Button>
                    <MenuDivider />
                    <div className={styles.list}>
                        <List
                            selectionMode="multiselect"
                            selectedItems={selections}
                            onSelectionChange={(_, data) =>
                                setSelections(data.selectedItems)
                            }
                        >
                            {props.list.map((item) => (
                                <Item key={item.value} item={item} />
                            ))}
                        </List>
                    </div>
                    <MenuDivider />
                     <Button
                        icon={
                            autoUpdate   ? (
                                <CheckboxCheckedIcon />
                            ) : (
                                <CheckboxUncheckedIcon />
                            )
                        }
                        appearance="subtle"
                        onClick={() => setAutoUpdate(!autoUpdate)}
                        aria-label="Select All"
                        size="small"
                    >
                        Auto update
                    </Button>
                    <div className={styles.buttons}>
                        <Button
                            size="small"
                            onClick={props.onFilterChange.bind(
                                null,
                                selections
                            )}
                            disabled={autoUpdate}
                        >
                            Apply Filter
                        </Button>
                        <Button
                            size="small"
                            onClick={clearFilter}
                        >
                            Clear Filter
                        </Button>
                    </div>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default Filter;
