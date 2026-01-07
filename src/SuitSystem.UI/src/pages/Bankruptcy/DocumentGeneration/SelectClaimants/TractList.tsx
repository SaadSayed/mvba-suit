import Form from '../../../../components/Form';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import {
    IBankrtuptcyDocumentClaimantsFormData,
    IClaimantTract
} from './interfaces';
import { useEffect, useState } from 'react';
import {
    createTableColumn,
    makeStyles,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId,
    Text
} from '@fluentui/react-components';
import { DataGrid } from '../../../../components/DataGrid';
import { useNavigate, useParams } from "react-router-dom";
import Spinner from '../../../../components/Spinner';
import ScrollPaddingSpacer from '../../../../components/layout/SideNav/ScrollPaddingSpacer';

const useStyles = makeStyles({
    details: {
        paddingLeft: '24px'
    },
    row: {
        paddingTop: '8px',
        paddingBottom: '8px'
    }
});

const TractList = () => {
    const { documentGenerationStore, claimantStore } = useBankruptcyCaseStore();
    const [tractList, setTractList] = useState<IClaimantTract[]>([]);
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const { id } = useParams<{ id: string }>();
    const classes = useStyles();
    const navigate = useNavigate();
    const { currentValues, defaultValues } = Form.useFormContext();

    useEffect(() => {
        const fetchClaimants = async () => {
            if (currentValues.Claimants.length === 0) {
                setTractList([]);
                return;
            }
            const tracts =
                await documentGenerationStore.getClaimantTractsList(
                    currentValues
                );
                // Set default selections to. the tract ids. 
                const defaultTractIds = tracts?.map(t => t.id) ?? [];
                setSelections(defaultTractIds);
            setTractList(tracts ?? []);
        };
        fetchClaimants();
    }, [currentValues.Claimants]);

    const columns: TableColumnDefinition<IClaimantTract>[] = [
        createTableColumn<IClaimantTract>({
            columnId: 'Name',
            compare: (a, b) => a.label.localeCompare(b.label),
            renderHeaderCell: () => 'Select all',
            renderCell: (tract) => {
                return (
                    <TableCellLayout className={classes.row}>
                        <b>{tract.label}</b>
                        <br />
                        <div className={classes.details}>
                            {tract.caseTotalDue && (
                                <>
                                    <span style={{ fontSize: '12px' }}>
                                        Case: {tract.caseTotalDue} BT{' '}
                                        {tract.caseBaseTax}{' '}
                                        {tract.caseYearsDue && (
                                            <>({tract.caseYearsDue})</>
                                        )}
                                    </span>
                                </>
                            )}
                            <br />
                            {tract.claimTotalDue && (
                                <>
                                    <span style={{ fontSize: '12px' }}>
                                        Case: {tract.claimTotalDue} BT{' '}
                                        {tract.claimBaseTax}{' '}
                                        {tract.claimYearsDue && (
                                            <>({tract.claimYearsDue})</>
                                        )}
                                    </span>
                                </>
                            )}
                        </div>
                    </TableCellLayout>
                );
            }
        })
    ];
    const columnSizingOptions = {
        Name: {
            idealWidth: 600
        }
    };

    const handleGenerateDocument = async (
        data: IBankrtuptcyDocumentClaimantsFormData
    ) => {
        if (!id) {
            return;
        }
        await documentGenerationStore.generateDocuments({
            bankruptcyCaseId: id,
            claimantIds: data.Claimants,
            tractIds: selections as string[]
        });

        navigate(`/bankruptcy/${id}/document-generation-completed`);
    };

    return (
        <div>
            <DataGrid<IClaimantTract>
                items={tractList}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
                loading={{ isLoading: claimantStore.loading }}
                layout={{ autoResize: true }}
                filter={{ hideFilter: true }}
                toolbar={{ hideToolbar: true }}
            />
            <ScrollPaddingSpacer />
            <Form.ButtonContainer>
                <Form.SaveButton
                    onSubmit={handleGenerateDocument}
                    text="Generate Document(s)"
                />
            </Form.ButtonContainer>
        </div>
    );
};
export default TractList;
