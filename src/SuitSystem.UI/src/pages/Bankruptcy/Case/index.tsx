import { useEffect, useState } from 'react';
import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../app/stores/bankruptcyCase/store';
import { useStore } from '../../../app/stores/store';
import PageWithPanelScroll, {
    IPanelConfig
} from '../../../components/layout/SideNav/PageWithPanelScroll';
import { createPanelConfig } from './Panels/createPanelConfig';
import * as yup from 'yup';
import { validateInput } from '../../../components/Form/validateSchema';
import { observer } from 'mobx-react-lite';

const Case = () => {
    const {
        mvbaAttorneyStore,
        caseDetailsStore,
        participantStore,
        bankruptcyCaseHistoryStore,
        claimantStore
    } = useBankruptcyCaseStore();
    const { id } = useParams<{ id: string }>();
    const { commentStore } = useStore();

    useEffect(() => {
        if (id) {
            const fetchLists = async () => {
               
                await Promise.all([
                    await caseDetailsStore.getCase(id),
                    await commentStore.loadComments(id)
                ]);
              
                // Pre-fetching data for the case
                mvbaAttorneyStore.loadList();
                bankruptcyCaseHistoryStore.loadList(id);
      
            };
            fetchLists();
        }
    }, [id, commentStore.registry.size]);

    const defaultsValues = { Temp: '' };
    const tempSchema = yup.object({
        Temp: validateInput()
    });

    const casePanelConfig = createPanelConfig(id);

    // To Avoid Layout Shift We show Loading Until All Stores Are Loaded
    const loading = caseDetailsStore.loading || participantStore.loading || claimantStore.loading;
    return (
        <>
            <PageWithPanelScroll
                panelConfig={
                    casePanelConfig as IPanelConfig[]
           
            }
                formConfig={{
                    defaultValues: defaultsValues,
                    validation: tempSchema,
                    onSubmit: () => { }
                }}
                itemTitle={'Case'}
                isView={true}
                isLoading={loading}
                canEdit={caseDetailsStore.data.canEdit}
            />
        </>
    );
};
export default observer(Case);

