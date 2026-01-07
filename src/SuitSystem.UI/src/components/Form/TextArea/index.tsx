import { TextAreaProps } from './Form';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { View } from './View';
import { TextArea as Form } from './Form';

export const TextArea = <T,>(props: TextAreaProps<T>) => {
    const { isView } = useGlobalFormContext();
    if (isView || props.isViewOnly) {
        return <View {...props} />;
    }
    return <Form {...props} />;
};
