import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { FormPage } from '../../../../components/FormPage';
import { useParams } from "react-router-dom";
import {
    IBankruptcyCaseHistory,
    IBankruptcyCaseHistoryFormData
} from '../interface';
import { CommentForm } from './Form';
import { bankruptcyCaseHistoryValidation } from './validation';
import { observer } from 'mobx-react-lite';
import Form from '../../../../components/Form';
import { formatDate } from '../../../../app/utilities/date/formatDate';

const Edit = () => {
    const { bankruptcyCaseHistoryStore } = useBankruptcyCaseStore();
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    bankruptcyCaseHistoryStore.setView(false);

    const handleGetComment = async (itemId: string) => {
        if (id) {
            return await bankruptcyCaseHistoryStore.getComment(id, itemId);
        }
    };

    const createFormDefaults = (
        history: IBankruptcyCaseHistory
    ): IBankruptcyCaseHistoryFormData => {
        return {
            Comment: history?.eventDescription ?? '',
            CreateDate: formatDate(history?.createDate),
            EventDate: formatDate(history?.eventDate),
            User: history?.user.label ?? ''
        };
    };

    const EditForm = () => {
        return (
            <>
                <CommentForm />
                {id2 ? (
                    <>
                        <Form.Span label="Create Date" name="CreateDate" />
                        <Form.Span label="Event Date" name="EventDate" />
                        <Form.Span label="User" name="User" />
                    </>
                ) : (
                    <></>
                )}
            </>
        );
    };

    return (<>
        <FormPage<IBankruptcyCaseHistory, IBankruptcyCaseHistoryFormData>
            itemName="comment"
            data={{
                getItem: handleGetComment,
                create: bankruptcyCaseHistoryStore.createComment,
                update: bankruptcyCaseHistoryStore.updateComment,
                delete: bankruptcyCaseHistoryStore.deleteComment
            }}
            form={{
                main: <EditForm />,
                defaults: createFormDefaults,
                validation: bankruptcyCaseHistoryValidation
            }}
            view={{
                isView: bankruptcyCaseHistoryStore.isView,
                toggleView: bankruptcyCaseHistoryStore.toggleView,
                setView: bankruptcyCaseHistoryStore.setView,
                canEdit: bankruptcyCaseHistoryStore.data.canEdit
            }}
            routing={{
                broadcastChannel: bankruptcyCaseHistoryStore.broadcastChannel,
                onDeleteRoute: `/bankruptcy/${id}/history`,
                onCreateRoute: `/bankruptcy/${id}/history`,
                onUpdateRoute: `/bankruptcy/${id}/history`,
                useSecondId: true,
                setListId: bankruptcyCaseHistoryStore.setListId
            }}
        />
    </>);
};
export default observer(Edit);
