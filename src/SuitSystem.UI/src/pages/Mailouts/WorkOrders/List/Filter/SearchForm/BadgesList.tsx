import {
    Badge,
    makeStyles,
    Text,
    ToolbarButton,
    Tooltip
} from '@fluentui/react-components';
import { IListOption } from '../../../../../../app/interfaces/IListOption';
import { DocumentIcon } from '../../../../../../components/icons/DocumentIcon';
import React from 'react';
import {
    AddCircleIcon,
    MoreCircleIcon
} from '../../../../../../components/icons';
import { over } from 'lodash';

const useStyles = makeStyles({
    hide: {
        display: 'none'
    },
    button: {
        cursor: 'pointer'
    }
});

const BadgesList = ({
    badges,
    onRemove,
    color = 'informative',
    icon = <></>
}: {
    badges: IListOption[];
    onRemove: (month: IListOption) => void;
    color?:
        | 'brand'
        | 'important'
        | 'informative'
        | 'danger'
        | 'severe'
        | 'success'
        | 'warning';
    icon?: React.ReactNode;
}) => {
    const styles = useStyles();
    const [hide, setHide] = React.useState(true);
    const overflow = badges.length > 3;

    return (
        <>
            <div>
                {badges.map((badge, index) => (
                    <span className={hide && index > 2 ? styles.hide : ''}>
                        <Tooltip content={`Remove ${badge.label}`} relationship="label">
                        <Badge
                            appearance="filled"
                            color={color}
                            onClick={() => onRemove(badge)}
                            icon={<>{icon}</>}
                            className={styles.button}
                        >
                            {badge.label}
                        </Badge>
                        </Tooltip>{" "}
                    </span>
                ))}
                <span className={styles.button}>
                    <Badge
                        className={overflow ? '' : styles.hide}
                        appearance="ghost"
                        icon={hide ? <AddCircleIcon /> : <MoreCircleIcon />}
                        size="medium"
                        onClick={() => setHide(!hide)}
                    >
                        {hide ? `${badges.length - 3} more` : 'Show Less'}
                    </Badge>
                </span>
            </div>
        </>
    );
};
export default BadgesList;
