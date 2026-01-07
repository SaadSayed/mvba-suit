
import { Badge } from '@fluentui/react-components';
import { makeStyles, Text, Link, Caption1, shorthands } from '@fluentui/react-components';

interface IOwnProps {
    listItem: string[];
    link: string;
    id: string;
    index: number;
}
const useStyles = makeStyles({
    container: {
        ...shorthands.gap('16px'),
        display: 'flex',
        flexWrap: 'wrap'
    },

    card: {
        // width: "280px",
        height: 'fit-content'
    },

    flex: {
        ...shorthands.gap('4px'),
        display: 'flex',
        flexDirection: 'row',
        alignItems: 'center'
    },

    labels: {
        ...shorthands.gap('6px')
    },

    footer: {
        ...shorthands.gap('12px')
    },

    taskCheckbox: {
        display: 'flex',
        alignItems: 'flex-start',
        ...shorthands.padding('5px'),
        height: 'fit-content'
    },

    grid: {
        ...shorthands.gap('16px'),
        display: 'flex',
        flexDirection: 'column'
    },
    badge: {
        marginRight: '10px'
    }
});

const List = ({
    link,
    listItem,
    index,
    id
}: IOwnProps) => {
    const styles = useStyles();
    const list = [];
    for (let i = 1; i < listItem.length; i++) {
        list.push(<>{listItem[i]}<br /></>);
    }

    return (
        <div className={styles.taskCheckbox}>
            <Badge color="brand" shape="rounded" appearance="tint"
                className={styles.badge}
            >
                {index + 1}
            </Badge>
            <label htmlFor={`task-${index + 1}`} className={styles.labels}>
                <Text block weight="bold">
                    <Link href={link}>{[listItem[0]]} </Link>
                </Text>
                <Caption1 block>
                    {list}
                </Caption1>
            </label>
        </div>
    );
};
export default List;
