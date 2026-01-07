import { useBankruptcyCaseStore } from '../../../../../../../app/stores/bankruptcyCase/store';
import Form from '../../../../../../../components/Form';

import { ICalculateTaxesFormData } from './interfaces';
import { validationSchema } from './validation';
import { CalculatorIcon } from '../../../../../../../components/icons';
import { CommonToolbarButton } from '../../../../../../../components/Toolbar/Components/CommonToolbarButton';
import Dialog from '../../../../../../../components/Dialog';
import CalculateAction from './CalculateAction';
import { CalculateTaxesForm } from './CalculateTaxesForm';
import { observer } from 'mobx-react-lite';
import Common from '../../../../../../../app/api/common';

export const formDefaults = () => ({
        TaxCalculationMonth: (new Date().getMonth() + 1).toString(),
        TaxCalculationYear:(new Date().getFullYear()).toString(),
    });

const CalculateTaxes = () => {
    const { propertyAccountStore } = useBankruptcyCaseStore();

    const defaultValues = formDefaults();
    if (propertyAccountStore.data.canEdit === false) {
        return <></>
    }
    return (
        <>
        <Form.Context<ICalculateTaxesFormData>
                validation={validationSchema}
                defaultValues={defaultValues}
                broadcastChannel={propertyAccountStore.broadcastChannel}
                isModal
            >

                    <Dialog
                        button={<CommonToolbarButton tooltip="Calculate Total Due"  icon={<CalculatorIcon />} text={'Calculate Total Due'} />}
                        title={'Calculate Total Due'}
                        content={<CalculateTaxesForm/>}
                        actions={<CalculateAction />}
                        isLoading={propertyAccountStore.loading}
                    />
            
            </Form.Context>
        </>
    );
};
export default observer(CalculateTaxes);
