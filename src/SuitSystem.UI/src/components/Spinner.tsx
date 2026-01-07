import { Spinner as FluentSpinner } from '@fluentui/react-components';

interface SpinnerProps {
    size?: 'small' | 'medium' | 'large';
}

export const Spinner = ({ size='small' }: SpinnerProps) => {
    return (
        <>
            <FluentSpinner
                size={size}
            />
        </>
    );
};
export default Spinner;
