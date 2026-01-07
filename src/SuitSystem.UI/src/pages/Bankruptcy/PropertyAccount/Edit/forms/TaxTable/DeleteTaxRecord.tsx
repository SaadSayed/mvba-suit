import { observer } from 'mobx-react-lite';
import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../../../../app/stores/bankruptcyCase/store';
import { IBankruptcyTaxRecord } from '../../../interfaces';
import { TableCellActions } from '@fluentui/react-components';
import ContextButton from '../../../../../../components/ContextMenu/ContextButton';
import { DeleteButton } from '../../../../../../components/Toolbar/Components/DeleteButton';

interface IOwnProps {
    taxRecord: IBankruptcyTaxRecord;
}

function getDeleteMessage(taxRecord: IBankruptcyTaxRecord): string {
    if (taxRecord.isSubTotal) {
        return `Are you sure you want to delete all tax records for the year ${taxRecord.taxYear}?`;
    } else if (taxRecord.isTotal) {
        return `Are you sure you want to delete all tax records for the property account?`;
    }
    return `Are you sure you want to delete the tax record for ${taxRecord.subjurisdiction.label} ${taxRecord.taxYear}?`;
}

const DeleteTaxRecord = (props: IOwnProps) => {
    const { id, id2, id3 } = useParams<{
        id: string; // Bankruptcy case id
        id2: string; // Tract id
        id3: string; // Property account id
    }>();
    const { propertyAccountStore } = useBankruptcyCaseStore();
    const canEdit = propertyAccountStore.data.canEdit;

    const handleDelete = async () => {
        if (!id2 || !id3) {
            return;
        }
        if (props.taxRecord.isSubTotal) {
            // Delete all tax records for the year
            await propertyAccountStore.deleteTaxRecordsByYear(
                id3,
                props.taxRecord.taxYear
            );
        } else if (props.taxRecord.isTotal) {
            // Delete all tax records for the property account
            await propertyAccountStore.deleteAllTaxRecords(id3);
        } else {
            // Delete a single tax record
            await propertyAccountStore.deleteTaxRecord(id3, props.taxRecord.id);
        }
    };

    const deleteText = getDeleteMessage(props.taxRecord);

    if (!canEdit) {
        return <></>;
    }
    return (
        <>
            <TableCellActions>
                <ContextButton
                    menuList={
                        <DeleteButton
                            onClick={handleDelete}
                            type="menu"
                            subtitle={deleteText}
                        />
                    }
                />
            </TableCellActions>
        </>
    );
};
export default observer(DeleteTaxRecord);
