import { DownloadButton } from '../../../../../components/Toolbar/Components/DownloadButton';
import { DeleteButton } from '../../../../../components/Toolbar/Components/DeleteButton';
import { useNavigate, useParams } from "react-router-dom";
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import { RoutePath } from '../../../routes';
import { observer } from 'mobx-react-lite';

const EventToolbar = () => {
    const { workOrderEventId, id } = useParams<{
        workOrderEventId: string;
        id: string;
    }>();
    const { workOrderStore } = useMailoutStore();
    const navigate = useNavigate();

    const handleDownload = async () => {
        if (workOrderEventId && id) {
            await workOrderStore.generateWorkOrderEventDocument({
                workOrderId: id,
                workOrderEventId
            });
        }
    };

    const handleDelete = async () => {
        if (workOrderEventId && id) {
            await workOrderStore.deleteWorkOrderEvent({
                workOrderEventId,
                workOrderId: id
            });
            navigate(`${RoutePath.WorkOrders}/${id}`);
        }
    };

    return (
        <>
            <DownloadButton
                tooltip="Download the work order event document"
                onClick={handleDownload}
                isLoading={workOrderStore.isGeneratingFile}
            />
            <DeleteButton
                tooltip="Delete the work order run"
                onClick={handleDelete}
            />
        </>
    );
};
export default observer(EventToolbar);
