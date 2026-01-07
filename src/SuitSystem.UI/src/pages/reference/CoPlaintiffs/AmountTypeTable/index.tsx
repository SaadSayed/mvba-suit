import Debug from 'debug';
import { observer } from 'mobx-react-lite';
import { ICoPlaintiffAmountType } from '../../../../app/interfaces/ICoPlaintiff';
import {
    TableCellLayout,
    TableColumnDefinition,
    createTableColumn
} from '@fluentui/react-components';
import ContextMenu from '../Edit/EditAmountType/ContextMenu';
import PercentCell from '../../../../components/DataGrid/Components/PercentCell';
import { useParams } from 'react-router-dom';
import RightAlign from '../../../../components/DataGrid/Components/RightAlign';
import NewAmountType from '../Edit/NewAmountType';
import { DataGrid } from '../../../../components/DataGrid';
import { useSuitReferenceStore } from '../../../../app/stores/suitReferenceStore/store';
import { useEffect, useState } from 'react';
const log = Debug('pages:reference:coPlaintiff:AmountTypeTable');

const AmountTypeTable = () => {
    const { id } = useParams();
    const [amountTypes, setAmountTypes] = useState<ICoPlaintiffAmountType[]>(
        []
    );
    const { coPlaintiffStore } = useSuitReferenceStore();
    const { lastUpdated } = coPlaintiffStore;

    useEffect(() => {
        if (id) {
            const fetch = async () => {
                const coPlaintiff =
                    await coPlaintiffStore.getCoPlaintiffById(id);
                setAmountTypes(coPlaintiff?.amountTypes || []);
            };
            fetch();
        }
    }, [id, lastUpdated]);

    const columns: TableColumnDefinition<ICoPlaintiffAmountType>[] = [
        createTableColumn<ICoPlaintiffAmountType>({
            columnId: 'Description',
            compare: (a, b) => a.description.localeCompare(b.description),
            renderHeaderCell: () => 'Description',
            renderCell: (amountType) => {
                return (
                    <>
                        <TableCellLayout>
                            {amountType?.description}
                            <ContextMenu amountType={amountType} />
                        </TableCellLayout>
                    </>
                );
            }
        }),
        createTableColumn<ICoPlaintiffAmountType>({
            columnId: 'Amount',
            renderHeaderCell: () => {
                return <RightAlign>Amount</RightAlign>;
            },
            renderCell: (amountType) => {
                return <PercentCell value={parseFloat(amountType?.fee)} />;
            }
        }),
        createTableColumn<ICoPlaintiffAmountType>({
            columnId: 'Inactive',
            renderHeaderCell: () => 'Inactive',
            renderCell: (amountType) => {
                return amountType?.inactive ? 'Yes' : 'No';
            }
        })
    ];
    const columnSizingOptions = {
        description: {
            idealWidth: 400
        },
        fee: {
            idealWidth: 100
        }
    };

    const getItemArray = (item: ICoPlaintiffAmountType) => {
        const fee = parseFloat(item?.fee);
        const p = Number(fee.toFixed(4));
        return [item?.description, `${p}%`, item?.inactive ? 'Yes' : 'No'];
    };

    return (
        <DataGrid<ICoPlaintiffAmountType>
            items={amountTypes}
            columns={columns}
            columnSizingOptions={columnSizingOptions}
            csv={{ getItemArray }}
            toolbar={{ action: <NewAmountType /> }}
        />
    );
};
export default observer(AmountTypeTable);
