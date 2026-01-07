import useGlobalFormContext from '../../hooks/useFormContext';

export const Spacer = () => {
    const { isView } = useGlobalFormContext();
    if (isView) {
        return <></>;
    }
 return (
        <div style={{ height: '34px'}} />
    )
}