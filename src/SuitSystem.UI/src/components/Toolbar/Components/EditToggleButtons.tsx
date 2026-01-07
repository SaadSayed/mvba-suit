import { ToolbarButton, Tooltip } from '@fluentui/react-components';
import { useMatch, useNavigate } from "react-router-dom";
import { EditIcon, ViewIcon } from '../../icons';

interface IEditToggleButtonsProps {
    editPath: string;
    viewPath: string;
}

export const EditToggleButtons = ({
    editPath,
    viewPath
}: IEditToggleButtonsProps) => {
    const navigate = useNavigate();
  
    const match = useMatch(viewPath);
    const editMatch = useMatch(editPath);

    const handleEditClick = () => navigate(editPath);
    const handleViewClick = () => navigate(viewPath);

    if (Boolean(editMatch)) {
        return (
            <Tooltip content={'View'} relationship="label">
                <ToolbarButton
                    aria-label="View"
                    // appearance={Boolean(match) ? 'primary' : 'subtle'}
                    icon={<ViewIcon />}
                    onClick={handleViewClick}
                />
            </Tooltip>
        );
    }

    return (
        <Tooltip content={'Edit'} relationship="label">
            <ToolbarButton
                aria-label="Edit"
                //appearance={Boolean(editMatch) ? 'primary' : 'subtle'}
                icon={<EditIcon />}
                onClick={handleEditClick}
            />
        </Tooltip>
    );
};
