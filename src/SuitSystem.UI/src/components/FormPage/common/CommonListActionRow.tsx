import { TableRowId } from '@fluentui/react-components';
import { DeleteButton } from '../../../components/Toolbar/Components/DeleteButton';
import { DownloadButton } from '../../../components/Toolbar/Components/DownloadButton';
import { useLocation } from "react-router-dom";
import NewLinkButton from '../../../components/buttons/NewLinkButton';
import { DeleteAPI } from '../../../app/stores/abstractStores/interfaces';
import { userPermissionStorage } from '../../../app/stores/storage/storage';

export interface ICommonListActionRowProps {
    selections: TableRowId[]; // Ids of selected items
    editPermissions: boolean;
    onDelete?: (data: DeleteAPI) => Promise<void>;


    onDownload?: (ids: string[]) => Promise<void>;
    isDownloading?: boolean;
    name: string;
    includeNewButton?: boolean;
    newButtonText?: string;
    action?: React.ReactNode;
}

export const CommonListActionRow = (props: ICommonListActionRowProps) => {
    const location = useLocation();
    const newRoute = location.pathname + '/new';
    return (
        <>
            {props.includeNewButton && props.editPermissions && (
                <NewLinkButton
                    to={newRoute}
                    tooltip={props.newButtonText || 'Create new ' + props.name}
                />
            )}
            {props.action}
            {props.onDownload && (
                <>
                    <DownloadButton
                        onClick={async () =>
                            props.onDownload &&
                            props.onDownload(props.selections as string[])
                        }
                        tooltip="Download Label"
                        isLoading={props.isDownloading}
                        disabled={props.selections.length === 0}
                    />
                </>
            )}

            {(props.editPermissions && props.onDelete) && (
                <DeleteButton
                    subtitle={`Are you sure you want to delete the selected ${props.name}? This action cannot be undone.`}
                    onClick={async () =>
                        props.onDelete &&
                        props.onDelete({ ids: props.selections as string[] })
                    }
                    disabled={props.selections.length === 0}
                />
            )}
        </>
    );
};
