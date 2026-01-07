import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { useParams } from "react-router-dom";
import { FormPage } from '../../../../components/FormPage';
import { IBankruptcyCase, IBankruptcyCaseFormData, IBankruptcyCreateCaseFormData } from '../interfaces';
import BaseRouteMenu from '../../controls/BaseRouteMenu';
import CaseDetailsForm from './form/CaseDetailsForm';
import { validationSchema } from './form/validation';
import { getFormDefaults } from './form/getFormDefaults';

const CaseDetails = () => {
    const { caseDetailsStore } = useBankruptcyCaseStore();
    const { id } = useParams<{ id: string }>();
    caseDetailsStore.setView(false);
    // NOTE: The Create method here will not be used by the Common Page.
    //  See ./New/index.tsx for the create case implementation.
    return (
        <>
            <FormPage<IBankruptcyCase, IBankruptcyCaseFormData | IBankruptcyCreateCaseFormData>
                itemName="attorney"
                data={{
                    getItem: caseDetailsStore.getCase,
                    create: caseDetailsStore.createCase,
                    update: caseDetailsStore.updateCase,
                    delete: caseDetailsStore.deleteCase
                }}
                form={{
                    main: <CaseDetailsForm />,
                    defaults: getFormDefaults,
                    validation: validationSchema
                }}
                view={{
                    isView: caseDetailsStore.isView,
                    toggleView: caseDetailsStore.toggleView,
                    setView: caseDetailsStore.setView,
                    canEdit: caseDetailsStore.data.canEdit
                }}
                routing={{
                    broadcastChannel: caseDetailsStore.broadcastChannel
                }}
            />
        </>
    );
};
export default observer(CaseDetails);
