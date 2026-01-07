import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import {
    Button,
    createTableColumn,
    Spinner,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId,
    Tooltip
} from '@fluentui/react-components';
import {
    IListOption,
    IListOptionWithId
} from '../../../../app/interfaces/IListOption';
import { DataGrid } from '../../../../components/DataGrid';
import { useState } from 'react';
import { useNavigate, useParams } from "react-router-dom";
import { AddIcon } from '../../../../components/icons';
import { ITractOrPropertyAccount } from '../../SearchPropertyAccounts/SearchFilter/interfaces';

const List = (props: ITractOrPropertyAccount) => {
    const { tractStore, propertyAccountStore } = useBankruptcyCaseStore();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const [isSaving, setIsSaving] = useState(false);
    const { batchAccountsNotOnBankruptcy } = tractStore;
    const navigate = useNavigate();
    const { id, id2 } = useParams<{ id: string; id2: string }>();

    const columns: TableColumnDefinition<IListOption>[] = [
        createTableColumn<IListOptionWithId>({
            columnId: 'BatchAccount',
            compare: (a, b) => a.label.localeCompare(b.label),
            renderHeaderCell: () => 'Batch Account',
            renderCell: (item) => {
                return <TableCellLayout>{item.label}</TableCellLayout>;
            }
        })
    ];

    const columnSizingOptions = {
        BatchAccount: {
            minWidth: 300
        }
    };

    const handleCreateTracts = async () => {
        setIsSaving(true);
        const response = await tractStore.createTractsFromPropertyAccounts(
            selections as string[]
        );
        setIsSaving(false);
        if (response && id) {
            navigate(`/bankruptcy/${id}/tracts`);
        }
    };


    const handleCreatePropertyAccount = async () => {
        if (!id2) return;
        setIsSaving(true);
        const response = await propertyAccountStore.createTractAccountsFromPropertyAccounts(
            selections as string[],
            id2
        );
        setIsSaving(false);
        if (response && id && id2) {
            navigate(`/bankruptcy/${id}/tracts/${id2}`);
        }
    };

    return (
        <>
            <DataGrid<IListOptionWithId>
                items={batchAccountsNotOnBankruptcy}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                toolbar={{
                    action: (
                        <>
                            <Tooltip
                                content="Add tract from selected batch property account."
                                relationship="label"
                            >
                                <Button
                                    disabled={selections.length === 0}
                                    onClick={props.tractOrPropertyAccount === 'tract' ? handleCreateTracts : handleCreatePropertyAccount}
                                    appearance="primary"
                                    size="small"
                                    icon={
                                        isSaving ? (
                                            <Spinner size="extra-tiny" />
                                        ) : (
                                            <AddIcon />
                                        )
                                    }
                                >
                                   {props.tractOrPropertyAccount === 'tract' ? 'Create Tract' : 'Create Property Account'}
                                </Button>
                            </Tooltip>
                        </>
                    ),
                }}
                selection={{ selectionMode: 'single', selections, onSelect: setSelections }}
                aria-label="Batch Accounts Not on Bankruptcy"
            />
        </>
    );
};
export default observer(List);
