import { Toolbar, ToolbarButton, Tooltip } from '@fluentui/react-components';
import {
    DocumentQueueAddIcon,
    DownloadIcon
} from '../../../../components/icons';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import ToggleButton from '../../../../components/buttons/ToggleButton';
import { DocumentIcon } from '../../../../components/icons/DocumentIcon';
import { Route, useLocation, useNavigate } from "react-router-dom";
import { RoutePath } from '../../routes';

/** 
 * Decide if this needs to be here. 
 *                 <Tooltip content="Download CSV" relationship={'label'}>
                    <ToolbarButton
                        appearance="subtle"
                        onClick={
                            jurisdictionDefaultStore.downloadJurisdictionDefaultCSV
                        }
                        icon={<DownloadIcon />}
                    />
                </Tooltip>
 */

const ActionBar = () => {
    const { jurisdictionDefaultStore } = useMailoutStore();
    const location = useLocation();
    
    const disableGenerate =
        jurisdictionDefaultStore.jurisdictionDefaultSettings
            .jurisdictionLetterDefaultIds.length === 0;
    const isOnMassMailPage = location.pathname === RoutePath.MassActions;
    const showGenerateButton =
        jurisdictionDefaultStore.jurisdictionDefaultSettings.viewMassEdit ||
        isOnMassMailPage;

    const navigate = useNavigate();

    const handleGenerateSampleLetters = () => {
        navigate(RoutePath.GenerateSampleLetters);
    };

    const showToggle = location.pathname === RoutePath.JurisdictionDefaults;

    return (
        <>
            <Toolbar size="small">
                {showToggle && (
                    <>
                        <ToggleButton
                            checked={
                                jurisdictionDefaultStore
                                    .jurisdictionDefaultSettings.viewMassEdit
                            }
                            onClick={
                                jurisdictionDefaultStore.toggleViewMassEdit
                            }
                            type="toggle"
                            tooltip="Toggle Mass Action"
                        />
                    </>
                )}
            </Toolbar>
            {showGenerateButton && (
                <>
                    <Tooltip
                        content="Generate Sample Letters"
                        relationship={'label'}
                    >
                        <ToolbarButton
                            appearance="subtle"
                            onClick={handleGenerateSampleLetters}
                            icon={<DocumentQueueAddIcon />}
                            disabled={disableGenerate}
                        />
                    </Tooltip>
                </>
            )}
        </>
    );
};
export default ActionBar;
