import { ClearButton } from '../Address/ClearButton';
import { DisplayError } from '../DisplayError';
import Input from '../TextBox/InputForm';
import Wrapper from '../helpers/Wrapper';

interface PostalCodeProps {
    id?: string;
    idClearButton: string;
    name?: string;
    handleReset: () => void;
}

export const PostalCode = ({
    handleReset,
    idClearButton,
    id = 'PostalCode',
    name = 'PostalCode'
}: PostalCodeProps) => {
    return (
        <>
            <Wrapper label={'Postal Code'} name={name} id={name}>
                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'row'
                    }}
                >
                    <div style={{ float: 'left' }}>
                        <Input
                            id={id}
                            name={name}
                            label={'Zip:'}
                            formWidth={'120px'}
                        />
                    </div>
                    <div style={{ float: 'left' }}>
                        <ClearButton
                            handleReset={handleReset}
                            idPrefix={idClearButton}
                        />
                    </div>
                    <div
                        style={{
                            flexGrow: 1,
                            minWidth: '300px',
                            width: '100%',
                            paddingTop: '10px'
                        }}
                    >
                        <DisplayError name={name} />
                    </div>
                </div>
            </Wrapper>
        </>
    );
};
