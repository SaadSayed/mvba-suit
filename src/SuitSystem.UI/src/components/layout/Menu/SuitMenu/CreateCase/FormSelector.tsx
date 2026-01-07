
import { SUIT_TYPE } from '.';
import { useStore } from '../../../../../app/stores/store';
import Form from '../../../../Form';

const FormSelector = () => {
    const { systemStore } = useStore();
    const { suitTypeList, loadingSuitTypes } = systemStore;
    if (loadingSuitTypes) return <></>;
    return (
        <Form.InputContainer>
            <Form.RadioGroup
                label=""
                name={SUIT_TYPE}
                list={suitTypeList}
            />
        </Form.InputContainer>
    );
};
export default FormSelector;
