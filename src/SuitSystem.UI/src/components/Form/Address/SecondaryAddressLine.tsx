import { FormWidth } from '../interfaces';
import { TextBox } from '../TextBox';

const SecondaryAddressLine = ({ name }: { name: string }) => {
    return (
        <>
            <TextBox
                name={name}
                label="Secondary"
                formWidth={FormWidth.Medium}
            />
        </>
    );
};
export default SecondaryAddressLine;
