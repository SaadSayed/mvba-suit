import {
    Menu,
    MenuButton,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger
} from '@fluentui/react-components';
import { useNavigate, useParams } from "react-router-dom";
import { useStore } from '../../../app/stores/store';
import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../app/stores/bankruptcyCase/store';
import {
    AttachIcon,
    BuildingHomeIcon,
    GavelIcon,
    PeopleListIcon,
    RealEstateIcon
} from '../../../components/icons';
import NewTractMenuList from '../Tract/List/NewTractsButton/NewTractMenuList';
import { AddCircleColor } from '@fluentui/react-icons';

const AddNewButton = () => {
    const { id } = useParams<{ id: string }>();
    const { caseDetailsStore } = useBankruptcyCaseStore();
    const { layoutStore } = useStore();
    const navigate = useNavigate();
    const handleClick = (to: string) => {
        navigate(`/bankruptcy/${id}/${to}`);
    };

    if (!caseDetailsStore.data.canEdit) {
        return <></>;
    }
    const text =
        layoutStore.fontSize === 'small' ||
        (layoutStore.windowDimensions.width >= 1280 &&
            layoutStore.fontSize === 'medium') ||
        (layoutStore.windowDimensions.width >= 1600 &&
            layoutStore.fontSize === 'large')
            ? 'Add'
            : '';
    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <MenuButton
                        icon={<AddCircleColor />}
                        size={layoutStore.fontSize}
                    >
                        {text}
                    </MenuButton>
                </MenuTrigger>

                <MenuPopover>
                    <MenuList>
                        <MenuItem
                            icon={<BuildingHomeIcon />}
                            onClick={() => handleClick('participants/new')}
                        >
                            Participant
                        </MenuItem>
                        <MenuItem
                            icon={<BuildingHomeIcon />}
                            onClick={() => handleClick('claimants/new')}
                        >
                            Claimant
                        </MenuItem>

                        <Menu>
                            <MenuTrigger disableButtonEnhancement>
                                <MenuItem icon={<RealEstateIcon />}>
                                    Tract
                                </MenuItem>
                            </MenuTrigger>

                            <MenuPopover>
                                <MenuList>
                                    <NewTractMenuList />
                                </MenuList>
                            </MenuPopover>
                        </Menu>

                        <MenuItem
                            icon={<PeopleListIcon />}
                            onClick={() => handleClick('attorneys/new')}
                        >
                            Attorney
                        </MenuItem>
                        <MenuItem
                            icon={<AttachIcon />}
                            onClick={() => handleClick('files/new')}
                        >
                            File
                        </MenuItem>
                        <MenuItem
                            icon={<GavelIcon />}
                            onClick={() => handleClick('linked-suits/search')}
                        >
                            Linked Suit
                        </MenuItem>
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default observer(AddNewButton);
