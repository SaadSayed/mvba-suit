import { ToolbarButton } from '@fluentui/react-components';
import { EditIcon, EditOffIcon } from '../icons';
import { useState } from 'react';
import { EditColor } from '@fluentui/react-icons';
import { useStore } from '../../app/stores/store';
import { observer } from 'mobx-react-lite/dist/observer';

export interface IOwnProps {
    isView: () => boolean;
    toggleView: () => void;
}

const EditToggleButton = (props: IOwnProps) => {
    const [isViewMode, setViewMode] = useState<boolean>(props.isView());

    const toggleView = () => {
        setViewMode(!isViewMode);
        props.toggleView();
    };

    return (
        <>
            <ToolbarButton
                data-testid="edit-toggle-button"
                icon={isViewMode ? <EditColor /> : <EditOffIcon />}
                onClick={toggleView}
            >
                {isViewMode ? 'Edit' : 'View'}
            </ToolbarButton>
        </>
    );
};
export default EditToggleButton;
