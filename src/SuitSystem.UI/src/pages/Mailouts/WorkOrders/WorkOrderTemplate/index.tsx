import Debug from 'debug';
import { useEffect, useState } from 'react';
import { useLocation, useParams } from 'react-router-dom';
import { IListOption } from '../../../../app/interfaces/IListOption';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import { createWorkOrderTemplateDefaults } from './defaults';
import { IWorkOrder, IWorkOrderData } from './interface';
import { workOrderTemplateValidation } from './validation';
import PageWithPanelScroll, {
    IPanelConfig
} from '../../../../components/layout/SideNav/PageWithPanelScroll';
import { createWorkOrderPanelConfig } from './Forms/createWorkOrderPanelConfig';

const log = Debug('pages:Mailouts:WorkOrders:WorkOrderTemplate');

export const WorkOrderTemplate = () => {
    const [defaults, setDefaults] = useState<IWorkOrderData | undefined>(
        undefined
    );
    const [template, setTemplate] = useState<IWorkOrder | undefined>(undefined);
    const [subjurisdictionList, setSubjurisdictionList] = useState<
        IListOption[]
    >([]);
    const [errorList, setErrorList] = useState<IListOption[]>([]);

    const { workOrderStore, commonStore } = useMailoutStore();
    const { id } = useParams();
    const location = useLocation();

    const handleSubmit = async (data: IWorkOrderData) => {
        log('submitting data: ', data);
        if (id) {
            await workOrderStore.updateWorkOrder(id, data);
        }
    };
    useEffect(() => {
        // On a route change we need to reset the form
        setDefaults(undefined);
        if (id) {
            const getDefaults = async () => {
                const workOrder = await workOrderStore.getWorkOrderById(id);
                const list = workOrder
                    ? await commonStore.getSubjursdictionList(
                          workOrder.jurisdictionCode
                      )
                    : [];
                log('subjurisdiction list', list);
                const filteredList = [];
                const errorList = [];
                for (let i = 0; i < list.length; i++) {
                    if (list[i].Active) {
                        filteredList.push({
                            label: list[i].DisplayName,
                            value: list[i].Id
                        });
                    } else {
                        errorList.push({
                            label: list[i].DisplayName,
                            value: list[i].Id
                        });
                    }
                }

                setSubjurisdictionList(filteredList);
                setErrorList(errorList);

                if (workOrder) {
                    setTemplate(workOrder);
                    const d = createWorkOrderTemplateDefaults(workOrder);
                    setDefaults(d);
                }
            };
            getDefaults();
        }
    }, [id, location.pathname]);

    const year = template?.currentTaxYear;
    const panelConfig: IPanelConfig[] = createWorkOrderPanelConfig({
        subjurisdictionList,
        errorList,
        includeSpanish: template?.includeSpanish || false,
        currentTaxYear: year,
    })

    const formConfig = workOrderStore.loading
        ? undefined
        : {
              defaultValues: defaults,
              validation: workOrderTemplateValidation,
              onSubmit: handleSubmit
          };

    return (
        <>
            <PageWithPanelScroll
                broadcastChannel={workOrderStore.broadcastChannel}
                panelConfig={panelConfig}
                itemTitle="Work Order"
                formConfig={formConfig}
                isLoading={workOrderStore.loading}
            />
        </>
    );
};
export default WorkOrderTemplate;
