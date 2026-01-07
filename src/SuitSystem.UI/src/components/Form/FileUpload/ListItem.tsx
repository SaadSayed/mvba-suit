import { useFormContext } from 'react-hook-form';
import FileDisplay from "./FileDisplay";
import { DismissIcon } from '../../icons/DismissIcon';
import { makeStyles } from '@fluentui/react-components';

interface IOwnProps {
    file: File;
    name: string;
    index: number;
}

const useStyles = makeStyles({
    button: {
        cursor: 'pointer',
        position: 'relative',
        left: '20px',
        top: '20px'

    }
});

const ListItem = (props: IOwnProps) => {
    const { getValues, setValue } = useFormContext();
    const styles = useStyles();
    const handleRemove = () => {
        const filesArr = getValues(props.name);
        filesArr.splice(props.index, 1);
        setValue(props.name, filesArr);
        
    };
    const RemoveButton = () => {
        return (
            <>
                <span className={styles.button} onClick={handleRemove}>
                    <DismissIcon />
                </span>
            </>
        );
    };

    return (
        <>
            <FileDisplay file={props.file}>
                <RemoveButton />
            </FileDisplay> 
        </>
    );
};
export default ListItem;
