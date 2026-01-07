import { Button, Tooltip } from '@fluentui/react-components';
import { useParams } from "react-router-dom";
import { StatusIcon } from '../../../../components/icons';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { useToggleActiveStyles } from '../../../Mailouts/LetterTemplates/LetterTemplate/ActionBar';
import { useEffect, useState } from 'react';
import Spinner from '../../../../components/Spinner';
import { observer } from 'mobx-react-lite';

const ActionBar = () => {
    const { propertyAccountStore } = useBankruptcyCaseStore();
    const [updating, setUpdating] = useState(false);
    const [isActive, setIsActive] = useState<boolean | undefined>(undefined);
    const { id, id2, id3 } = useParams<{
        id: string;
        id2: string;
        id3: string;
    }>();
    const styles = useToggleActiveStyles();

    useEffect(() => {
        if (id3) {
            setIsActive(propertyAccountStore.registry.get(id3)?.isActive);
        }
    }, [propertyAccountStore.registry, id3]);

    if (isActive === undefined) return <></>;

    const handleStatusChange = async () => {
        if (id3) {
            setUpdating(true);
            const updated = await propertyAccountStore.toggleIsActive(id3);
            if (updated) {
                setIsActive(updated?.isActive);
            }
            setUpdating(false);
        }
    };
    const ACTIVE = 'Deactivate this property account';
    const INACTIVE = 'Activate this property account';

    if (!propertyAccountStore.data.canEdit) {
        return <></>;
    }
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
export default observer(ActionBar);
