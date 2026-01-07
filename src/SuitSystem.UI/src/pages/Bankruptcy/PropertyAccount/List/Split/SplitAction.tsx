import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import { useParams } from "react-router-dom";
import { SplitButton } from '../../../../../components/Toolbar/Components/SplitButton';

interface IOwnProps {
    propertyAccountIds: string[];
}

const SplitAction = (props: IOwnProps) => {
    const { tractStore } = useBankruptcyCaseStore();
    const { id, id2 } = useParams<{ id: string; id2: string }>();

    const handleAction = async () => {
        if (id2) {
            await tractStore.splitTracts(id2, props.propertyAccountIds);      
        }
    };

    return (
        <>
            <SplitButton
                tooltip="Split accounts"
                onClick={handleAction}
                disabled={props.propertyAccountIds.length < 1}
                isLoading={tractStore.isSplittingOrMerging}
            />
        </>
    );
};
export default observer(SplitAction);
