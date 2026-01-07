import DocumentGeneratorWrapper from './../Wrapper';
import Form from '../../../../components/Form';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { claimantValidationSchema } from './validation';
import {
    IBankrtuptcyDocumentClaimantsFormData,
    IBankrtuptcyDocumentClaimantsFormNames
} from './interfaces';
import TractList from './TractList';
import Spinner from '../../../../components/Spinner';
import { observer } from 'mobx-react-lite';
import { CommonActionButtons } from '../../controls/CommonActionButtons';
import BankruptcyTitle from '../../controls/BankruptcyTitle';
import { useNavigate, useParams } from "react-router-dom";

const SelectClaimants = () => {
    const { documentGenerationStore, claimantStore } = useBankruptcyCaseStore();
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();
    if (documentGenerationStore.loading) {
        return (
            <>
                <DocumentGeneratorWrapper>
                    <br />
                    <br />
                    <Spinner />
                </DocumentGeneratorWrapper>
            </>
        );
    }

    const handleGenerateDocument = async (
        data: IBankrtuptcyDocumentClaimantsFormData
    ) => {
        if (!id) {
            return;
        }
        await documentGenerationStore.generateDocuments({
            bankruptcyCaseId: id,
            claimantIds: data.Claimants,
            tractIds: []
        });

        navigate(`/bankruptcy/${id}/document-generation-completed`);
    };

    const isOnlyNoticeOfAppearanceSelected =
        documentGenerationStore.selectedDocuments.length === 1 &&
        documentGenerationStore.selectedDocuments[0] === 'noticeofappearance';
    return (
        <>
            <DocumentGeneratorWrapper>
                <Form.Context<IBankrtuptcyDocumentClaimantsFormData>
                    validation={claimantValidationSchema}
                    defaultValues={{
                        Claimants: []
                    }}
                >
                    <Form.InputContainer>
                        <Form.ListBuilder<IBankrtuptcyDocumentClaimantsFormNames>
                            name="Claimants"
                            label="Claimants"
                            list={claimantStore.claimantListOptions}
                        />
                    </Form.InputContainer>
                    {isOnlyNoticeOfAppearanceSelected ? (
                        <>
                            <Form.ButtonContainer>
                                <Form.SaveButton
                                    onSubmit={handleGenerateDocument}
                                    text="Generate Document(s)"
                                />
                            </Form.ButtonContainer>
                        </>
                    ) : (
                        <TractList />
                    )}
                </Form.Context>
            </DocumentGeneratorWrapper>
        </>
    );
};
export default observer(SelectClaimants);
