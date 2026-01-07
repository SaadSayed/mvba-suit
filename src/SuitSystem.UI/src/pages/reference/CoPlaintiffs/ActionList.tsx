import { MenuItem } from '@fluentui/react-components';
import { ICoPlaintiffListItem } from '../../../app/interfaces/ICoPlaintiff';
import { DeleteButton } from '../../../components/Toolbar/Components/DeleteButton';
import { DownloadIcon } from '../../../components/icons';
import { useSuitReferenceStore } from '../../../app/stores/suitReferenceStore/store';

const ActionList = ({ coPlaintiff }: { coPlaintiff: ICoPlaintiffListItem }) => {
   const { coPlaintiffStore } = useSuitReferenceStore();
    const title = coPlaintiff.name;
    return (
        <>
            <DeleteButton
                onClick={() =>
                    coPlaintiffStore.deleteCoPlaintiff(coPlaintiff.id)
                }
                type="menu"
                subtitle={`Are you sure you want to delete ${title}?`}
            />

            <MenuItem
                onClick={() =>
                    coPlaintiffStore.downloadLabels([coPlaintiff.id])
                }
                icon={<DownloadIcon />}
            >
                Download Labels
            </MenuItem>
        </>
    );
};
export default ActionList;
