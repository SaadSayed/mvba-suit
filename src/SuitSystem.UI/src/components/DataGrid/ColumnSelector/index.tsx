import {
    Button,
    Drawer,
    DrawerBody,
    DrawerHeader,
    DrawerHeaderTitle,
    ToolbarButton,
    Tooltip,
} from '@fluentui/react-components';

import { useEffect, useState } from 'react';
import { ContentSettingsIcon } from '../../icons';
import { CloseIcon } from '../../icons/CloseIcon';
import { createSpaceBeforeCapitalLetter } from '../../../app/utilities/strings/createSpaceBeforeCapitalLetter';
import Form from '../../Form';
import * as yup from 'yup';
import { useWhatChanged } from '@simbathesailor/use-what-changed';
import { ICustomColumnConfig } from '../types';
import { createColumnFormDefaults } from './createColumnFormDefaults';

interface IOwnProps<Type> {
    defaultColumnIds: string[];
    columnIds: string[];
    handleColumnChange: (values: Record<string, boolean>) => void;
    columnConfig: ICustomColumnConfig

}
const ColumnSelector = <Type,>({ columnIds, handleColumnChange, defaultColumnIds, columnConfig }: IOwnProps<Type>) => {
    const [isOpen, setIsOpen] = useState(false);
    const [formDefaults, setFormDefaults] = useState<Record<string, boolean> >({});

    const deps = [columnIds, defaultColumnIds]
    useWhatChanged(deps);
    useEffect(() => {
     
        const defaults = createColumnFormDefaults(
            defaultColumnIds,
            columnIds
        );
        setFormDefaults(defaults);
    }, deps);

    const validationSchema = yup.object(
       formDefaults ? Object.keys(formDefaults).reduce((acc, key) => {
           acc[key] = yup.boolean();
           return acc;
       }, {} as Record<string, yup.BooleanSchema>) : {}
    );

    const onSubmit = (values: Record<string, boolean>) => {
        // Ensure we submit a complete map for all columns.
        // Merge current defaults with submitted values so untouched fields retain their state.
        const keys = Object.keys(formDefaults);
        const finalValues = keys.reduce<Record<string, boolean>>((acc, key) => {
            acc[key] = values[key] ?? formDefaults[key];
            return acc;
        }, {});
        handleColumnChange(finalValues);
        setIsOpen(false);
    };

    return (
        <>
            <Drawer open={isOpen} position="end" size={'medium'}>
                <DrawerHeader>
                    <DrawerHeaderTitle
                        action={
                            <Button
                                appearance="subtle"
                                icon={<CloseIcon />}
                                onClick={() => setIsOpen(false)}
                            />
                        }
                    >
                        Choose Columns
                    </DrawerHeaderTitle>
                </DrawerHeader>
                <DrawerBody>
                    <Form.Context
                        defaultValues={formDefaults}
                        validation={validationSchema}
                    >
                        <Form.InputContainer>
                            {formDefaults && Object.keys(formDefaults).map((column) => (
                                <Form.Checkbox
                                    key={column}
                                    name={column}
                                    label={createSpaceBeforeCapitalLetter(
                                        column as string
                                    )}
                                    forceHorizontal
                                    isDisabled={
                                        column === 'customColumn' ||
                                        (columnConfig &&
                                            columnConfig.disableIds.some(
                                                (id) =>
                                                    id.toLowerCase() ===
                                                    String(column).toLowerCase()
                                            ))
                                    }
                                />
                            ))}
                        </Form.InputContainer>
                        <Form.ButtonContainer>
                            <Form.SaveButton onSubmit={onSubmit}
                                text="Apply"
                            />
                                
                            
                        </Form.ButtonContainer>
                    </Form.Context>
                </DrawerBody>
            </Drawer>
            <Tooltip content="Choose Columns" relationship="label">
                <ToolbarButton
                    icon={<ContentSettingsIcon />}
                    onClick={() => setIsOpen(true)}
                ></ToolbarButton>
            </Tooltip>
        </>
    );
};
export default ColumnSelector;
