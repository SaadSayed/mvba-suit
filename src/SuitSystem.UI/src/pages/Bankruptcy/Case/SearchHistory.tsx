import { useState } from 'react';
import {
    bankruptcyHistoryStorage,
    IBankruptcyHistory
} from '../../../app/stores/bankruptcyCase/storage/bankruptcyHistoryStorage';
import { useBankruptcyStyles } from '../styles';
import { BuildingBankIcon } from '../../../components/icons';
import { createTableColumn, Subtitle2, TableColumnDefinition, TableRowId } from '@fluentui/react-components';
import PageLink from '../../../components/layout/SideNav/Menu/PageLink';
import { formatDate } from '../../../app/utilities/date/formatDate';
import { DataGrid } from '../../../components/DataGrid';
import { DeleteAPI } from '../../../app/stores/abstractStores/interfaces';
import { DeleteButton } from '../../../components/Toolbar/Components/DeleteButton';

const BankruptcySearchHistory = () => {
    const [storageList, setStorageList] = useState<IBankruptcyHistory[]>(
        bankruptcyHistoryStorage.get() ?? []
    );
    const [bankruptcyList, setBankruptcyList] = useState(storageList);
    const className = useBankruptcyStyles();
    const [selections, setSelections] = useState<TableRowId[]>([]);

    const columns: TableColumnDefinition<IBankruptcyHistory>[] = [
        createTableColumn<IBankruptcyHistory>({
            columnId: 'Case',
            compare: (a, b) => a.title.localeCompare(b.title),
            renderHeaderCell: () => 'Case',
            renderCell: (history) => {
                return (
                    <PageLink to={`/bankruptcy/${history.id}`}>
                        <BuildingBankIcon
                            className={className.searchHistory}
                        />
                        {history.title}
                    </PageLink>
                );
            }
        }),
        createTableColumn<IBankruptcyHistory>({
            columnId: 'LastViewed',
            renderHeaderCell: () => 'Last Viewed',
            renderCell: (history) => {
                return <span>{formatDate(history.date)}</span>;
            }
        })
    ];
    const columnSizingOptions = {
        Case: {
            idealWidth: 600
        },
        LastViewed: {
            idealWidth: 200
        }
    };

    const getItemArr = (item: IBankruptcyHistory) => {
        return [item.title, formatDate(item.date)];
    };

    const handleDelete = async (items: DeleteAPI) => {
        items.ids.forEach((id) => {
            bankruptcyHistoryStorage.delete(id);
        });
        const updatedList = bankruptcyHistoryStorage.get();
        setBankruptcyList(updatedList);
        setSelections([]);
    };

    return (
        <>
            <Subtitle2 style={{ margin: '8px' }}>
                Recently Viewed Cases
            </Subtitle2>
            <DataGrid<IBankruptcyHistory>
                items={bankruptcyList}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                csv={{ getItemArray: getItemArr }}
                toolbar={{
                    action: (
                        <DeleteButton
                            subtitle={`Are you sure you want remove the selected case(s) from your recently viewed list?`}
                            onClick={async () => handleDelete({ ids: selections as string[] })}
                            disabled={selections.length === 0}
                            tooltip="Remove from History"
                            confirmText="Confirm Remove"
                            title="Confirm Remove"
                        />
                    ),
                }}
                selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
            />
        </>
    );
};
export default BankruptcySearchHistory;
