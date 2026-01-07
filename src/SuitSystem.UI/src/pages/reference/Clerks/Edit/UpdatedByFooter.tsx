import { IClerk } from '../../../../app/interfaces/IClerk';
import Form from '../../../../components/Form';

interface IProps {
    clerk?: IClerk;
}

const UpdatedByFooter = ({ clerk }: IProps) => {
    return (
        <Form.Span
            label="Updated by"
            name="LastUpdated" 
        />
    );
};
export default UpdatedByFooter;
