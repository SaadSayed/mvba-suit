import {
    Card,
    Text,
    CardHeader,
    makeStyles,
    shorthands,
    tokens,
    Caption1,
    Button,
    Checkbox,
    CheckboxProps,
    GriffelStyle,
    Badge
} from '@fluentui/react-components';
import { OpenIcon } from '../icons';
import { Link, useNavigate } from "react-router-dom";
import Debug from 'debug';
import React from 'react';
import { cardPanelStyles } from '../CasePanel/CardPanel';
import ContextButton from '../ContextMenu/ContextButton';
import PageLink from '../layout/SideNav/Menu/PageLink';
const log = Debug('components:ViewCard');

interface ViewCardProps {
    title: string;
    image?: React.ReactElement;
    description?: string;
    children: React.ReactNode;
    isForm?: boolean;
    route?: string;
    onSelectionChange?: () => void;
    actionList?: React.ReactNode;
    isSelected?: boolean;
    cardStyles?: string;
    style?: React.CSSProperties;
}

export const cardTextStyles = makeStyles({
    caption: {
        color: tokens.colorNeutralForeground3
    },
    text: {
        ...shorthands.margin(0)
    },
    button: {
        cursor: 'pointer'
    },
    link: {
        cursor: 'pointer',
        ...shorthands.textDecoration('none'),
        color: tokens.colorBrandForeground1,
        overflowWrap: 'break-word'
    }
});
const useActionStyles = makeStyles({
    action: {
        display: 'flex',
        flexDirection: 'row'
    },
    header: {
        verticalAlign: 'top'
    }
});

const ViewCard: React.FC<ViewCardProps> = ({
    title,
    description,
    image,
    children,
    isForm,
    route,
    onSelectionChange,
    actionList,
    isSelected,
    style = {}
}) => {
    const cardStyles = cardPanelStyles();
    const styles = cardTextStyles();
    const actionStyles = useActionStyles();

    const Title = () => {
        if (route) {
            return (
                <>
                    <PageLink to={route}>
                        <Text weight="semibold">{title}</Text>
                    </PageLink>
                </>
            );
        }
        return <Text weight="semibold">{title}</Text>;
    };

    const handleSelection = () => {
        if (onSelectionChange) {
            onSelectionChange();
        }
    };

    const formattedDescription =
        description && description.length > 50
            ? `${description.substring(0, 50)}...`
            : description;
    return (
        <Card
            className={isForm ? cardStyles.card : ''}
            style={style}
            selected={isSelected}
            onSelectionChange={onSelectionChange ? handleSelection : undefined}
            floatingAction={
                <>
                    {actionList && (
                        <ContextButton
                            menuList={actionList}
                            orientation="vertical"
                        />
                    )}

                    {onSelectionChange && (
                        <Checkbox
                            checked={isSelected}
                            onChange={handleSelection}
                            label=""
                        />
                    )}
                </>
            }
        >
            <CardHeader
                className={actionStyles.header}
                header={<Title />}
                image={image ? image : undefined}
                description={
                    description ? (
                        <Caption1 className={styles.caption}>
                            {formattedDescription}
                        </Caption1>
                    ) : undefined
                }
                action={
                    <div className={actionStyles.action}>
                        {/** We need header spacers here to keep the title from colliding with the floating actions above */}
                        {actionList && <div style={{ width: '20px' }} />}
                        {onSelectionChange && <div style={{ width: '20px' }} />}
                    </div>
                }
            ></CardHeader>
            {isForm && (
                <>
                    {children}
                    <div style={{ minWidth: '90vw' }} />
                </>
            )}
            {!isForm && <>
                    <Text className={styles.text}>
      {children}
                    </Text>
      </>}
        </Card>
    );
};
export default ViewCard;
