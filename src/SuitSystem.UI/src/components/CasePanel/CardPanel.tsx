import {
    Card,
    CardFooter,
    CardHeader,
    CardPreview,
    Subtitle2,
    makeStyles,
    mergeClasses,
    shorthands,
    tokens
} from '@fluentui/react-components';
import { isWindows } from '../../app/stores/layoutStore';
import useGlobalFormContext from '../../hooks/useFormContext';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../app/stores/store';

interface CardProps {
    title: string;
    action?: Pick<
        React.DetailedHTMLProps<
            React.HTMLAttributes<HTMLDivElement>,
            HTMLDivElement
        >,
        'key'
    >;
    children?: React.ReactNode;
    footer?: React.ReactNode;
    id?: string;
    isEditForm?: boolean;
    isCommentPanel?: boolean;
}

export const cardPanelStyles = makeStyles({
    card: {
        marginLeft: '8px',
        marginTop: '8px',
        ...shorthands.padding('12px'),
        minHeight: '150px', // <-- Necessary to make sure the position call back doesn't happen repeatedly
        height: 'fit-content',
    },
    form: {
        backgroundColor: tokens.colorNeutralBackground2
    },
    preview: {
        ...shorthands.padding('5px', '15px')
    }
});

export const CardPanel = observer(({
    title,
    action,
    children,
    footer,
    id = `id-${Math.random() * 1000}`,
    isEditForm = false,
    isCommentPanel = false
}: CardProps) => {
    const styles = cardPanelStyles();
    const { layoutStore } = useStore();
    const { isView } = useGlobalFormContext();
    const className = (isEditForm && !isView) || isCommentPanel ? mergeClasses(styles.form, styles.card) : styles.card;
    return (
        <>
            <Card className={className} id={id}
                style={{
                    width: layoutStore.scrollPanelWidth
                }}
            >
                {title && (
                    <CardHeader
                        header={<Subtitle2>{title}</Subtitle2>}
                        action={action ?? <></>}
                    />
                )}
                <div className={styles.preview}>{children}</div>
                <CardFooter>{footer ?? <></>}</CardFooter>
            </Card>
        </>
    );
});
