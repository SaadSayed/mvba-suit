import List from './List';
import { useParams } from 'react-router-dom';
import { useEffect } from 'react';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';

const FileList = () => {
    const { id } = useParams<{ id: string }>();
    const { fileStore } = useMailoutStore();

    // Load files when the component mounts or id changes
    useEffect(() => {
        const fetchFiles = async () => {
            if (id) {
                await fileStore.loadFiles(id);
            }
        };
        fetchFiles();
    }, [id]);

    return (
        <>
            <List />
        </>
    );
};
export default FileList;
