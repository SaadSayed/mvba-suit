import {
    Spinner,
    TableRowId,
    ToolbarButton,
    Tooltip
} from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import { AddIcon } from '../../../../components/icons';
import { useNavigate, useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';

interface IOwnProps {
    selections?: TableRowId[];
}

const LinkSuitsButton = (props: IOwnProps) => {
    const { linkedSuitsStore } = useBankruptcyCaseStore();

    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();
    const handleLinking = async () => {
        if (!id) {
            console.error('No case ID found');
            return;
        }
        await linkedSuitsStore.linkSuits(id, props.selections as string[]);
        navigate(`/bankruptcy/${id}/linked-suits`);
    };
    const isDisabled =      linkedSuitsStore.loading ||
                        !props.selections ||
                        props.selections.length === 0

    return (
        <>
            <Tooltip content={'Add Suit(s)'} relationship="label">
                <ToolbarButton
                    onClick={handleLinking}
                    appearance={isDisabled ? 'subtle' : 'primary'}
                    disabled={
                        isDisabled
                    }
                    icon={
                        linkedSuitsStore.loading ? (
                            <Spinner size="extra-tiny" />
                        ) : (
                            <AddIcon />
                        )
                    }
                >
                   Add Suits</ToolbarButton>
             
            </Tooltip>
        </>
    );
};
export default observer(LinkSuitsButton);
