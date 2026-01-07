import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import DocumentGeneratorWrapper from '../Wrapper';
import Form from '../../../../components/Form';
import { documentSelectionValidation } from './validation';
import { IBankrtuptcyDocumentTypeFormData, IBankrtuptcyDocumentTypeFormNames } from './interfaces';
import { useNavigate, useParams } from "react-router-dom";
import { useStore } from '../../../../app/stores/store';

const SelectDocuments = () => {
    const { documentGenerationStore } = useBankruptcyCaseStore();
    const { layoutStore } = useStore();
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();

    const handleContinue = async (data: IBankrtuptcyDocumentTypeFormData) => {
        documentGenerationStore.setDocuments(data);
        navigate(`/bankruptcy/${id}/document-generation-step-2`);
    };

    return (
        <>
            <DocumentGeneratorWrapper>
                <Form.Context<IBankrtuptcyDocumentTypeFormData>
                    validation={documentSelectionValidation}
                    defaultValues={{
                        DocumentTypes: []
                    }}
                >
                    <Form.InputContainer>
                        <Form.CheckGroup<IBankrtuptcyDocumentTypeFormNames>
                            name="DocumentTypes"
                            label="Select Document Types"
                            checkList={documentGenerationStore.getDocumentTypeList()}
                        />
                    </Form.InputContainer>
                    <Form.ButtonContainer>
                        <Form.SaveButton
                            text="Continue"
                            onSubmit={handleContinue}
                            isLoading={documentGenerationStore.loading}
                        />
                    </Form.ButtonContainer>
                </Form.Context>
            </DocumentGeneratorWrapper>
        </>
    );
};
export default observer(SelectDocuments);
