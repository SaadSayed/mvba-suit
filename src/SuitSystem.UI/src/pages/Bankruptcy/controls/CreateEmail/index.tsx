import { MailColor } from '@fluentui/react-icons';
import {
    Menu,
    MenuButton,
    MenuList,
    MenuPopover,
    MenuTrigger
} from '@fluentui/react-components';
import { useStore } from '../../../../app/stores/store';
import { observer } from 'mobx-react-lite';
import TractAccount from './TractAccount';
import ProofOfClaim from './ProofOfClaim';

const CreateEmailButton = () => {
    const { layoutStore } = useStore();
    const text =
        layoutStore.fontSize === 'small' ||
        (layoutStore.windowDimensions.width >= 1280 &&
            layoutStore.fontSize === 'medium') ||
        (layoutStore.windowDimensions.width >= 1600 &&
            layoutStore.fontSize === 'large')
            ? 'Email'
            : '';
    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <MenuButton
                        icon={<MailColor />}
                        size={layoutStore.fontSize}
                    >
                        {text}
                    </MenuButton>
                </MenuTrigger>

                <MenuPopover>
                    <MenuList>
                        <TractAccount />
                        <ProofOfClaim />
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default observer(CreateEmailButton);
