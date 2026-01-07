import { TableRowId } from '@fluentui/react-components';
import Form from '../../../../../components/Form';
import { CommonToolbarButton } from '../../../../../components/Toolbar/Components/CommonToolbarButton';
import Dialog from '../../../../../components/Dialog';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import { mergeValidationSchema } from './validation';
import { IMergeTractsFormData } from './interfaces';
import MergeForm from './MergeForm';
import MergeAction from './MergeAction';
import { observer } from 'mobx-react-lite/dist';
import { useEffect, useState } from 'react';
import { IListOption } from '../../../../../app/interfaces/IListOption';
import { MergeIcon } from '../../../../../components/icons';

export interface IMergeProps {
    selections: TableRowId[];
}

const Merge = ({ selections }: IMergeProps) => {
    const { tractStore } = useBankruptcyCaseStore();
    const [ defaultValues, setDefaultValues ] = useState<IMergeTractsFormData | undefined>(undefined);
    const [ list, setList ] = useState<IListOption[]>([]);
    useEffect(() => {
        if (selections.length === 1) {
            const propertyDescription = tractStore.mergeOptionsList(selections as string[])[0]?.label;
            setDefaultValues({
                PropertyDescription: propertyDescription || ''
            });
             setList(tractStore.mergeOptionsList(selections as string[]))
        } else {
            setDefaultValues({
                PropertyDescription: ''
            });
          setList(tractStore.mergeOptionsList(selections as string[]))
        }
    }, [selections]);


    return (
        <>
            <Form.Context<IMergeTractsFormData>
                validation={mergeValidationSchema}
                defaultValues={defaultValues}
                broadcastChannel={tractStore.broadcastChannel}
                isModal
            >
                <Dialog
                    button={
                        <CommonToolbarButton
                            tooltip="Merge tracts"
                            disabled={selections.length < 2}
                            isLoading={tractStore.isSplittingOrMerging}
                            icon={<MergeIcon />}
                        />
                    }
                    title={'Newly merged tract fields'}
                    content={<MergeForm list={list} />}
                    actions={<MergeAction tractIds={selections as string[]} />}
                    isLoading={tractStore.isSplittingOrMerging}
                />
            </Form.Context>
        </>
    );
};
export default observer(Merge);
