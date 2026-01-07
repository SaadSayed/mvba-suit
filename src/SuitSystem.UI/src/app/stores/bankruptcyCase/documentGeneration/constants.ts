export const DOC_CATEGORY_LIST = [
    {
        value: 'bankruptcyclaimsdocumenttype',
        label: 'Claims'
    },
    {
        value: 'bankruptcyclientlettersdocumenttype',
        label: 'Client Letters'
    },
    {
        value: 'bankruptcyobjectionsandmotionsdocumenttype',
        label: 'Objections And Motions'
    }
];

export const DOC_TYPE_LIST = [
    {
        name: 'Notice of Appearance',
        id: 'noticeofappearance',
        categoryId: 'bankruptcyclaimsdocumenttype',
        displayOrder: 1
    },
    {
        name: 'Administrative Expense Claim',
        id: 'adminexpenseclaim',
        categoryId: 'bankruptcyclaimsdocumenttype',
        displayOrder: 2
    },
    {
        name: 'Proof of Claim',
        id: 'proofofclaim',
        categoryId: 'bankruptcyclaimsdocumenttype',
        displayOrder: 2
    },
    {
        name: 'Drop Balance Letter',
        id: 'dropbalanceletter',
        categoryId: 'bankruptcyclientlettersdocumenttype',
        displayOrder: 1
    },
    {
        name: 'Notice of Bankruptcy Filing',
        id: 'noticeofbankruptcyfiling',
        categoryId: 'bankruptcyclientlettersdocumenttype',
        displayOrder: 1
    },
    {
        name: 'Drop Balance With Check Letter',
        id: 'dropbalancewithcheckletter',
        categoryId: 'bankruptcyclientlettersdocumenttype',
        displayOrder: 2
    },
    {
        name: 'Drop Tax Letter',
        id: 'droptaxletter',
        categoryId: 'bankruptcyclientlettersdocumenttype',
        displayOrder: 3
    },
    {
        name: 'Objection to Plan Chapter 11',
        id: 'objectiontoplanchapter11',
        categoryId: 'bankruptcyobjectionsandmotionsdocumenttype',
        displayOrder: 1
    },
    {
        name: 'Objection to Plan Chapter 12 and 13',
        id: 'objectiontoplanchapter12and13',
        categoryId: 'bankruptcyobjectionsandmotionsdocumenttype',
        displayOrder: 2
    },
    {
        name: 'Response to Objection to Claim',
        id: 'responsetoobjectiontoclaim',
        categoryId: 'bankruptcyobjectionsandmotionsdocumenttype',
        displayOrder: 3
    },
    {
        name: 'Objection to Use of Cash Collateral',
        id: 'objectiontouseofcashcollateral',
        categoryId: 'bankruptcyobjectionsandmotionsdocumenttype',
        displayOrder: 4
    }
];
