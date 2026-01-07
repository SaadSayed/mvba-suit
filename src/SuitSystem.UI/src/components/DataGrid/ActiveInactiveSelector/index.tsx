import {
    makeStyles,
    Menu,
    MenuButton,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger,
    tokens,
    Tooltip,
} from '@fluentui/react-components';
import {
    CheckmarkSquareFilled,
    DismissSquareFilled,
    FilterFilled,
    SquareDovetailJointRegular,
    SquareDovetailJointFilled,
} from '@fluentui/react-icons';
import { CheckmarkSquareIcon } from '../../icons/CheckmarkSquareIcon';
import { DismissSquareIcon } from '../../icons/DismissSquareIcon copy';

const useStyles = makeStyles({
    active: {
        color: tokens.colorPaletteLightGreenBorder2,
        ':hover': {
            color: tokens.colorPaletteLightGreenBorder2
        }
    },

    inactive: {
        color: tokens.colorPaletteRedBorder2,
        ':hover': {
            color: tokens.colorPaletteRedBorder2
        }
    },
    isNotActive: {
        color: tokens.colorNeutralForegroundDisabled,
        ':hover': {
            color: tokens.colorNeutralForegroundDisabled
        }
    }
});

interface IUserGridView {
    listType: 'active' | 'inactive' | 'both';
    toggleList: (type: 'active' | 'inactive' | 'both') => void;
    activeText?: string;
    inactiveText?: string;
    isDisabled?: boolean;
}

const ActiveInactiveSelector = (props: IUserGridView) => {
    const styles = useStyles();
    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <Tooltip content={props.listType === 'active' && props.isDisabled ? "There are no inactive tracts" : "Filter Active | Inactive"} relationship="label">
                        <MenuButton
                            icon={<FilterFilled
                                className={props.listType === 'active' && props.isDisabled ? undefined : props.listType === 'active' ? styles.active : styles.inactive}
                            />}
                            appearance="subtle"
                            disabled={props.isDisabled}
                        />
                    </Tooltip>
                </MenuTrigger>
                <MenuPopover>
                    <MenuList>
                        <MenuItem
                            onClick={() => props.toggleList('active')}
                            disabled={props.listType === 'active'}
                            icon={
                                props.listType === 'active'? (
                                    <CheckmarkSquareFilled
                                        className={styles.active}
                                    />
                                ) : (
                                    <CheckmarkSquareIcon
                                        className={styles.isNotActive}
                                    />
                                )
                            }
                        >
                            Show only active tracts
                        </MenuItem>

                        <MenuItem
                            onClick={() => props.toggleList('inactive')}
                            disabled={props.listType === 'inactive'}
                            icon={
                                props.listType === 'inactive' ? (
                                    <DismissSquareFilled
                                        className={styles.inactive}
                                    />
                                ) : (
                                    <DismissSquareIcon
                                        className={styles.isNotActive}
                                    />
                                )
                            }
                        >
                            Show only inactive tracts
                        </MenuItem>
                        <MenuItem
                            onClick={() => props.toggleList('both')}
                            disabled={props.listType === 'both'}
                            icon={
                                props.listType === 'both' ? (
                                    <SquareDovetailJointRegular
                                        className={styles.inactive}
                                    />
                                ) : (
                                    <SquareDovetailJointFilled
                                        className={styles.isNotActive}
                                    />
                                )
                            }
                        >
                            Show both active and inactive tracts
                        </MenuItem>
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default ActiveInactiveSelector;
