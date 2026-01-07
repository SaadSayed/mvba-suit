import { MenuItem } from "@fluentui/react-components";
import { INewspaper } from "./INewspaper";
import { useStore } from "../../../app/stores/store";
import { DeleteButton } from "../../../components/Toolbar/Components/DeleteButton";
import { userHasReferencePageEditPermission } from "../userPermissions";
import { DownloadIcon } from "../../../components/icons";
import { useSuitReferenceStore } from "../../../app/stores/suitReferenceStore/store";

const ActionList = ({ newspaper }: { newspaper: INewspaper}) => {
    const { userStore } = useStore();
    const { newspaperStore } = useSuitReferenceStore();
    const editPermissions = userHasReferencePageEditPermission(
        userStore.effectivePermissions
    );
    const title = `${newspaper.county?.label} - ${newspaper.name}`
    return (
        <>
            {editPermissions && (
                <DeleteButton
                    onClick={() => newspaperStore.deleteNewspaper(newspaper.id)}
                    type="menu"
                    subtitle={`Are you sure you want to delete ${title}?`}
                />
            )}

            <MenuItem
                onClick={() => newspaperStore.downloadPrintLabels([newspaper.id])}
                icon={<DownloadIcon />}
            >
                Download Labels
            </MenuItem>
        </>
    );
};
export default ActionList;
