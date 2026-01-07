import { Button, Tooltip } from '@fluentui/react-components';
import { useParams } from "react-router-dom";
import { StatusIcon } from '../../../../components/icons';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { useToggleActiveStyles } from '../../../Mailouts/LetterTemplates/LetterTemplate/ActionBar';
import { useEffect, useState } from 'react';
import Spinner from '../../../../components/Spinner';

const ActionBar = () => {
    const { tractStore } = useBankruptcyCaseStore();
    const [updating, setUpdating] = useState(false);
    const [isActive, setIsActive] = useState<boolean | undefined>(undefined);
    const { id, id2 } = useParams<{
        id: string;
        id2: string;

    }>();
    const styles = useToggleActiveStyles();

    useEffect(() => {
        if (id2) {
            setIsActive(tractStore.registry.get(id2)?.isActive);
        }
    }, [tractStore.registry, id2]);

    if (isActive === undefined) return <></>;

    const handleStatusChange = async () => {
        if (id2) {
            setUpdating(true);
            const updated = await tractStore.toggleIsActive(id2);
            if (updated) {
                setIsActive(updated?.isActive);
            }
            setUpdating(false);
        }
    };
    const ACTIVE = 'Deactivate this tract';
    const INACTIVE = 'Activate this tract';

    return (
        <>
            <Tooltip
                content={isActive ? ACTIVE : INACTIVE}
                relationship="label"
            >
                <Button
                    appearance="subtle"
                    icon={updating ? <Spinner /> : <StatusIcon />}
                    onClick={handleStatusChange}
                    className={isActive ? styles.inactive : styles.active}
                />
            </Tooltip>
        </>
    );
};
export default ActionBar;
