import { Toolbar } from '@fluentui/react-components';
import { DownloadButton } from '../../../../components/Toolbar/Components/DownloadButton';
import { DeleteButton } from '../../../../components/Toolbar/Components/DeleteButton';
import { CoPlaintiffRoutePath } from '../routes';
import { canDownloadLabel } from '../Edit/utils';
import React, { useEffect } from 'react';
import EditToggleButton from '../../../../components/buttons/EditToggleButton';
import { useNavigate } from "react-router-dom";
import Debug from 'debug';
import { useSuitReferenceStore } from '../../../../app/stores/suitReferenceStore/store';
const log = Debug('pages:reference:CoPlaintiffs:Toolbar');

interface IClerkToolbar {
    coPlaintiffId: string;
    isView: () => boolean;
    toggleView: () => void;
}

const CoPlaintiffToolbar = (props: IClerkToolbar) => {
    const { coPlaintiffStore } = useSuitReferenceStore();
    const [disable, setDisable] = React.useState<boolean>(false);
    const navigate = useNavigate();
    useEffect(() => {
        const fetch = async () => {
            const coPlaintiff = await coPlaintiffStore.getCoPlaintiffById(
                props.coPlaintiffId
            );
            const canDownload = coPlaintiff
                ? canDownloadLabel(coPlaintiff.address)
                : false;
            setDisable(!canDownload);
        };
        fetch();
    }, [props.coPlaintiffId, coPlaintiffStore.loading]);

    const handleDelete = async () => {
         log("handleDelete id: ", props.coPlaintiffId);
        await coPlaintiffStore.deleteCoPlaintiff(props.coPlaintiffId)
        navigate(CoPlaintiffRoutePath.ListCoPlaintiffs)
    }

    return (
        <Toolbar aria-label="co-plaintiff-toolbar">
            <EditToggleButton
                isView={props.isView}
                toggleView={props.toggleView}
            />
            <DownloadButton
                onClick={() =>
                    coPlaintiffStore.downloadLabels([props.coPlaintiffId])
                }
                disabled={disable}
            />
            {/**
             * <NewAmountType />
             */}
            
            <DeleteButton
                onClick={handleDelete}
                subtitle="Are you sure you want to delete the co-plaintiff? This action cannot be undone."
            />
        </Toolbar>
    );
};
export default CoPlaintiffToolbar;
