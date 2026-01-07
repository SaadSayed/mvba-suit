import { useBankruptcyCaseStore } from "../../../../../../../app/stores/bankruptcyCase/store";
import { IEstimateTaxes } from "./interfaces";
import useFormContext from '../../../../../../../hooks/useFormContext';
import Form from '../../../../../../../components/Form';
import { observer } from "mobx-react-lite";
import { useParams } from "react-router-dom";
import { CalculatorIcon } from "../../../../../../../components/icons";
import { formDefaults } from ".";

const EstimateAction = () => {
    const { propertyAccountStore } = useBankruptcyCaseStore();
    const { id3 } = useParams<{ id3: string }>();

    const handleSubmit = async (data: IEstimateTaxes) => {
        if( !id3 ) {
            return;
        }
        await propertyAccountStore.createEstimatedTaxRecords( data, id3);
        const { methods } = useFormContext();
        methods.reset(formDefaults());
    };
        return (
            <Form.ButtonContainer>
                <Form.SaveButton
                    onSubmit={handleSubmit}
                    isLoading={propertyAccountStore.loading}
                    text="Estimate Taxes"
                    icon={<CalculatorIcon  /> }
                />
            </Form.ButtonContainer>
        );
}
export default observer(EstimateAction);