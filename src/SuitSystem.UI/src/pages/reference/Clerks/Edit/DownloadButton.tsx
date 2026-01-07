import { observer } from "mobx-react-lite";
import { DownloadButton as Button} from '../../../../components/Toolbar/Components/DownloadButton';
import { useSuitReferenceStore } from "../../../../app/stores/suitReferenceStore/store";

interface Props {
    ids: string[];
    disabled?: boolean;
}

const DownloadButton = ({
    ids,
    disabled = false,
}: Props) => {
    const { clerkStore } = useSuitReferenceStore();
    const { downloadPrintLabels } = clerkStore;
    const handleDownload = () =>  downloadPrintLabels(ids)

    return (
        <Button
            onClick={handleDownload}
            tooltip="Download Label"
            isLoading={clerkStore.isDownloadingLabels}
            disabled={disabled}
        />

    );
}
export default observer(DownloadButton);