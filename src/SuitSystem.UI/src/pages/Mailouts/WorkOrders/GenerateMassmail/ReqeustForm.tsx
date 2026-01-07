import { useNavigate, useParams } from "react-router-dom";
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import { useStore } from '../../../../app/stores/store';
import { APIListItemToIListOption } from '../../../../app/utilities/listOption/convertListITemToIListOption';
import Form from '../../../../components/Form';
import { GENERATE_FORM_NAMES } from './constants';
import { IGenerateMassmailFormData, IGenerateMassmaillFormNames } from './interfaces';
import { validationSchema } from './validation';
import { RoutePath } from '../../routes';
import { useEffect, useState } from 'react';
import { IListOption } from '../../../../app/interfaces/IListOption';
import { IWorkOrder } from '../WorkOrderTemplate/interface';
import { validateWorkOrderTemplate } from '../WorkOrderTemplate/validation';
import { Message } from '../../../error/Message';

const RequestForm = () => {
    const [dataLoadList, setDataLoadList] = useState<IListOption[]>([]);
    const [isLoading, setIsLoading] = useState(false);
    const [workOrder, setWorkORder] = useState<IWorkOrder | null>(null);
    const [isReady, setIsReady] = useState<boolean | undefined>(undefined);
    const { userStore } = useStore();
    const { id } = useParams<{ id: string }>();
    const batchList = userStore.orderedBatchList.map(
        APIListItemToIListOption
    );
    const { workOrderStore, commonStore } = useMailoutStore();
    const navigate = useNavigate();

    useEffect(() => {
        if (id) {
            const getDataload = async () => {
                setIsLoading(true);
                const workOrder = await workOrderStore.getWorkOrderById(id);
                const workOrderIsReady = validateWorkOrderTemplate(workOrder);
                setIsReady(workOrderIsReady);
                setWorkORder(workOrder ?? null);
                const jurisdicitonId = workOrder?.jurisdictionCode;
                const list = jurisdicitonId
                    ? await commonStore.getDataLoadsList(jurisdicitonId)
                    : [];
                setDataLoadList(list);
                setIsLoading(false);
            };
            getDataload();
        }
    }, [id]);

    const handleSubmit = async (data: IGenerateMassmailFormData) => {
        if (id) {
            const alert = await workOrderStore.generateMassmail({
                workOrderId: id,
                data
            });
            if (alert?.Type === 'success') {
                navigate(`${RoutePath.WorkOrders}/${id}/event-history`);
            }
        }
    };

    const events = workOrder?.eventList;

    const list = [
        { label: 'Run', value: 'run' },
        { label: 'Add-on', value: 'add on' },
        { label: 'Test', value: 'test' }
    ];
  

    const formDefaults = {
        Dataload: dataLoadList.length > 0 ? dataLoadList[0].value : null,
        BatchId: null,
        RunType: 'run',
        TaxType: 'totaldue',
        TaxMin: workOrder?.minimumTaxAmount ?? '',
        TaxMax: '',
        AggregateTaxDueByOwner: true,
        FileFormat: workOrder?.includeSpanish ? 'renkim-include-spanish' : 'renkim'
    };
    return (
        <>
            {(isReady !== undefined && !isReady) && (
                <Message message="This work order is not ready to be generated. Please complete all required fields." />
            )}

            <Form.Context
                defaultValues={formDefaults}
                isLoading={isLoading}
                validation={validationSchema}
            >
                <Form.InputContainer>
                    <Form.Select<IGenerateMassmaillFormNames>
                        name={'Dataload'}
                        label="Dataload"
                        list={dataLoadList}
                    />
                    <Form.Select<IGenerateMassmaillFormNames>
                        name={'BatchId'}
                        label="Batch"
                        list={batchList}
                    />
                    <Form.Select<IGenerateMassmaillFormNames>
                        name={'RunType'}
                        label="Run Type"
                        list={list}
                    />
                    <Form.RadioGroup<IGenerateMassmaillFormNames>
                        name={'TaxType'}
                        label="Tax Type"
                        list={[
                            { label: 'Total due', value: 'totaldue' },
                            { label: 'Total base tax', value: 'basetax' }
                        ]}
                    />
                    <Form.Currency<IGenerateMassmaillFormNames>
                        name={'TaxMin'}
                        label="Greater than or equal to"
                    />
                    <Form.Currency<IGenerateMassmaillFormNames>
                        name={'TaxMax'}
                        label="Less than or equal to"
                    />
                    <Form.Checkbox<IGenerateMassmaillFormNames>
                        name={'AggregateTaxDueByOwner'}
                        label="Aggregate Tax Due By Owner for Amount Range"
                    />
                    <Form.RadioGroup<IGenerateMassmaillFormNames>
                        name={'FileFormat'}
                        label="File Format"
                        list={workOrderStore.massMailFileFormatList}
                    />
                </Form.InputContainer>
                {isReady && (
                    <Form.ButtonContainer>
                        <Form.SaveButton
                            text={'Create'}
                            onSubmit={handleSubmit}
                        />
                        <Form.ResetButton />
                    </Form.ButtonContainer>
                )}
            </Form.Context>
        </>
    );
};
export default RequestForm;
