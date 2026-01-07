import { STATE_LIST } from '../../../../app/constants/STATE_LIST';
import Form from '../../../../components/Form';
import { FormWidth } from '../../../../components/Form/interfaces';
import { IBankruptcyCourtFormNames } from './interfaces';

const CourtForm = () => {
    return (
        <>
            <Form.Select<IBankruptcyCourtFormNames>
                name="State"
                label="State"
                list={STATE_LIST}
                formWidth={FormWidth.XSmall}
            />
            <Form.Input<IBankruptcyCourtFormNames>
                name="District"
                label="District"
            />
            <Form.Input<IBankruptcyCourtFormNames>
                name="Division"
                label="Division"
            />
            <Form.Input<IBankruptcyCourtFormNames> name="City" label="City" />
        </>
    );
};
export default CourtForm;
