import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import ContextButton from '../../../../../components/ContextMenu/ContextButton';
import { DeleteButton } from '../../../../../components/Toolbar/Components/DeleteButton';
import { IJurisdictionLetterListItem } from '../interfaces';

interface ActionMenuProps {
    letter: IJurisdictionLetterListItem;
}

const ActionMenu = (props: ActionMenuProps) => {
    const { jurisdictionDefaultStore, jurisdictionLetterStore } =
        useMailoutStore();

    return (
        <>
            <ContextButton
                menuList={
                    <DeleteButton
                        onClick={() =>
                            jurisdictionLetterStore.deleteLetter(
                                props.letter.id
                            )
                        }
                        type="menu"
                        subtitle={`Are you sure you want to delete ${props.letter.letterTemplateName}?`}
                    />
                }
            />
        </>
    );
};
export default ActionMenu;
