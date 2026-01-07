import { Subtitle2, makeStyles } from '@fluentui/react-components';
import useGlobalFormContext from '../../hooks/useFormContext';

const useStyles = makeStyles({
    text: {
        paddingTop: '12px',
        paddingBottom: '8px'
    }
});

export const SubHeading = ({ text }: { text: string }) => {
    const { isView } = useGlobalFormContext();
    const styles = useStyles();

    if (isView) {
        return <></>;
    }

    return <Subtitle2 className={styles.text}>{text}</Subtitle2>;
};
