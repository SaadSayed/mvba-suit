import {
    DataGridBody,
    DataGridCell,
    DataGridRow,
    makeStyles,
    Skeleton,
    SkeletonItem,
    TableBody,
    TableCell,
    TableRow,
    tokens
} from '@fluentui/react-components';
import { useGridRowStyles } from '../../DataGrid/styles';

const tableLoaderStyles = makeStyles({
    wrapper: {
        width: '100%',

        padding: tokens.spacingHorizontalXL,
        justifyContent: 'center',
        alignItems: 'center'
    },

});

interface ITableProps {
    height: number;
    rows?: number;
}

function mapHeightToSkeletonSize(
    height: number
):
    | 8
    | 12
    | 16
    | 20
    | 24
    | 28
    | 32
    | 36
    | 40
    | 48
    | 56
    | 64
    | 72
    | 96
    | 120
    | 128 {
    const h = height * 0.5;
    if (h < 8) return 8;
    if (h < 12) return 12;
    if (h < 16) return 16;
    if (h < 20) return 20;
    if (h < 24) return 24;
    if (h < 28) return 28;
    if (h < 32) return 32;
    if (h < 36) return 36;
    if (h < 40) return 40;
    if (h < 48) return 48;
    if (h < 56) return 56;
    if (h < 64) return 64;
    if (h < 72) return 72;
    if (h < 96) return 96;
    if (h < 120) return 120;
    return 128;
}

const TableRowLoader = (props: ITableProps) => {
    const styles = useGridRowStyles();
    const tableStyles = tableLoaderStyles();
    const skeletonSize = mapHeightToSkeletonSize(props.height);
    const spacerSize = (props.height - skeletonSize) / 2;
    return (
        <TableRow className={styles.rows} style={{ height: props.height }}>
            <TableCell>
                <div
                    className={tableStyles.wrapper}
                    style={{
                        height: props.height,
                    }}
                >
                  <div style={{ height:spacerSize }} />
                        <Skeleton
                            appearance="translucent"
                            aria-label="Loading Content"
                        >
                            <SkeletonItem size={skeletonSize} />
                        </Skeleton>
                   
                </div>
            </TableCell>
        </TableRow>
    );
};
export const TableLoader = ({ height = 44, rows = 5 }: { height?: number, rows?: number }) => {
    const row = [];
    for (let i = 0; i < rows; i++) {
        row.push(<TableRowLoader key={i} height={height} />);
    }
    return (
        <TableBody>
            <>{row}</>
        </TableBody>
    );
};
