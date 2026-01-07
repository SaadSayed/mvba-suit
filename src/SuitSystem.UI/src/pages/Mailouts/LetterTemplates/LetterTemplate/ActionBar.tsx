import {
    Button,
    makeStyles,
    tokens,
    Toolbar,
    Tooltip
} from '@fluentui/react-components';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import { useNavigate, useParams } from 'react-router-dom';
import { StatusIcon } from '../../../../components/icons';
import { useEffect, useState } from 'react';

export const useToggleActiveStyles = makeStyles({
    active: {
        color: tokens.colorPaletteGreenForeground1,
        ':hover': {
            color: tokens.colorPaletteGreenForeground1
        }
    },
    inactive: {
        color: tokens.colorStatusDangerForeground1,
        ':hover': {
            color: tokens.colorStatusDangerForeground1
        }
    }
});

const ActionBar = () => {
    const { letterTemplateStore } = useMailoutStore();
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();
    const styles = useToggleActiveStyles();
   
    const [isActive, setIsActive] = useState<boolean>(false);

    useEffect(() => {
        const fetchStatus = async () => {
            if (id) {
                const letterTemplate =
                    await letterTemplateStore.getLetterTemplateById(id);
                if (letterTemplate) {
                    setIsActive(letterTemplate.status === 'Active');
                }
            }
        };
        fetchStatus();
    }, [id]);

    const handleStatusChange = async () => {
        if (id) {
            await letterTemplateStore.toggleIsActive(id);
            navigate(`/mailouts/letter-templates`);
        }
    };
    const ACTIVE = 'Deactivate this letter template';
    const INACTIVE = 'Activate this letter template';

    return (
        <>
            <Tooltip
                content={isActive ? ACTIVE : INACTIVE}
                relationship="label"
            >
                <Button
                    appearance="subtle"
                    icon={<StatusIcon />}
                    onClick={handleStatusChange}
                    className={isActive ? styles.inactive : styles.active}
                />
            </Tooltip>
        </>
    );
};
export default ActionBar;
