import { observer } from 'mobx-react-lite';
import { MenuButton, ToolbarButton } from '@fluentui/react-components';
import { SettingsColor, SettingsRegular } from '@fluentui/react-icons';
import { CheckIcon } from '../../../icons';
import { SettingsRoutePath } from '../../../../pages/Settings/routes';
import { useNavigate } from "react-router-dom";

const Check = () => <CheckIcon />;

const SettingsMenu = () => {
    const navigate = useNavigate();

    const handleClick = () => {
        navigate(SettingsRoutePath.Accessibility);
    };

    return (
       
            <ToolbarButton
                id="menuimpactSettings"
                appearance="subtle"
                icon={<SettingsColor />}
                onClick={handleClick}
            ></ToolbarButton>
      
    );
};

export default observer(SettingsMenu);
