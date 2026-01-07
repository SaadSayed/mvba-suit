import { IRHFComponentProps } from '../interfaces';
import Wrapper from '../helpers/Wrapper';
import { FormWidth } from '../interfaces';
import PhoneInput from "./PhoneInput"
import { unionToString } from '../../../app/utilities/types/unionToString';

export const Phone = <T, >(props: IRHFComponentProps<T>) => {
    const name = unionToString(props.name);
    return (
        <Wrapper<T>
            label={props.label}
            name={props.name}
            id={props.id ?? name}
        >
            <PhoneInput {...props}  />
        </Wrapper>
    );
};
