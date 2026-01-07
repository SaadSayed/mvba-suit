import { makeStyles } from '@fluentui/react-components';
import useWindowDimensions from '../../hooks/useWindowDimensions';
import { useStore } from '../../app/stores/store';
import { observer } from 'mobx-react-lite';

interface DoubleColumnProps {
    left: React.ReactNode;
    right: React.ReactNode;
    shrinkLeft?: boolean;
    alignRight?: boolean;
    rhsTargetPadding?: string;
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
        flex: '1',
    }
});

const DoubleColumn = ({
    left,
    right,
    shrinkLeft,
    alignRight = false,
    rhsTargetPadding = undefined
}: DoubleColumnProps) => {
    const { layoutStore } = useStore();
    const styles = useStyles();
    const dimensions = useWindowDimensions();
    if (dimensions && dimensions.width < 1250) {
        return (
            <>
                {left}
                <br />
                {right}
                <br />
                <br />
            </>
        );
    }
    return (
        <>
            <div className={styles.row}>
                <div
                    className={styles.column}
                    style={{
                        maxWidth: shrinkLeft
                            ? '250px'
                            : `${(layoutStore.contentDimensions.width - 200) / 2}px`,
                        paddingRight: '8px'
                    }}
                >
                    {left}
                </div>
                {rhsTargetPadding && !alignRight ? (
                    <div className={styles.column}>
                        <div
                            style={{
                                paddingLeft: rhsTargetPadding,
                                maxWidth: `${(layoutStore.contentDimensions.width - 200) / 2}px`
                            }}
                        >
                            {right}
                        </div>
                    </div>
                ) : (
                    <div
                        className={styles.column}
                        style={{
                            alignItems: alignRight ? 'end' : 'start',
                            maxWidth: `${(layoutStore.contentDimensions.width - 200) / 2}px`
                        }}
                    >
                        {right}
                    </div>
                )}
            </div>
        </>
    );
};
export default observer(DoubleColumn);