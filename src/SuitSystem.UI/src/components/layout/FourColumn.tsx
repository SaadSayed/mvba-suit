import { makeStyles } from '@fluentui/react-components';
import useWindowDimensions from '../../hooks/useWindowDimensions';

interface FourColumnProps {
    left: React.ReactNode;
    leftMiddle: React.ReactNode;
    rightMiddle: React.ReactNode;
    right: React.ReactNode;
}
const useStyles = makeStyles({
    row: {
        display: 'flex',
        flexDirection: 'row',
        flexWrap: 'wrap',
        width: '100%'
    },
    column: {
        display: 'flex',
        flexDirection: 'column',
        flexBasis: '100%',
        flex: '1'
    }
});

const FourColumn = ({
    left,
    right,
    leftMiddle,
    rightMiddle
}: FourColumnProps) => {
    const styles = useStyles();
    const dimensions = useWindowDimensions();
    if (dimensions && dimensions.width < 1250) {
        return (
            <>
                {left}
                <br />
                {leftMiddle}
                <br />
                {rightMiddle}
                <br />
                {right}
                <br />
                <br />
            </>
        );
    }
    return (
        <div style={{ width: '100%' }}>
            <div className={styles.row}>
                <div
                    className={styles.column}
                    style={{
                        maxWidth: 'auto',
                        paddingRight: '8px'
                    }}
                >
                    {left}
                </div>
                <div
                    className={styles.column}
                    style={{
                        maxWidth: 'auto',
                        paddingRight: '8px'
                    }}
                >
                    {leftMiddle}
                </div>
                <div
                    className={styles.column}
                    style={{
                        maxWidth: 'auto',
                        paddingRight: '8px'
                    }}
                >
                    {rightMiddle}
                </div>
                <div className={styles.column}>{right}</div>
            </div>
        </div>
    );
};
export default FourColumn;
