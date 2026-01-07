import { makeStyles } from '@fluentui/react-components';
import useWindowDimensions from '../../hooks/useWindowDimensions';

interface TripleColumnProps {
    left: React.ReactNode;
    middle: React.ReactNode;
    right: React.ReactNode;
    
}
const useStyles = makeStyles({
    row: {
        display: 'flex',
        flexDirection: 'row',
        flexWrap: 'wrap',
        width: '100%',
    },
    column: {
        display: 'flex',
        flexDirection: 'column',
        flexBasis: '100%',
        flex: '1'
    }
});

const TripleColumn = ({ left, right, middle }: TripleColumnProps) => {
    const styles = useStyles();
    const dimensions = useWindowDimensions();
    if (dimensions && dimensions.width < 1250) {
        return (
            <>
                {left}
                <br />
                {middle}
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
                <div className={styles.column}
                    style={{
                        maxWidth:  'auto',
                        paddingRight: '8px'
                    }}
                >{left}</div>
                <div className={styles.column}
                    style={{
                        maxWidth:  'auto',
                        paddingRight: '8px'
                    }}
                >{middle}</div>
                <div className={styles.column}>{right}</div>
            </div>
        </div>
    );
};
export default TripleColumn;
