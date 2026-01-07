import Form from '../../../../components/Form';

export const CommentForm = () => {
    return (
        <>
            <Form.InputContainer>
                <Form.SubHeading 
                    text="Case History Comment"
                />
                <Form.Spacer />
                <Form.TextArea
                    label="Comments"
                    name={'Comment'}
                    rows={9}
                />
            </Form.InputContainer>
        </>
    );
}