import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { ILinkedSuit } from '../interfaces';
import { useEffect, useState } from 'react';
import {
    createTableColumn,
    makeStyles,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId,
    Link,
    tokens,
    Subtitle2
} from '@fluentui/react-components';
import { useParams } from "react-router-dom";
import { DataGrid } from '../../../../components/DataGrid';
import { getItemArray } from './getItemArray';
import LinkSuitsButton from './LinkSuitsButton';
import { buttonContainerStyles } from '../../../../components/Form/buttons/ButtonContainer';

const useStyles = makeStyles({
    container: {
        padding: '16px'
    },
    details: {
        //   display: 'flex',
        minWidth: '300px'
    },
    label: {
        paddingRight: '8px'
    },
    warn: {
        color: tokens.colorStatusDangerForeground1
    }
});

const List = () => {
    const { linkedSuitsStore, participantStore } = useBankruptcyCaseStore();

    const items: ILinkedSuit[] = linkedSuitsStore.searchList;
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const [searchTerm, setSearchTerm] = useState<string>('');
    const { id } = useParams<{ id: string }>();
    const classes = useStyles();
    const buttonStyles = buttonContainerStyles();

    useEffect(() => {
        if (id) {
            const fetch = async () => {
                await participantStore.loadParticipants(id);
                linkedSuitsStore.setListId(id);
                const defaultSearchTerm = linkedSuitsStore.defaultSearchTerm;
                setSearchTerm(defaultSearchTerm);
                linkedSuitsStore.search(id, searchTerm);
            };
            fetch();
        }
    }, [id]);

    const columns: TableColumnDefinition<ILinkedSuit>[] = [
        createTableColumn<ILinkedSuit>({
            columnId: 'Case',
            renderHeaderCell: () => 'Select all',
            renderCell: (item) => {
                return (
                    <>
                        <TableCellLayout className={classes.container}>
                            <div className={classes.details}>
                                <b className={classes.label}>Case </b>
                                <Link href={`/#/suitCase/${item.id}`}>
                                    {' '}
                                    {item.caseNumber}
                                </Link>
                            </div>

                            <div className={classes.details}>
                                <b className={classes.label}>Case Status </b>
                                {item.caseStatus}
                            </div>

                            <div className={classes.details}>
                                <b className={classes.label}>Defendant(s) </b>
                                {item.defendants}
                            </div>

                            <div className={classes.details}>
                                <b className={classes.label}>
                                    Property Account(s){' '}
                                </b>
                                {item.propertyAccountDetails}
                            </div>
                            {item.alreadyInBankruptcy && (
                                <div className={classes.warn}>
                                    Already in Bankruptcy
                                </div>
                            )}
                        </TableCellLayout>
                    </>
                );
            }
        })
    ];

    const columnSizingOptions = {
        Case: {
            idealWidth: 200
        }
    };

    const onAdvanceSearch = (searchTerm: string) => {
        setSearchTerm(searchTerm);
        if (!id) {
            console.error('No bankruptcy case ID provided for search.');
            return;
        }
        linkedSuitsStore.search(id, searchTerm);
    };

    return (
        <>
            <div
                style={{
                    paddingLeft: '12px',
                    paddingRight: '12px',
                    paddingTop: '12px'
                }}
            >
                <Subtitle2>Refine debtor terms to search</Subtitle2>
            </div>

            <DataGrid<ILinkedSuit>
                items={items}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                csv={{ getItemArray: getItemArray }}
                filter={{ onAdvanceSearch, defaultSearchTerm: searchTerm, useLargeSearchBox: true }}
                selection={{ selectionMode: 'multiselect', selections, onSelect: setSelections }}
                loading={{ isLoading: linkedSuitsStore.loading }}
            />

            <>
                <div
                    className={`${buttonStyles.modalWrapper} ${buttonStyles.fixedBottom} ${
                        selections.length > 0
                            ? buttonStyles.unsavedChanges
                            : buttonStyles.savedChanges
                    }`}
                >
                    <LinkSuitsButton selections={selections} />
                </div>
            </>
        </>
    );
};
export default observer(List);
