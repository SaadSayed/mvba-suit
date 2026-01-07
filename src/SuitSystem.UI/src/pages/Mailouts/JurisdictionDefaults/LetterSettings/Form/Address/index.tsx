import { useParams } from "react-router-dom";
import Form from '../../../../../../components/Form';
import { Text, Link } from '@fluentui/react-components';

import { IJurisdictionLetterSetup } from '../../interfaces';
import { createAddressList, createPhoneList } from './utilts';
import { createJurisdictionRoutePath, JurisdictionRoutePath } from '../../../../../Jurisdiction/routes';
import { IJurisdictionLetterFormNames } from '../interfaces';

const Address = ({
    letter
}: { letter?: IJurisdictionLetterSetup }) => {
    const returnAddressList = letter? createAddressList(letter.returnAddressList) : [];
    const letterheadAddressList = letter? createAddressList(letter.letterheadAddressList) : [];
    const letterPhoneNumberList = letter? createPhoneList(letter.letterPhoneNumberList) : [];
    const { id } = useParams<{ id: string }>();
 
    return (
        <>
            <Form.RadioGroup<IJurisdictionLetterFormNames>
                name="ReturnAddress"
                label="Return Address"
                list={returnAddressList}
            />
            <Form.RadioGroup<IJurisdictionLetterFormNames>
                name="LetterheadAddress"
                label="Letterhead Address"
                list={letterheadAddressList}
            />
            <Form.RadioGroup<IJurisdictionLetterFormNames>
                name="LetterPhoneNumber"
                label="Letter Phone Number"
                list={letterPhoneNumberList}
                info={<>
                {id && 
                    <Text>
                        Phone numbers are set on the{" "}
                        <Link href={createJurisdictionRoutePath(id, JurisdictionRoutePath.edit)}>Jurisdiction</Link>.
                    </Text>
                }</>}
            />
        </>
    );
};
export default Address;
