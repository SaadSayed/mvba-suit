import {
    Menu,
    MenuButton,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger
} from '@fluentui/react-components';
import { useNavigate, useParams } from "react-router-dom";
import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../app/stores/bankruptcyCase/store';
import { useStore } from '../../../app/stores/store';
import { DocumentAddColor } from '@fluentui/react-icons';

const GenerateDocumentButton = () => {
    const { id } = useParams<{ id: string }>();
    const { layoutStore } = useStore();
    const { documentGenerationStore, caseDetailsStore } =
        useBankruptcyCaseStore();
    const navigate = useNavigate();

    const handleClaimsClick = () => {
        documentGenerationStore.resetDocumentGeneration();
        documentGenerationStore.setCategory('bankruptcyclaimsdocumenttype');
        navigate(`/bankruptcy/${id}/document-generation-step-1`);
    };

    const handleClentClick = () => {
        documentGenerationStore.resetDocumentGeneration();
        documentGenerationStore.setCategory(
            'bankruptcyclientlettersdocumenttype'
        );
        navigate(`/bankruptcy/${id}/document-generation-step-1`);
    };

    const handleObjectionsClick = () => {
        documentGenerationStore.resetDocumentGeneration();
        documentGenerationStore.setCategory(
            'bankruptcyobjectionsandmotionsdocumenttype'
        );
        navigate(`/bankruptcy/${id}/document-generation-step-1`);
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
            ? 'Document'
            : '';
    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <MenuButton icon={<DocumentAddColor />}
                        size={layoutStore.fontSize}
                    >
                        {text}
                    </MenuButton>
                </MenuTrigger>

                <MenuPopover>
                    <MenuList>
                        <MenuItem
                            onClick={handleClaimsClick}
                            disabled={documentGenerationStore.loading}
                        >
                            Claims
                        </MenuItem>

                        <MenuItem
                            onClick={handleClentClick}
                            disabled={documentGenerationStore.loading}
                        >
                            Client Letters
                        </MenuItem>

                        <MenuItem
                            onClick={handleObjectionsClick}
                            disabled={documentGenerationStore.loading}
                        >
                            Objections and Motions
                        </MenuItem>
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default observer(GenerateDocumentButton);
