import { useEffect, useState } from 'react';
import { useParams } from "react-router-dom";
import { useMailoutStore } from '../../../../../../app/stores/mailoutStore';
import { IWorkOrderEvent } from '../../interface';
import { WorkOrderNestedTabMenu } from '../../WorkOrderNestedTabMenu';
import { createPanelConfig } from './panels/createPanelConfig';
import PageWithPanelScroll, {
    IPanelConfig
} from '../../../../../../components/layout/SideNav/PageWithPanelScroll';
import { validateInput } from '../../../../../../components/Form/validateSchema';
import * as yup from 'yup';

const EventDetails = () => {
    const [event, setEvent] = useState<IWorkOrderEvent | undefined>(undefined);
    const { workOrderEventId, id } = useParams<{
        id: string;
        workOrderEventId: string;
    }>();
    const { workOrderStore } = useMailoutStore();

    useEffect(() => {
        if (workOrderEventId) {
            const getEvent = async () => {
                const workOrderEvent =
                    await workOrderStore.getWorkOrderEvent(workOrderEventId);
                setEvent(workOrderEvent);
            };
            getEvent();
        }
    }, [workOrderEventId]);

    const panelConfig = event ? createPanelConfig(event) : [];
    const defaultsValues = { Temp: '' };
    const tempSchema = yup.object({
        Temp: validateInput()
    });
    return (
        <>
            <WorkOrderNestedTabMenu />
            {event && (
                <PageWithPanelScroll
                    panelConfig={panelConfig as IPanelConfig[]}
                    formConfig={{
                        defaultValues: defaultsValues,
                        validation: tempSchema,
                        onSubmit: () => {}
                    }}
                    itemTitle={'Case'}
                    isView={true}
                    canEdit={false}
                />
            )}
        </>
    );
};
export default EventDetails;
