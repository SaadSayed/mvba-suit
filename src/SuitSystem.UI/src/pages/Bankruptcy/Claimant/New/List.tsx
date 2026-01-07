import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { useEffect, useState } from 'react';
import { observer } from 'mobx-react-lite';
import {
    Badge,
    Button,
    createTableColumn,
    Spinner,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId,
    Tooltip,
} from '@fluentui/react-components';
import { useNavigate, useParams } from "react-router-dom";
import { IPotentialClaimantJurisdiction } from '../../../../app/stores/bankruptcyCase/claimant/interfaces';
import { DataGrid } from '../../../../components/DataGrid';
import { AddIcon } from '../../../../components/icons';


const JurisdictionTable = () => {
    const { claimantStore } = useBankruptcyCaseStore();
    const [potentialClaimantJurisdictions, setPotentialClaimantJurisdictions] =
        useState<IPotentialClaimantJurisdiction[]>([]);
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();

    useEffect(() => {
        if (id) {
            const fetchPotentialJurisdictions = async () => {
                const list =
                    await claimantStore.getPotentialClaimantJurisdictions();
                setPotentialClaimantJurisdictions(list);
            };
            fetchPotentialJurisdictions();
        }
    }, [id]);

    const columns: TableColumnDefinition<IPotentialClaimantJurisdiction>[] = [
        createTableColumn<IPotentialClaimantJurisdiction>({
            columnId: 'County',
            compare: (a, b) => a.county.label.localeCompare(b.county.label),
            renderHeaderCell: () => 'County',
            renderCell: (claimant) => {
                return (
                    <TableCellLayout>{claimant.county.label} {claimant.inactive ? '(Inactive)' : ''}</TableCellLayout>
                );
            }
        }),
        createTableColumn<IPotentialClaimantJurisdiction>({
            columnId: 'AppearsOnCase',
            // Sort boolean all true values together and all false values together
            compare: (a, b) =>
                `${a.isSuggested}`.localeCompare(`${b.isSuggested}`),
            renderHeaderCell: () => 'Appears on the Case',
            renderCell: (claimant) => {
                return (
                    <TableCellLayout>
                        {claimant.isSuggested ? <Badge>Suggested</Badge> : ''}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IPotentialClaimantJurisdiction>({
            columnId: 'Jurisdiction',
            compare: (a, b) =>
                a.contractSortName.localeCompare(b.contractSortName),
            renderHeaderCell: () => 'Jurisdiction',
            renderCell: (claimant) => {
                return (
                    <TableCellLayout>
                        {claimant.contractSortName}
                    </TableCellLayout>
                );
            }
        })
    ];

    const handleCreateClaimant = async () => {
        if (selections.length === 0) {
            return;
        }

        await claimantStore.createClaimants(selections as string[]);
        setSelections([]);
        navigate(`/bankruptcy/${id}/claimants`);
    };

    const columnSizingOptions = {
        County: {
            idealWidth: 200
        },
        AppearsOnCase: {
            idealWidth: 180
        },
        Jurisdiction: {
            idealWidth: 600
        }
    };

    return (
        <>
            <DataGrid<IPotentialClaimantJurisdiction>
                items={potentialClaimantJurisdictions}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                toolbar={{
                    action: (
                        <>
                            <Tooltip
                                content="Add selected jurisdictions as claimants"
                                relationship="label"
                            >
                                <Button
                                    disabled={selections.length === 0}
                                    onClick={handleCreateClaimant}
                                    appearance="primary"
                                    size="small"
                                    icon={claimantStore.isCreatingClaimants ? <Spinner size="extra-tiny" /> : <AddIcon />}
                                >
                                    Add Claimant(s)
                                </Button>
                            </Tooltip>
                        </>
                    )
                }}
                selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
                loading={{ isLoading: claimantStore.isFetchingJurisdictions }}
            />
        </>
    );
};
export default observer(JurisdictionTable);
