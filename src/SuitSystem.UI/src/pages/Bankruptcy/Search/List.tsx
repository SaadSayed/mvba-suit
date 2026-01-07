import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../app/stores/bankruptcyCase/store';
import {
    createTableColumn,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { IBankruptcySearch } from '../../../app/api/bankruptcy/search/interface';
import { DataGrid } from '../../../components/DataGrid';
import SearchPangel  from './SearchPanel';
import { useStore } from '../../../app/stores/store';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';


const List = () => {
    const { searchStore } = useBankruptcyCaseStore();
    const navigate = useNavigate();
    const { layoutStore } = useStore();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const searchResults = searchStore.searchList;
    const { pagination, setPageNumber } = searchStore;
    const defaultSearchTerm = searchStore.searchTerm;

    // If the store is not loading and there is exactly one sarch result, we will auto navigate to the case page.
    if (!searchStore.isLoading && searchResults.length === 1) {
        const singleResult = searchResults[0];
        navigate(`/bankruptcy/${singleResult.id}`);
    }

    const columns: TableColumnDefinition<IBankruptcySearch>[] = [
        createTableColumn<IBankruptcySearch>({
            columnId: 'caseNumber',
            renderHeaderCell: () => 'Select all',
            renderCell: (item) => <SearchPangel searchResult={item} />,
        })
    ];

    const columnSizingOptions = {
        caseNumber: {
            idealWidth: layoutStore.gridDimensions.width,
            minWidth: layoutStore.gridDimensions.width,
            maxWidth: layoutStore.gridDimensions.width
        }
    };

    return (
        <>
            <DataGrid<IBankruptcySearch>
                items={searchResults}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                pagination={{ pagination, onPageChange: setPageNumber }}
                filter={{ onAdvanceSearch: searchStore.setSearchTerm, defaultSearchTerm }}
                selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
                csv={{ onDownload: searchStore.downloadCSV, isDownloading: searchStore.isDownloadCSV }}
                loading={{ isLoading: searchStore.isLoading, loaderHeight: 180, loaderRows: 50 }}
            />
        </>
    );
};
export default observer(List);
