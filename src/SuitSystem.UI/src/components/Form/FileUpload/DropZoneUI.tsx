import FileList from './FileList';
import { Button, makeStyles, tokens, shorthands } from '@fluentui/react-components';
import { DropzoneInputProps, DropzoneRootProps } from 'react-dropzone';

export interface IDropZoneUIProps {
    getRootProps: <T extends DropzoneRootProps>(props?: T | undefined) => T;
    getInputProps: <T extends DropzoneInputProps>(props?: T | undefined) => T;
    name: string;
    onBlur: () => void;
    values: File[];
}
const useStyels = makeStyles({
    container: {

    },
    fileDrop: {
        backgroundColor: tokens.colorNeutralBackground2,
        ...shorthands.padding("36px"),
        textAlign: 'center',
        ...shorthands.borderRadius(tokens.borderRadiusMedium),
        ...shorthands.borderStyle('solid'),
        ...shorthands.borderWidth('1px', '1px', '2px', '1px'),
        ...shorthands.borderColor(tokens.colorNeutralStroke1, tokens.colorNeutralStroke1, tokens.colorNeutralStroke2, tokens.colorNeutralStroke1),
        width: '450px',
        ':hover': {
            ...shorthands.borderColor(tokens.colorNeutralStroke1, tokens.colorNeutralStroke1, tokens.colorBrandBackground, tokens.colorNeutralStroke1),
        }

    }
});

const DropZoneUI = (props: IDropZoneUIProps) => {
    const styles = useStyels();
    return (
        <section>
            <div {...props.getRootProps({ className: 'dropzone' })}>
                <input
                    {...props.getInputProps()}
                    id={props.name}
                    name={props.name}
                    onBlur={props.onBlur}
                    data-testid="dropzone-input"
                />
                <div className={styles.fileDrop}>
                    Drag and drop file here,
                    <div className="pad-top-3">or</div>
                    <div className="pad-top-3">
                        <Button >
                            click to browse files
                        </Button>
                    </div>
                </div>
            </div>
            <FileList files={props.values} name={props.name} />
        </section>
    );
};
export default DropZoneUI;
