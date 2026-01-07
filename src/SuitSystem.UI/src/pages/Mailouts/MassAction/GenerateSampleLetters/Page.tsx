import { Card } from '@fluentui/react-components';
import { cardPanelStyles } from '../../../../components/CasePanel/CardPanel';
import Form from '../../../../components/Form';
import { generateSampleLettersValidation } from './validation';
import { IGenerateSampleLettersFormData } from './interfaces';
import GenerateForm from './GenerateForm';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import { DocumentQueueAddIcon } from '../../../../components/icons';
import { sleep } from '../../../../app/utilities/test_utilities/sleep';
import { useState } from 'react';
import { useNavigate } from "react-router-dom";
import { RoutePath } from '../../routes';
import { Message } from '../../../error/Message';
const Page = () => {
    const [loading, setLoading] = useState(false);
    const { jurisdictionDefaultStore } = useMailoutStore();
    const styles = cardPanelStyles();
    const navigate = useNavigate();

    const formDefaults: IGenerateSampleLettersFormData = {
        CalculationMonth: '',
        CalculationYear: '',
        NumberOfMonths: '',
        LetterDate: null,
        CutoffDate: null,
        DeadlineDate: null,
        TaxCodeDate: null,
        TaxCodeYear: ''
    };

    const handleSubmit = async (data: IGenerateSampleLettersFormData) => {
        setLoading(true);
        const response =
            await jurisdictionDefaultStore.generateSampleLetters(data);
        await sleep(500);
        setLoading(false);
        if (response) {
            navigate(RoutePath.JurisdictionDefaults);
        }
    };

    const isWarning =
        jurisdictionDefaultStore.jurisdictionDefaultSettings
            .jurisdictionLetterDefaultIds.length === 0;

    return (
        <>
            <Card className={styles.card}>
                {isWarning && <>
                    <Message message="Sample letters are not ready to be generated. Please select jurisdiction letter(s)." />
                </>}
                <Form.Context<IGenerateSampleLettersFormData>
                    validation={generateSampleLettersValidation}
                    defaultValues={formDefaults}
                >
                    <Form.InputContainer>
                        <GenerateForm />
                    </Form.InputContainer>
                    <Form.ButtonContainer>
                        {!isWarning && (
                            <>
                                <Form.SaveButton
                                    onSubmit={handleSubmit}
                                    isLoading={loading}
                                    text="Generate"
                                    icon={<DocumentQueueAddIcon />}
                                />
                                <Form.ResetButton />
                            </>
                        )}
                    </Form.ButtonContainer>
                </Form.Context>
            </Card>
        </>
    );
};
export default Page;
