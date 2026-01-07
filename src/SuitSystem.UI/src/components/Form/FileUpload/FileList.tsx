import ListItem from './ListItem';

export interface IOwnProps {
    files?: File[];
    name: string;
}

const FileList = (props: IOwnProps) => {
    if (!props.files || props.files?.length === 0) {
      
        return <></>;
    }

    const listItems = props.files.map((file: File, index: number) => (
        <ListItem key={index} file={file} name={props.name} index={index} />
    ));

    return (
        <>
            <div>{listItems}</div>
        </>
    );
};
export default FileList;