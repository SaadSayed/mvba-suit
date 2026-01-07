import type { StoryObj } from '@storybook/react-vite';
import React, { useEffect } from 'react';
import { PropertyAccounts } from '../Edit/forms/PropertyAccounts';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { BankruptcyTractRoutes } from '../routes';
import { useStore } from '../../../../app/stores/store';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import Form from '../../../../components/Form';
import { bankruptcyTractValidationSchema } from '../Edit/validation';
import { useParams } from "react-router-dom";
import { IBankruptcyTractFormData } from '../interfaces';
import { createTactFormDefaults } from '../Edit/createFormDefaults';

const Template = (args: { isView: boolean }) => {
    const { userStore } = useStore();
    const [data, setData] = React.useState<
        IBankruptcyTractFormData | undefined
    >(undefined);
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const { tractStore, propertyAccountStore } = useBankruptcyCaseStore();

    useEffect(() => {
        const fetchTract = async () => {
            if (id2) {
                const response = await tractStore.getTract(id2);
                   propertyAccountStore.loadAccounts(id2);
                if (response) {
                    const d = createTactFormDefaults(response);
                    setData(d);
                }
            }
        };
        fetchTract();
    }, [id2]);

    userStore.mockPermissions({
        canChangeLookupData: true,
        isAdmin: true,
        canChangeBankruptcies: true
    });
    tractStore.setView(args.isView);
    return (
        <Form.Context
            defaultValues={data}
            validation={bankruptcyTractValidationSchema}
            isView={args.isView}
        >
            <Form.InputContainer>
                <PropertyAccounts />
            </Form.InputContainer>
        </Form.Context>
    );
};

const meta = {
    title: 'Pages/Bankruptcy/Tracts/Panels/PropertyAccounts',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const View: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
               pathParams: { id: '145701560', id2: '145795660' }
            },
            routing: { path: BankruptcyTractRoutes.View }
        })
    },
    args: {
        isView: true
    },
    decorators: [
        (Story: any) => {
            return <Story />;
        }
    ]
};
export const Edit: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
               pathParams: { id: '145701560', id2: '145795660' }
            },
            routing: { path: BankruptcyTractRoutes.View }
        })
    },
    args: {
        isView: false
    },
    decorators: [
        (Story: any) => {
            return <Story />;
        }
    ]
};
