import { ToolbarButton } from '@fluentui/react-toolbar';
import { IItemNav } from '.';
import { useLocation, useNavigate, useParams } from "react-router-dom";
import { truncateString } from '../../../app/utilities/text/truncateString';
import {
    Badge,
    makeStyles,
    Skeleton,
    SkeletonItem,
    Spinner,
    tokens,
    Tooltip
} from '@fluentui/react-components';
import { useStore } from '../../../app/stores/store';

interface IItemListProps {
    items: IItemNav[];
    currentIndex: number;
}

const useStyles = makeStyles({
    active: {
        backgroundColor: tokens.colorNeutralBackground3,
        color: tokens.colorNeutralForeground1,
        fontWeight: 'bold',
        //textDecoration: 'underline',
        ':hover': {
            backgroundColor: tokens.colorNeutralBackground3,
            color: tokens.colorNeutralForeground1
        }
    },
    inactive: {
        fontWeight: 'normal',
        ':hover': {
            //backgroundColor: tokens.colorNeutralBackground3,
            textDecoration: 'underline',
            color: tokens.colorBrandForeground1
        }
    },
    badge: {
        marginRight: '8px'
    }
});

export const ItemList = ({ items, currentIndex }: IItemListProps) => {
    const { layoutStore } = useStore();
    const navigate = useNavigate();
    const styles = useStyles();
    const location = useLocation();
    const { id, id2 } = useParams<{ id: string; id2: string }>();

    const handleItemClick = (item: IItemNav) => {
        if (item.route === location.pathname) {
            return; // Do not navigate if the item is already selected
        }
        navigate(item.route);
    };

    if (items.length === 0) {
        return <></>;
    }

    // If there are more than 5 items, only render the current item and two items on either side
    return (
        <>
            {' '}
            {items.map((item, index) => {
                // At most only render 5 items
                // Render the current item and two items on either side
                // Unless there are less than 2 items on either side then render the difference on the other side.
                if (
                    (currentIndex < 2 && index > 4) ||
                    (currentIndex > items.length - 3 &&
                        index < items.length - 5)
                ) {
                    return <></>;
                } else if (
                    currentIndex >= items.length - 3 &&
                    items.length > 5 &&
                    index < items.length - 5
                ) {
                    return <></>;
                } else if (
                    currentIndex >= 2 &&
                    currentIndex < items.length - 3 &&
                    items.length > 5 &&
                    (index < currentIndex - 2 || index > currentIndex + 2)
                ) {
                    return <></>;
                }
                const truncateNumber = layoutStore.fontSize === 'small' ? 11 : layoutStore.fontSize === 'medium' ? 10 : 9;

                return (
                    <Tooltip
                        key={item.id}
                        content={`${item.title} (${index + 1} of ${items.length})`}
                        relationship="label"
                    >
                        <ToolbarButton
                            value={item.id}
                            className={
                                item.id === id2
                                    ? styles.active
                                    : styles.inactive
                            }
                            appearance={item.id === id2 ? 'primary' : 'subtle'}
                            style={{ width: '150px' }}
                            onClick={() => handleItemClick(item)}
                        >
                            {item.title === 'use-loader' ? (
                                <>
                                    <Badge className={styles.badge} color="severe">
                                        <Spinner size="extra-tiny" />
                                    </Badge>
                                    <div
                                        style={{
                                            width: '228px'
                                        }}
                                    >
                                        <Skeleton aria-label="Loading Content">
                                            <SkeletonItem size={16} />
                                        </Skeleton>
                                    </div>
                                </>
                            ) : (
                                <>
                                    <Badge className={styles.badge}
                                        color={item.id === id2 ? 'brand' : 'informative'}
                                    >
                                        {index + 1}
                                    </Badge>
                                    {truncateString(item.title, truncateNumber)}
                                </>
                            )}
                        </ToolbarButton>
                    </Tooltip>
                );
            })}
        </>
    );
};
