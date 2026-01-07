import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../app/stores/bankruptcyCase/store';
import { useState } from 'react';
import {
    createTableColumn,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import SearchPanel from './SearchPanel';
import { IBankruptcySearchPropertyAccounts } from '../../../app/api/bankruptcy/searchPropertyAccounts/interfaces';
import { DataGrid } from '../../../components/DataGrid';
import { useStore } from '../../../app/stores/store';
import { IBankruptcySearchPropertyAccountsFormData } from './interfaces';
import { searchPropertyAccountsValidationSchema } from './validation';
import Form from '../../../components/Form';
import SearchMethods from './SearchFilter/SearchMethods';
import SearchForm from './SearchFilter/SearchForm';
import { ITractOrPropertyAccount } from './SearchFilter/interfaces';
import { useNavigate, useParams } from "react-router-dom";

const List = (props: ITractOrPropertyAccount) => {
    const { searchPropertyAccountsStore, tractStore, propertyAccountStore } =
        useBankruptcyCaseStore();
    const { layoutStore } = useStore();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const [ isSaving, setIsSaving ] = useState(false);
    const searchResults = searchPropertyAccountsStore.searchList;
    const { pagination, setPageNumber } = searchPropertyAccountsStore;
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const columns: TableColumnDefinition<IBankruptcySearchPropertyAccounts>[] =
        [
            createTableColumn<IBankruptcySearchPropertyAccounts>({
                columnId: 'caseNumber',
                renderHeaderCell: () => 'Select all',
                renderCell: (item) => <SearchPanel searchResult={item} />
            })
        ];

    const columnSizingOptions = {
        caseNumber: {
            idealWidth: layoutStore.gridDimensions.width,
            minWidth: layoutStore.gridDimensions.width,
            maxWidth: layoutStore.gridDimensions.width
        }
    };

    const defaultSearchValues: IBankruptcySearchPropertyAccountsFormData = {
        Jurisdiction: '',
        Name: '',
        AccountNumber: '',
        GeoNumber: '',
        IncludeZeroDue: true
    };
    const navigate = useNavigate();

    const handleCreateTracts = async () => {
        setIsSaving(true);
        const response = await tractStore.createTractsFromPropertyAccounts(
            selections as string[]
        );  
        setIsSaving(false);
        searchPropertyAccountsStore.resetSearchResults();
        if (response && id && response.length > 0) {
            navigate(`/bankruptcy/${id}/tracts`);
        }
    };

    const handleCreatePropertyAccount = async () => {
        if (!id2) return;
        setIsSaving(true);
        const response =
            await propertyAccountStore.createTractAccountsFromPropertyAccounts(
                selections as string[],
                id2
            );
        setIsSaving(false);
        searchPropertyAccountsStore.resetSearchResults();
        if (id && id2 && response.length > 0) {
            navigate(`/bankruptcy/${id}/tracts/${id2}`);
        }
    };

    const handleAddAccounts = async () => {
        if (props.tractOrPropertyAccount === 'tract') {
            await handleCreateTracts();
        } else {
            await handleCreatePropertyAccount();
        }
    };

    return (
        <>
            <div style={{ minWidth: '500px', paddingTop: '28px' }}>
                <Form.Context<IBankruptcySearchPropertyAccountsFormData>
                    defaultValues={defaultSearchValues}
                    validation={searchPropertyAccountsValidationSchema}
                >
                    <SearchForm />
                    <SearchMethods
                        tractOrPropertyAccount={props.tractOrPropertyAccount}
                        addAccounts={handleAddAccounts}
                        disabled={selections.length === 0}
                        isSaving={isSaving}
                    />
                </Form.Context>
            </div>
            <DataGrid<IBankruptcySearchPropertyAccounts>
                items={searchResults}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                pagination={{ pagination, onPageChange: setPageNumber }}
                selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
                loading={{ isLoading: searchPropertyAccountsStore.isLoading, loaderHeight: 180, loaderRows: 50 }}
                filter={{ hideFilter: true }}
                toolbar={{ hideToolbar: true }}
            />
        </>
    );
};
export default observer(List);
