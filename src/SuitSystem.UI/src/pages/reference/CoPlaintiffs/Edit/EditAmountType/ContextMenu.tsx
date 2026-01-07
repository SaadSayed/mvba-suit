import { TableCellActions } from '@fluentui/react-components';
import EditAmountType from '.';
import { ICoPlaintiffAmountType } from '../../../../../app/interfaces/ICoPlaintiff';
import { observer } from 'mobx-react-lite';
import Debug from 'debug';
const log = Debug('pages:reference:coPlaintiff:Edit:AmountType:ContextMenu');
const ContextMenu = ({
    amountType
}: {
    amountType: ICoPlaintiffAmountType;
}) => {
    return (
        <>
            <TableCellActions>
                <EditAmountType amountType={amountType} />
            </TableCellActions>
        </>
    );
};
export default observer(ContextMenu);
