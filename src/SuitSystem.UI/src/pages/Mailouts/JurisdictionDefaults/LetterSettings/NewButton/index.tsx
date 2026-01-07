import { useNavigate, useParams } from "react-router-dom";
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import { useEffect, useState } from 'react';
import { IListOption } from '../../../../../app/interfaces/IListOption';
import Form from '../../../../../components/Form';
import * as yup from 'yup';
import { NewButton } from '../../../../../components/Toolbar/Components/NewButton';
import Dialog from '../../../../../components/Dialog';

const newLetterSchema = yup
    .object()
    .shape({
        LetterTemplates: yup
            .string()
            .default(null)
            .nullable()
            .required('A Letter Template is required.')
    })
    .required();
interface FormData extends yup.InferType<typeof newLetterSchema> {}

const NewLetter = () => {
    const { id } = useParams();
    const { jurisdictionLetterStore, letterTemplateStore } = useMailoutStore();
    const [letterList, setLetterList] = useState<IListOption[]>([]);
    const navigate = useNavigate();

    useEffect(() => {
        if (id) {
            letterTemplateStore.loadLetterTemplateList();
            const setup = async () => {
                const list =
                    await jurisdictionLetterStore.getLetterTemplateListForJurisdiction(
                        id
                    );
                if (list) {
                    setLetterList(list);
                }
            };
            setup();
        }
    }, [id]);

    const handleSubmit = async (data: { LetterTemplates: string }) => {
        const { LetterTemplates } = data;
        if (id) {
            const letter = await jurisdictionLetterStore.createLetter(
                id,
                LetterTemplates
            );
            if (letter && letter.id) {
                navigate(
                    `/mailouts/jurisdiction-defaults/${letter.jurisdictionDefaultId}/letters/${letter.id}`
                );
            }
        }
    };

    return (
        <>
            <Form.Context<FormData>
                defaultValues={{
                    LetterTemplates: ''
                }}
                validation={newLetterSchema}
                isModal
            >
                <Dialog
                    button={
                        <NewButton tooltip="New Jurisdiction Default Letter" />
                    }
                    title={'Create Jurisdiction Default Letter'}
                    content={
                        <Form.InputContainer>
                            <Form.Select
                                data-testId="SelectLetterTemplate"
                                name="LetterTemplates"
                                label="Letter Template"
                                list={letterList}
                            />
                        </Form.InputContainer>
                    }
                    actions={
                        <Form.ButtonContainer>
                            <Form.SaveButton onSubmit={handleSubmit} />
                            <Form.ResetButton />
                        </Form.ButtonContainer>
                    }
                />
            </Form.Context>
        </>
    );
};
export default NewLetter;
