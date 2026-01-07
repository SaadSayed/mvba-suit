import { useEffect, useState } from 'react';
import { useMailoutStore } from '../../../../../../app/stores/mailoutStore';
import { useParams } from "react-router-dom";
import { IMassMailPropertyAccount } from '../../interface';
import {
    createTableColumn,
    TableCellLayout,
    TableColumnDefinition
} from '@fluentui/react-components';
import { DataGrid } from '../../../../../../components/DataGrid';

const Table = () => {
    const [propertyAccounts, setPropertyAccounts] = useState<
        IMassMailPropertyAccount[] | undefined
    >(undefined);
    const [runType, setRunType] = useState<string>('');
    const { workOrderStore } = useMailoutStore();
    
    // id is the work order id.
    const { workOrderEventId, id } = useParams<{
        workOrderEventId: string;
        id: string;
    }>();

    useEffect(() => {
        if (workOrderEventId) {
            const getPropertyAccounts = async () => {
                const workOrderEvent =
                    await workOrderStore.getWorkOrderEvent(workOrderEventId);
                setPropertyAccounts(workOrderEvent?.propertyAccounts ?? []);
                setRunType(workOrderEvent?.runType ?? '');
            };
            getPropertyAccounts();
        }
    }, [workOrderEventId]);

    const columns: TableColumnDefinition<IMassMailPropertyAccount>[] = [
        createTableColumn<IMassMailPropertyAccount>({
            columnId: 'AccountNumber',
            compare: (a, b) => {
                return a.accountNumber.localeCompare(b.accountNumber);
            },
            renderHeaderCell: () => {
                return 'Account Number';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout truncate>
                        {item.accountNumber}
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IMassMailPropertyAccount>({
            columnId: 'GeoNumber',
            compare: (a, b) => {
                return a.geoNumber.localeCompare(b.geoNumber);
            },
            renderHeaderCell: () => {
                return 'Geo Number';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout truncate>
                        <>{item.geoNumber}</>
                    </TableCellLayout>
                );
            }
        }),
        createTableColumn<IMassMailPropertyAccount>({
            columnId: 'AssessedName',
            compare: (a, b) => {
                return a.assessedName.localeCompare(b.assessedName);
            },
            renderHeaderCell: () => {
                return 'Assessed Name';
            },
            renderCell: (item) => {
                return (
                    <TableCellLayout truncate>
                        {item.assessedName}
                    </TableCellLayout>
                );
            }
        })
    ];

    const columnSizingOptions = {
        AccountNumber: { idealWidth: 150 },
        GeoNumber: { idealWidth: 150 },
        AssessedName: { idealWidth: 150 }
    };
    return (
        <>
            <DataGrid<IMassMailPropertyAccount>
                items={propertyAccounts ?? []}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                layout={{ autoResize: true }}
            />
        </>
    );
};
export default Table;
