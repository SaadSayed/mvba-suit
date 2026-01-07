import { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';
import Form from '../../index';
interface ITemplate {
    name: string;
    label: string;
    isView: boolean;
    defaultValue: string | null;
}

const Template = (args: ITemplate) => {
    const onSubmit = (data: any) => {};

    const validationSchema = yup
        .object()
        .shape({
            [args.name]: yup.string()
        })
        .required();

    const defaultValues = {
        [args.name]: args.defaultValue
    };
    return (
        <div style={{ width: '800px' }}>
            <Form.Context
                defaultValues={defaultValues}
                validation={validationSchema}
                isView={args.isView}
            >
                <Form.InputContainer>
                    <Form.TextArea name={args.name} label={args.label} />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton onSubmit={onSubmit} isLoading={false} />
                    <Form.ResetButton />
                </Form.ButtonContainer>
            </Form.Context>
        </div>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Forms/TextArea',
    component: Template,
    tags: ['autodocs']
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Edit: Story = {
    args: {
        name: 'Notes',
        label: 'Notes and Instructions:',
        isView: false,
        defaultValue: `**Use 3307 II Template - client send their own 3311's**
***HALF PAY CLIENT!!***
**ANY mailing after August 1, include half-pays as per Scott email to DAG 9/16/21**
**August 2023: "Taylor CAD will be providing MVBA will a special file to use for the August mailing. For whatever reason, many accounts they have coded installment or deferral received a letter. Not a huge deal but if they provide the file for mailing next year, it will be on them to remove the holds." - Scott email to DAG Aug 2022

**Print AUGUST MAILING on colored stock (regardless of template). Specify in email to vendor. - per Scott Howard email to Devri 10/17/2016** - DAG 

Get holds from TAC with 1st file of year`
    }
};

export const View: Story = {
    args: {
        name: 'Notes',
        label: 'Notes and Instructions:',
        isView: true,
        defaultValue: `**Use 3307 II Template - client send their own 3311's**
***HALF PAY CLIENT!!***
**ANY mailing after August 1, include half-pays as per Scott email to DAG 9/16/21**
**August 2023: "Taylor CAD will be providing MVBA will a special file to use for the August mailing. For whatever reason, many accounts they have coded installment or deferral received a letter. Not a huge deal but if they provide the file for mailing next year, it will be on them to remove the holds." - Scott email to DAG Aug 2022

**Print AUGUST MAILING on colored stock (regardless of template). Specify in email to vendor. - per Scott Howard email to Devri 10/17/2016** - DAG 

Get holds from TAC with 1st file of year`
    }
};
