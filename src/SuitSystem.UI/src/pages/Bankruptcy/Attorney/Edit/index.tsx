import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { FormPage } from '../../../../components/FormPage';
import {
    IBankruptcyAttorney,
    IBankruptcyAttorneyFormData
} from '../interfaces';
import { observer } from 'mobx-react-lite';
import { attorneyPanelConfig } from './Forms/panelConfig';
import { getFormDefaults } from './Forms/getFormDefaults';
import { bankruptcyAttorneyValidation } from './Forms/validation';
import { useEffect } from 'react';
import { useBankruptcyReferenceStore } from '../../../../app/stores/bankruptcyReferenceStore/store';

const EditAttorney = () => {
    const { attorneyStore, participantStore } = useBankruptcyCaseStore();
    const { commonBankruptcyAttorneyStore } = useBankruptcyReferenceStore();
    const { id } = useParams<{ id: string }>();
    useEffect(() => {
        if (id) {
            const fetch = async () => {
                await participantStore.loadParticipants(id);
                await commonBankruptcyAttorneyStore.loadList();
            };
            fetch();
        }
    }, [id]);

    return (
        <>
            <FormPage<IBankruptcyAttorney, IBankruptcyAttorneyFormData>
                itemName="attorney"
                data={{
                    getItem: attorneyStore.getAttorney,
                    create: attorneyStore.createAttorney,
                    update: attorneyStore.updateAttorney,
                    delete: attorneyStore.deleteAttorney
                }}
                form={{
                    main: attorneyPanelConfig,
                    defaults: getFormDefaults,
                    validation: bankruptcyAttorneyValidation
                }}
                view={{
                    isView: attorneyStore.isView,
                    toggleView: attorneyStore.toggleView,
                    setView: attorneyStore.setView,
                    canEdit: attorneyStore.data.canEdit
                }}
                routing={{
                    broadcastChannel: attorneyStore.broadcastChannel,
                    useSecondId: true,
                    setListId: attorneyStore.setListId
                }}
            />
        </>
    );
};
export default observer(EditAttorney);
