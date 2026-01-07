import {
    Button,
    MessageBar,
    MessageBarActions,
    MessageBarBody,
    MessageBarTitle
} from '@fluentui/react-components';
import Wrapper from '../helpers/Wrapper';

export interface Props {
    handleUpdate: (address: string) => void;
    suggestedAddress: string | null;
    id: string;
    idPrefix?: string;
    isDirty: boolean;
}

const AddressSuggestion = (props: Props) => {
    const { handleUpdate, suggestedAddress, isDirty } =
        props;
    if (!suggestedAddress || !isDirty) {
        return <></>;
    }
    const prefixId = props?.idPrefix ?? '';
    return (
        <Wrapper label=" " name=""> {/* <-- It's important to have this space in the label wapper */}
            <MessageBar key={'success'} intent={'success'}>
                <MessageBarBody>
                    <MessageBarTitle> </MessageBarTitle>
                   <span data-testid={props.id}> {suggestedAddress}</span>
  
                </MessageBarBody>
                <MessageBarActions>
                        <Button
                            appearance="transparent"
                            id={`${prefixId}Accept${props.id}`}
                            data-testid={`${props.id}-Accept`}
                            onClick={() => handleUpdate(suggestedAddress ?? '')}
                        >
                            Accept
                        </Button>
                    </MessageBarActions>
            </MessageBar>
        </Wrapper>
    );
};
export default AddressSuggestion;
