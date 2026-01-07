import { Toolbar } from '@fluentui/react-components';

import { DownloadButton } from '../../../components/Toolbar/Components/DownloadButton';
import EditToggleButton from '../../../components/buttons/EditToggleButton';
import { DeleteButton } from '../../../components/Toolbar/Components/DeleteButton';
import { isNonEmptyString } from '../../../app/utilities/form/isNotEmptyString';
import { DeleteAPI } from '../../../app/stores/abstractStores/interfaces';
import { useLocation } from "react-router-dom";

export interface ICommonToolbarProps {
    id: string;
    item: any;
    name: string;
    isView: () => boolean;
    editPermission: boolean;
    toggleView: () => void;
    onClickDownLoad?: (ids: string[]) => Promise<void>;
    isDownloadingLabels?: boolean;
    // Delete props 
    onClickDelete?: (data: DeleteAPI) => Promise<void>;
    routeOnDelete?: string;
    disable?: boolean;
    deleteTooltip?: string;

    actionToolbar?: React.ReactNode;
}

const hasValidAddress = (item: any): boolean => {
    const canStreet = isNonEmptyString(item?.address?.street);
    const canCity = isNonEmptyString(item?.address?.city);
    const canZipCode = isNonEmptyString(item?.address?.zipCode);
    return canCity && canStreet && canZipCode;
};

const CommonToolbar = (props: ICommonToolbarProps) => {
    if (!props.id || !props.item) return <></>;
    const disabled = !hasValidAddress(props.item);

    const location = useLocation();
    // remove the id from the routeOnDelete if it exists. Remove the everything after the last slash /
    const lastSlashIndex = location.pathname.lastIndexOf('/');
    const routeOnDelete = props.routeOnDelete
        ? props.routeOnDelete
        : location.pathname.substring(0, lastSlashIndex);

    const handleDownload = async () => {
        if (props.onClickDownLoad) {
            await props.onClickDownLoad([props.id]);
        }
    };
    const handleDelete = async () =>
        props.onClickDelete
            ? props.onClickDelete({ ids: [props.id] })
            : console.error(`Delete function not provided for ${props.name}`);

    return (
        <>
            {props.editPermission && (
                <EditToggleButton
                    isView={props.isView}
                    toggleView={props.toggleView}
                />
            )}
            {props.onClickDownLoad && (
                <>
                    <DownloadButton
                        onClick={handleDownload}
                        tooltip="Download Label"
                        isLoading={props.isDownloadingLabels}
                        disabled={disabled}
                    />
                </>
            )}
            
            {props.actionToolbar ? props.actionToolbar : <></>}

            {props.editPermission && props.onClickDelete && (
                <>
                    <DeleteButton
                        subtitle={`Are you sure you want to delete the ${props.name}? This action cannot be undone.`}
                        onClick={handleDelete}
                        to={routeOnDelete}
                        disabled={props.disable}
                        tooltip={props.deleteTooltip ?? `Delete ${props.name}`}
                    />
                </>
            )}
        </>
    );
};
export default CommonToolbar;
