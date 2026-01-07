
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { observer } from 'mobx-react-lite';
import { claimantPanelConfig } from './forms/panelConfig';
import { getFormDefaults } from './forms/getFormDefaults';
import { validationSchema } from './forms/validation';
import {
    IBankruptcyClaimant,
    IBankruptcyClaimantFormData
} from '../interfaces';
import { FormPage } from '../../../../components/FormPage';

const EditClaimant = () => {
    const { claimantStore } = useBankruptcyCaseStore();
  
    return (
        <>
            <FormPage<IBankruptcyClaimant, IBankruptcyClaimantFormData>
                itemName="claimant"
                data={{
                    getItem: claimantStore.getClaimant,
                    create: claimantStore.createItem,
                    update: claimantStore.updateClaimant,
                    delete: claimantStore.deleteClaimant
                }}
                form={{
                    main: claimantPanelConfig,
                    defaults: getFormDefaults,
                    validation: validationSchema
                }}
                view={{
                    isView: claimantStore.isView,
                    toggleView: claimantStore.toggleView,
                    setView: claimantStore.setView,
                    canEdit: claimantStore.data.canEdit
                }}
                routing={{
                    broadcastChannel: claimantStore.broadcastChannel,
                    useSecondId: true,
                    setListId: claimantStore.setListId
                }}
            />
        </>
    );
};
export default observer(EditClaimant);
