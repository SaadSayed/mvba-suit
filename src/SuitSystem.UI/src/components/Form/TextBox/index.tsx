import InputForm from './InputForm';
import { IRHFComponentProps } from '../interfaces';
import Wrapper from '../helpers/Wrapper';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { Span } from '../Span';

/**
 * TextBox
 * @param props
 * @returns Hook Form TextBox
 */
export const TextBox = <Type,>(props: IRHFComponentProps<Type>) => {
    const { isView } = useGlobalFormContext();
    if (isView || props.isViewOnly) {
        return <Span<Type> {...props} />;
    }

    return (
        <Wrapper<Type> {...props}>
            <InputForm<Type> {...props} />
        </Wrapper>
    );
};
