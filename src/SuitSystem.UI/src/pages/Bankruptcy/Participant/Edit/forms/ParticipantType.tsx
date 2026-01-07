import Form from '../../../../../components/Form';
import { IBankruptcyParticipantFormNames } from '../../interfaces';
import { PARTICIPANT_TYPE_LIST, SERVICE_TYPE_LIST } from '../constants';
import useGlobalFormContext from '../../../../../hooks/useFormContext';
import { useEffect, useState } from 'react';
import { useParams } from "react-router-dom";
import { useConfirm } from '../../../../../components/Dialog/ConfirmDialog/utils';

export const ParticipantType = () => {
    const [showCustomField, setShowCustomField] = useState(false);
    const { id, id2 } = useParams<{ id: string, id2: string }>();
   
    const [ isLocked, setIsLocked ] = useState(true);
    const { currentValues } = useGlobalFormContext();

  
    useEffect(() => {
        if (currentValues.ParticipantType === 'custom') {
            setShowCustomField(true);
        } else {
            setShowCustomField(false);
        }
    }, [currentValues.ParticipantType]);

    const handleLockButtonClick = (disabled: boolean) => {
        if (isLocked && disabled===false) {
            useConfirm({
                title: 'Unlock',
                subtitle: 'Changing the participant may change the associated data. Do you wish to continue? ',
                onConfirm: () => {
                    setIsLocked(disabled);
                },
                onCancel: () => {
                    setIsLocked(true);
                },
                confirmText: 'Continue',
                cancelText: 'Cancel'
            });
        }
        else {
            setIsLocked(disabled);
        }
    }

    return (
        <>
            <Form.Select<IBankruptcyParticipantFormNames>
                list={PARTICIPANT_TYPE_LIST}
                label="Participant Type"
                name="ParticipantType"
                isDisabled={id2 ? isLocked : false}
                setIsDisabled={id2 ? handleLockButtonClick: undefined}
            />
            {showCustomField && (
                <Form.Input<IBankruptcyParticipantFormNames>
                    label="Custom Participant Type"
                    name="CustomParticipantType"
                />
            )}
        </>
    );
};
