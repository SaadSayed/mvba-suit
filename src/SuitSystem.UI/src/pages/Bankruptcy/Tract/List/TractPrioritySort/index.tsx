import {
    Menu,
    MenuButton,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger,
    Tooltip
} from '@fluentui/react-components';
import {
    ArrowSortDownLinesIcon,
    ArrowSortIcon,
    ArrowSortUpLinesIcon
} from '../../../../../components/icons';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';

const TractPrioritySort = () => {
    const { tractStore } = useBankruptcyCaseStore();
    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <Tooltip content="Tract Priority Sort" relationship="label">
                        <MenuButton
                            icon={<ArrowSortIcon />}
                            appearance="subtle"
                        />
                    </Tooltip>
                </MenuTrigger>
                <MenuPopover>
                    <MenuList>
                        <MenuItem
                            onClick={tractStore.setAccountNumberAscending}
                            icon={<ArrowSortUpLinesIcon />}
                        >
                            Account Number Ascending
                        </MenuItem>
                        <MenuItem
                            onClick={tractStore.setAccountNumberDescending}
                            icon={<ArrowSortDownLinesIcon />}
                        >
                            Account Number Descending
                        </MenuItem>
                        <MenuItem
                            onClick={tractStore.setAssessedNameAscending}
                            icon={<ArrowSortUpLinesIcon />}
                        >
                            Assessed Name Ascending
                        </MenuItem>
                        <MenuItem
                            onClick={tractStore.setAssessedNameDescending}
                            icon={<ArrowSortDownLinesIcon />}
                        >
                            Assessed Name Descending
                        </MenuItem>
                        <MenuItem
                            onClick={tractStore.setTotalDueAscending}
                            icon={<ArrowSortUpLinesIcon />}
                        >
                            Total Due Ascending
                        </MenuItem>
                        <MenuItem
                            onClick={tractStore.setTotalDueDescending}
                            icon={<ArrowSortDownLinesIcon />}
                        >
                            Total Due Descending
                        </MenuItem>
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default TractPrioritySort;
