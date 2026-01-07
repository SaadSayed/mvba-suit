import {
    Caption1,
    Input,
    Menu,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger,
    makeStyles,
    shorthands,
    tokens
} from '@fluentui/react-components';
import {
    ArrowSortFilled,
    ArrowSortRegular,
    bundleIcon
} from '@fluentui/react-icons';
import { useState } from 'react';
import { KeyboardKey } from '../../app/utilities/keyPress/keyboardKey';

const useStyles = makeStyles({
    sort: {
        ...shorthands.padding('8px')
    },
    caption: {
        paddingTop: '8px'
    }
});

export const PrioritySort = ({
    sortNumber,
    setOpen,
    setSortOrder
}: {
    sortNumber: number;
    setOpen: (open: boolean) => void;
    setSortOrder: (fromIndex: number, toIndex: number) => Promise<void>;
}) => {
    const [inputValue, setInputValue] = useState('');
    const styles = useStyles();
    const SortIcon = bundleIcon(ArrowSortFilled, ArrowSortRegular);

    const handleSubmit = () => {
        setSortOrder(sortNumber - 1, parseFloat(inputValue) - 1);
        setInputValue('');
        setOpen(false);
    };
    return (
        <Menu>
            <MenuTrigger disableButtonEnhancement>
                <MenuItem icon={<SortIcon />}>Priority Sort</MenuItem>
            </MenuTrigger>

            <MenuPopover>
                <MenuList className={styles.sort}>
                    <Input
                        placeholder="Set sort number"
                        value={inputValue}
                        onChange={(e) => setInputValue(e.target.value)}
                        onKeyDown={(e) => {
                            if (e.key === KeyboardKey.enter) {
                                handleSubmit();
                                setInputValue('');
                                setOpen(false);
                            }
                        }}
                    />
                    <Caption1 className={styles.caption}>
                        Priority sort numbers determine where an item should
                        rank in a list. Lower numbers appear higher in the list.
                    </Caption1>
                </MenuList>
            </MenuPopover>
        </Menu>
    );
};
