import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { useEffect } from 'react';
import List from './List';

const FileList = () => {
    const { id } = useParams<{ id: string }>();
    const { fileStore } = useBankruptcyCaseStore();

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
