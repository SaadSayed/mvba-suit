export enum PartyType {
    Individual = 'individual',
    Business = 'business',
    Client = 'client'
}

export const PARTY_TYPE = [
    {
        label: 'Individual',
        value: PartyType.Individual
    },
    {
        label: 'Business',
        value: PartyType.Business
    }
];

export const PARTY_TYPE_W_CLIENT = [
    {
        label: 'Individual',
        value: PartyType.Individual
    },
    {
        label: 'Business',
        value: PartyType.Business
    },
    {
        label: 'Client',
        value: PartyType.Client
    }
];
