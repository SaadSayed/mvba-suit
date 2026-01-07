import { createTableColumn, makeStyles, TableCellLayout, TableColumnDefinition } from '@fluentui/react-components';
import Debug from 'debug';
import { observer } from 'mobx-react-lite';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import DataGridLink from '../../../../components/DataGrid/Components/DataGridLink';
import { DocumentIcon } from '../../../../components/icons/DocumentIcon';
import { RoutePath } from '../../routes';
import { useMailoutStyles } from '../../styles';
import { IJurisdictionDefaultListItem } from '../interfaces';
import ActionBar from './ActionBar';
import { useStore } from '../../../../app/stores/store';
import { DataGrid } from '../../../../components/DataGrid';
const log = Debug('pages:massMailing:LetterTemplateList:List');

const useStyles = makeStyles({
    container: {
        display: 'block'
    },
});

const List = () => {
    const styles = useMailoutStyles();
    const { layoutStore } = useStore();
    const { jurisdictionDefaultStore } = useMailoutStore();
    const items: IJurisdictionDefaultListItem[] =
    jurisdictionDefaultStore.jurisdictionDefaultsList;

    const columns: TableColumnDefinition<IJurisdictionDefaultListItem>[] = [
        createTableColumn<IJurisdictionDefaultListItem>({
            columnId: 'jurisdictionName',
            compare: (a, b) => {
                return a.jurisdictionName.localeCompare(b.jurisdictionName);
            },
            renderHeaderCell: () => {
                return 'Jurisdiction Name';
            },
            renderCell: (item) => {
                const ROUTE = `${RoutePath.JurisdictionDefaults}/${item.id}`;
                return (
                    <TableCellLayout
                        media={<DocumentIcon 
                            className={styles.jurisdictionIcon}
                        />}
                        truncate
                        appearance="primary"
                    >
                        <DataGridLink to={ROUTE}>{item.jurisdictionName}</DataGridLink>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IJurisdictionDefaultListItem>({
            columnId: 'code',
            compare: (a, b) => {
                return a.id.localeCompare(b.id);
            },
            renderHeaderCell: () => {
                return 'Code';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout
                        truncate
                        appearance="primary"
                    >
                        {item.id}
                    </TableCellLayout>
                );
            }
        })
    ];

    const columnSizingOptions = {
        jurisdictionName: {
            minWidth: 300,
            idealWidth: 400,
            maxWidth: 600
        }
    };
    return (
        <>

            <DataGrid<IJurisdictionDefaultListItem>
                items={items}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                layout={{ className: useStyles().container }}
                toolbar={{ action: <ActionBar /> }}
                loading={{ isLoading: jurisdictionDefaultStore.loading }}
            />
        </>
    );
};
export default observer(List);
