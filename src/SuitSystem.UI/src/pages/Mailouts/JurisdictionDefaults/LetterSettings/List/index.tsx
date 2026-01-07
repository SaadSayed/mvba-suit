import {
    TableCellActions,
    TableCellLayout,
    TableColumnDefinition,
    createTableColumn
} from '@fluentui/react-components';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import DataGridLink from '../../../../../components/DataGrid/Components/DataGridLink';
import { DocumentIcon } from '../../../../../components/icons/DocumentIcon';
import { RoutePath } from '../../../routes';
import { useParams } from "react-router-dom";
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { IJurisdictionDefault } from '../../interfaces';
import NewLetterButton from '../NewButton';
import { IJurisdictionLetterListItem } from '../interfaces';
import { useMailoutStyles } from '../../../styles';
import ActionMenu from './ActionMenu';
import { useStore } from '../../../../../app/stores/store';
import { DataGrid } from '../../../../../components/DataGrid';
import JurisdictionDefaultsTitle from '../../JurisdictionDefaultsTitle';

const List = () => {
    const styles = useMailoutStyles();
    const [jurisdiction, setJurisdiction] = useState<
        IJurisdictionDefault | undefined
    >(undefined); // [1
    const { jurisdictionDefaultStore, jurisdictionLetterStore } =
        useMailoutStore();
    const { layoutStore } = useStore();

    const { id } = useParams();

    useEffect(() => {
        if (id) {
            const getLetterList = async () => {
                jurisdictionLetterStore.loadLetterListForJurisdiction(id);
                const jur =
                    await jurisdictionDefaultStore.getJurisdictionDefaultById(
                        id
                    );
                setJurisdiction(jur);
            };
            getLetterList();
        }
    }, [id]);

    const columns: TableColumnDefinition<IJurisdictionLetterListItem>[] = [
        createTableColumn<IJurisdictionLetterListItem>({
            columnId: 'jurisdictionName',
            compare: (a, b) => {
                return a.letterTemplateName.localeCompare(b.letterTemplateName);
            },
            renderHeaderCell: () => {
                return 'Letter Name';
            },
            renderCell: (item) => {
                const ROUTE = `${RoutePath.JurisdictionDefaults}/${id}/letters/${item.id}`;
                return (
                    <TableCellLayout
                        media={
                            <DocumentIcon className={styles.jurisdictionIcon} />
                        }
                        truncate
                        appearance="primary"
                    >
                        <DataGridLink to={ROUTE}>
                            {item.letterTemplateName}
                        </DataGridLink>
                        <TableCellActions>
                            <ActionMenu letter={item} />
                        </TableCellActions>
                    </TableCellLayout>
                );
            }
        }),
        // Blank for sizing so the Delete button is closer to the text
        createTableColumn<IJurisdictionLetterListItem>({
            columnId: 'letterId',
            renderHeaderCell: () => {
                return '';
            },
            renderCell: (item) => {
                return '';
            }
        })
    ];

    const columnSizingOptions = {
        jurisdictionName: {
            minWidth: 100,
            idealWidth: 200,
            maxWidth: 300
        }
    };
    

    return (
        <>
            <JurisdictionDefaultsTitle />
            <DataGrid<IJurisdictionLetterListItem>
                items={jurisdictionLetterStore.letterList}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                toolbar={{ action: <NewLetterButton /> }}
            />
        </>
    );
};
export default observer(List);
