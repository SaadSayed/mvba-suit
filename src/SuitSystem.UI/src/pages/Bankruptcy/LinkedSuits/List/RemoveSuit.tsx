import { observer } from 'mobx-react-lite';
import * as yup from 'yup';
import { validateInput } from '../../../../components/Form/validateSchema';
import Form from '../../../../components/Form';
import Dialog from '../../../../components/Dialog';
import { DeleteIcon } from '../../../../components/icons';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { useDeleteStyles } from '../../../../components/Toolbar/Components/DeleteButton';
import { Spinner, ToolbarButton, Tooltip } from '@fluentui/react-components';

interface IOwnProps {
    label?: string;
    isDisabled?: boolean;
    bankruptcyId: string;
    suitIds: string[];
    isLoading?: boolean;
}

const validationSchema = yup.object({
    Reason: validateInput('A reason is required')
});
export type FormData = yup.Asserts<typeof validationSchema>;
type FormNames = keyof FormData;

const RemoveSuit = (props: IOwnProps) => {
    const { linkedSuitsStore } = useBankruptcyCaseStore();
    const className = useDeleteStyles();
    const handleSubmit = async () => {
        await linkedSuitsStore.removeSuit(props.bankruptcyId, props.suitIds);
    };

    if (props.isLoading) {
        return <Spinner size="tiny" />;
    }

    return (
        <>
            <Tooltip content={'Remove suit from case'} relationship="label">
                <ToolbarButton
                    aria-label="remove-suit-button"
                    data-testid="remove-suit-button"
                    disabled={props.isDisabled}
                    icon={
                        <DeleteIcon
                            className={props.isDisabled ? '' : className.icon}
                        />
                    }
                    onClick={handleSubmit}
                >
                    {props.label}
                </ToolbarButton>
            </Tooltip>
        </>
    );
};
export default observer(RemoveSuit);
