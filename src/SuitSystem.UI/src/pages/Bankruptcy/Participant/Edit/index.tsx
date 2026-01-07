import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { FormPage } from '../../../../components/FormPage';
import {
    IBankruptcyParticipant,
    IBankruptcyParticipantFormData
} from '../interfaces';
import { getFormDefaults } from './getFormDefaults';
import { bankruptcyParticipantValidation } from './validation';
import { observer } from 'mobx-react-lite';
import { participantPanelConfig } from './forms/panelConfig';
import { useEffect } from 'react';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';

const EditParticipant = () => {
    const { participantStore, attorneyStore } = useBankruptcyCaseStore();
    const { commonBankruptcyTrusteeStore, claimAgentStore } =
        useBankruptcyReferenceStore();
    const { id } = useParams<{ id: string }>();

    useEffect(() => {
        if (id) {
            const fetch = async () => {
                await attorneyStore.loadAttorneys(id);
                await commonBankruptcyTrusteeStore.loadList();
                await claimAgentStore.loadList();
            };
            fetch();
        }
    }, [id]);

    return (
        <>
            <FormPage<IBankruptcyParticipant, IBankruptcyParticipantFormData>
                itemName="participant"
                data={{
                    getItem: participantStore.getParticipant,
                    create: participantStore.createParticipant,
                    update: participantStore.updateParticipant,
                    delete: participantStore.deleteParticipant
                }}
                form={{
                    main: participantPanelConfig,
                    defaults: getFormDefaults,
                    validation: bankruptcyParticipantValidation
                }}
                view={{
                    isView: participantStore.isView,
                    toggleView: participantStore.toggleView,
                    setView: participantStore.setView,
                    canEdit: participantStore.data.canEdit
                }}
                routing={{
                    broadcastChannel: participantStore.broadcastChannel,
                    useSecondId: true,
                    setListId: participantStore.setListId
                }}
            />
        </>
    );
};
export default observer(EditParticipant);
