
import { IRHFComponentProps } from '../interfaces';
import Wrapper from '../helpers/Wrapper';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { Span } from '../Span';
import InputForm from '../TextBox/InputForm';

/**
 * TextBox
 * @param props
 * @returns Hook Form TextBox
 */
export const Website = <Type,>(props: IRHFComponentProps<Type>) => {
    const { isView } = useGlobalFormContext();
    if (isView) {
        return <Span<Type> {...props} isLink/>;
    }

    return (
        <Wrapper<Type> {...props}>
            <InputForm<Type> {...props} />
        </Wrapper>
    );
};
