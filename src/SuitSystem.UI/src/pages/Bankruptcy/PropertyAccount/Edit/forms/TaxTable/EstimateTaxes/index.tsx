import { useBankruptcyCaseStore } from '../../../../../../../app/stores/bankruptcyCase/store';
import Form from '../../../../../../../components/Form';

import { IEstimateTaxes } from './interfaces';
import { validationSchema } from './validation';
import { CalculatorIcon } from '../../../../../../../components/icons';
import { CommonToolbarButton } from '../../../../../../../components/Toolbar/Components/CommonToolbarButton';
import Dialog from '../../../../../../../components/Dialog';
import EstimateAction from './EstimateAction';
import { EstimateTaxesForm } from './EstimateTaxesForm';
import { observer } from 'mobx-react-lite';
import Common from '../../../../../../../app/api/common';

export const formDefaults = () => ({
        TaxYear: ''
    });

const EstimateTaxes = () => {
    const { propertyAccountStore } = useBankruptcyCaseStore();

    const defaultValues = formDefaults();
    if (propertyAccountStore.data.canEdit === false) {
        return <></>
    }
    return (
        <>
        <Form.Context<IEstimateTaxes>
                validation={validationSchema}
                defaultValues={defaultValues}
                broadcastChannel={propertyAccountStore.broadcastChannel}
                isModal
            >

                    <Dialog
                        button={<CommonToolbarButton tooltip="Estimate Taxes"  icon={<CalculatorIcon />} text={'Estimate Taxes'} />}
                        title={'Estimate Taxes'}
                        content={<EstimateTaxesForm/>}
                        actions={<EstimateAction />}
                        isLoading={propertyAccountStore.loading}
                    />
            
            </Form.Context>
        </>
    );
};
export default observer(EstimateTaxes);
