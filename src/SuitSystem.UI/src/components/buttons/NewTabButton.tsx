import { makeStyles, tokens, Tooltip } from '@fluentui/react-components';
import { OpenIcon } from '../icons';
import { BASEURL } from '../../app/utilities/constants';

const styles = makeStyles({
    openIcon: {
        cursor: 'pointer',
        decoration: 'none',
        color: tokens.colorBrandForeground2,
    }
});

const NewTabButton = ({ route }: { route: string }) => {
    const URL = BASEURL();
    const linkStyles = styles();
    return (
        <Tooltip
            content="Open in new tab"
            relationship='label'
        >
            <a
                href={`${URL}UI${route}`}
                target="_blank"
                className={linkStyles.openIcon}
            >
                <OpenIcon fontSize={20} />
            </a>
        </Tooltip>
    );
};
export default NewTabButton;
