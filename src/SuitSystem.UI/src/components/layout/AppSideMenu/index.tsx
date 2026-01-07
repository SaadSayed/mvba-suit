import { tokens, makeStyles, Subtitle2 } from '@fluentui/react-components';
import { useLocation, useNavigate } from 'react-router-dom';
import { useStore } from '../../../app/stores/store';
import {
    BookOpenGlobeFilled,
    BookOpenGlobeRegular,
    BookPulseFilled,
    BookPulseRegular,
    DatabaseMultipleFilled,
    DatabaseMultipleRegular,
    GavelFilled,
    GavelRegular,
    MailMultipleFilled,
    MailMultipleRegular
} from '@fluentui/react-icons';
import { BuildingBankFilled, BuildingBankRegular } from '@fluentui/react-icons';

export const APP_SIDE_MENU_WIDTH = '80px';

const useStyles = makeStyles({
    drawer: {
        width: APP_SIDE_MENU_WIDTH,
        backgroundColor: tokens.colorNeutralBackground3,
        height: '100vh',
        position: 'fixed',
        top: '45px',
        left: 0,
        borderRight: `1px solid ${tokens.colorNeutralStroke2}`,
        display: 'flex',
        flexDirection: 'column'
    },
    list: {
        display: 'flex',
        flexDirection: 'column',
        margin: 0,
        padding: '10px 0 0 0',
        listStyle: 'none',
        gap: tokens.spacingVerticalXXL
    },
    itemButton: {
        position: 'relative',
        width: '100%',
        height: '50px',
        display: 'flex',
        flexDirection: 'column',
        justifyContent: 'center',
        alignItems: 'center',
        gap: tokens.spacingHorizontalXS,
        background: 'transparent',
        border: 'none',
        padding: 0,
        cursor: 'pointer',
        boxSizing: 'border-box',
        fontWeight: 400,

        // base: no indicator visible
        boxShadow: 'inset 0 0 0 0 transparent',
        transition: 'box-shadow 120ms ease',

        // subtle grey indicator on hover when NOT selected
        '&:not([aria-selected="true"]):hover': {
            boxShadow: `inset 4px 0 0  ${tokens.colorNeutralStroke1}`
        },

        // selected state: solid brand indicator
        '&[aria-selected="true"]': {
            boxShadow: `inset 4px 0 0 ${tokens.colorBrandForeground1}`
        },

        // keyboard focus ring
        '&:focus-visible': {
            outline: `2px solid ${tokens.colorStrokeFocus2}`,
            outlineOffset: '2px'
        }
    },
    label: {
        color: tokens.colorNeutralForeground4,
        fontSize: '10px',
        lineHeight: 1,
        margin: 0,
        padding: 0
    },
    labelSelected: { color: tokens.colorBrandForeground1 },
    iconSelected: { color: tokens.colorBrandForeground1 }
});

type NavItem = {
    to: string;
    text: string;
    icon: JSX.Element;
    iconSelected?: JSX.Element;
    adminOnly?: boolean;
};

const items: NavItem[] = [
    {
        to: '/accounts',
        text: 'Accounts',
        icon: <DatabaseMultipleRegular style={{color: tokens.colorNeutralForeground3}} fontSize="24" />,
        iconSelected: <DatabaseMultipleFilled fontSize="24" />
    },
    {
        to: '/mailouts',
        text: 'Mailouts',
        icon: <MailMultipleRegular fontSize="24" style={{color: tokens.colorNeutralForeground3}} />,
        iconSelected: <MailMultipleFilled fontSize="24" />,
        adminOnly: true
    },
    {
        to: '/suits',
        text: 'Suits',
        icon: <GavelRegular fontSize="24" style={{color: tokens.colorNeutralForeground3}} />,
        iconSelected: <GavelFilled fontSize="24" />
    },
    {
        to: '/bankruptcy',
        text: 'Bankruptcy',
        icon: <BuildingBankRegular fontSize="24" style={{color: tokens.colorNeutralForeground3}} />,
        iconSelected: <BuildingBankFilled fontSize="24" />
    },
    {
        to: '/reports',
        text: 'Reports',
        icon: <BookPulseRegular fontSize="24" style={{color: tokens.colorNeutralForeground3}} />,
        iconSelected: <BookPulseFilled fontSize="24" />
    },
    {
        to: '/reference',
        text: 'Reference',
        icon: <BookOpenGlobeRegular fontSize="24" style={{color: tokens.colorNeutralForeground3}} />,
        iconSelected: <BookOpenGlobeFilled fontSize="24" />
    }
];

const AppSideMenu = () => {
    const { userStore } = useStore();
    const isAdmin = userStore.effectivePermissions.isAdmin;
    const navigate = useNavigate();
    const { pathname } = useLocation();
    const styles = useStyles();

    return (
        <div className={styles.drawer}>
            <ul role="tablist" className={styles.list}>
                {items
                    .filter((i) => !i.adminOnly || isAdmin)
                    .map((i) => {
                        const selected = pathname.startsWith(i.to);
                        return (
                            <li key={i.to}>
                                <button
                                    role="tab"
                                    aria-selected={selected}
                                    className={styles.itemButton}
                                    onClick={() => navigate(i.to)}
                                >
                                    <div
                                        className={
                                            selected ? styles.iconSelected : ''
                                        }
                                    >
                                        {selected ? i.iconSelected : i.icon}
                                    </div>
                                    <Subtitle2
                                        className={`${styles.label} ${selected ? styles.labelSelected : ''}`}
                                    >
                                        {i.text}
                                    </Subtitle2>
                                </button>
                            </li>
                        );
                    })}
            </ul>
        </div>
    );
};

export default AppSideMenu;
