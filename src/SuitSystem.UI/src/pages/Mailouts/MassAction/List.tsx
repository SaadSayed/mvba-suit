import { TableCellLayout, TableColumnDefinition, createTableColumn } from '@fluentui/react-components';
import { useMailoutStore } from '../../../app/stores/mailoutStore';
import DataGridLink from '../../../components/DataGrid/Components/DataGridLink';
import { DocumentIcon } from '../../../components/icons/DocumentIcon';
import { RoutePath } from '../routes';
import { observer } from 'mobx-react-lite';
import { useMailoutStyles } from '../styles';
import { IJurisdictionLetterListItem } from '../JurisdictionDefaults/LetterSettings/interfaces';

import { jurisdictionDefaultSettingsStorage } from '../../../app/stores/storage/storage';
import ActionBar from '../JurisdictionDefaults/List/ActionBar';
import { getItemArray } from './getItemArray';
import { useStore } from '../../../app/stores/store';
import { DataGrid } from '../../../components/DataGrid';

const List = () => {
    const settings = jurisdictionDefaultSettingsStorage.get();
    const styles = useMailoutStyles();
    const { layoutStore } = useStore();
    const { jurisdictionDefaultStore, jurisdictionLetterStore } =
        useMailoutStore();

    // Consider adding the jurisdiction name to the list before adding to the table.
    const list = jurisdictionLetterStore.fullLetterList;

    const columns: TableColumnDefinition<IJurisdictionLetterListItem>[] = [
        createTableColumn<IJurisdictionLetterListItem>({
            columnId: 'jurisdiction',
            compare: (a, b) => {
                return a.jurisdictionDefaultName.localeCompare(
                    b.jurisdictionDefaultName
                );
            },
            renderHeaderCell: () => {
                return 'Jurisdiction';
            },
            renderCell: (item) => {
                const ROUTE = `${RoutePath.JurisdictionDefaults}/${item.jurisdictionDefaultId}/letters/${item.id}`;
                return (
                    <TableCellLayout
                        media={
                            <DocumentIcon className={styles.jurisdictionIcon} />
                        }
                        appearance="primary"
                    >
                        <DataGridLink to={ROUTE}>
                            {item.jurisdictionDefaultName}
                        </DataGridLink>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IJurisdictionLetterListItem>({
            columnId: 'letter',
            compare: (a, b) => {
                return a.letterTemplateName.localeCompare(b.letterTemplateName);
            },
            renderHeaderCell: () => {
                return 'Letter Template';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout>{item.letterTemplateName}</TableCellLayout>
                );
            }
        }),

        // Blank for sizing so the Delete button is closer to the text
        createTableColumn<IJurisdictionLetterListItem>({
            columnId: '',
            renderHeaderCell: () => {
                return '';
            },
            renderCell: (item) => {
                return '';
            }
        })
    ];

    const columnSizingOptions = {
        jurisdiction: {
            minWidth: 100,
            idealWidth: 200,
            maxWidth: 300
        },
        letter: {
            idealWidth: 200
        }
    };
    const selections =
        jurisdictionDefaultStore.jurisdictionDefaultSettings
            .jurisdictionLetterDefaultIds;

    return (
        <>
            <DataGrid<IJurisdictionLetterListItem>
                items={list}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                toolbar={{ action: <ActionBar /> }}
                csv={{ getItemArray: getItemArray }}
                selection={{
                    selectionMode: 'multiselect',
                    selections: selections,
                    onSelect: jurisdictionDefaultStore.setJurisdictionLetterDefaultIds
                }}
                loading={{ isLoading: jurisdictionDefaultStore.loading }}
            />
        </>
    );
};
export default observer(List);
