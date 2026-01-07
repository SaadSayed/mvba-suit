import makeAutoObservable from 'mobx-store-inheritance';
import { DOC_CATEGORY_LIST, DOC_TYPE_LIST } from './constants';
import { generateDocumentSetup } from '../../../api/bankruptcy/case/generateDocumentSetup';
import { IListOption } from '../../../interfaces/IListOption';
import { IBankrtuptcyDocumentTypeFormData } from '../../../../pages/Bankruptcy/DocumentGeneration/SelectDocuments/interfaces';
import { findListOption } from '../../../utilities/listOption/findListOption';
import { IBankrtuptcyDocumentDetailsFormData } from '../../../../pages/Bankruptcy/DocumentGeneration/Details/interfaces';
import {
    IBankrtuptcyDocumentClaimantsFormData,
    IClaimantTract
} from '../../../../pages/Bankruptcy/DocumentGeneration/SelectClaimants/interfaces';
import { getClaimantTractsList } from '../../../api/bankruptcy/case/getClaimantTractsList';
import { generateDocuments } from '../../../api/bankruptcy/case/generateDocuments';
import { IDocumentGenerationResult } from '../../../../pages/Bankruptcy/DocumentGeneration/Results/interfaces';
import { toJS } from 'mobx';
import { BankruptcyRootStore } from '../store';

export default class DocumentGenerationStore {
    documentCategoryList = DOC_CATEGORY_LIST;
    documentTypeList = DOC_TYPE_LIST;
    loading = false;
    selectedCategory: string | undefined = undefined;
    selectedDocuments: string[] = [];
    selectedDocumentDetails: undefined | IBankrtuptcyDocumentDetailsFormData =
        undefined;
    caseId: string | undefined = undefined;
    resultsList: IDocumentGenerationResult[] = [];
    bankruptcyRootStore: BankruptcyRootStore;

    constructor(rootStore: BankruptcyRootStore) {
        makeAutoObservable(this);
        this.bankruptcyRootStore = rootStore;
        this.loadLists();
    }

    get categoryTitle() {
        const option = findListOption(
            this.selectedCategory,
            this.documentCategoryList
        );
        if (option) {
            return option.label;
        }
        return '';
    }

    getDocumentCategoryList() {
        return this.documentCategoryList;
    }

    getDocumentTypeList(): IListOption[] {
        if (this.selectedCategory === 'bankruptcyclaimsdocumenttype') {
            return this.getClaimDocumentList();
        } else if (
            this.selectedCategory === 'bankruptcyclientlettersdocumenttype'
        ) {
            return this.getClientLetterDocumentList();
        } else if (
            this.selectedCategory ===
            'bankruptcyobjectionsandmotionsdocumenttype'
        ) {
            return this.getObjectionAndMotionsDocumentList();
        }
        return this.documentTypeList.map((doc) => ({
            value: doc.id,
            label: doc.name
        }));
    }

    getDocumentLabel = (documentId: string): string => {
        const option = findListOption(documentId, this.getDocumentTypeList());
        if (option) {
            return option.label;
        }
        return '';
    };

    getClaimantTractsList = async (
        data: IBankrtuptcyDocumentClaimantsFormData
    ): Promise<IClaimantTract[]> => {
        try {
            const tracts = await getClaimantTractsList(data);
            return tracts;
        } catch (error) {
            console.error('Error loading claimant tracts:', error);
            return [];
        }
    };

    getClaimDocumentList(): IListOption[] {
        return this.documentTypeList
            .filter((doc) => doc.categoryId === 'bankruptcyclaimsdocumenttype')
            .map((doc) => ({
                value: doc.id,
                label: doc.name
            }));
    }

    getClientLetterDocumentList(): IListOption[] {
        return this.documentTypeList
            .filter(
                (doc) =>
                    doc.categoryId === 'bankruptcyclientlettersdocumenttype'
            )
            .map((doc) => ({
                value: doc.id,
                label: doc.name
            }));
    }

    getObjectionAndMotionsDocumentList(): IListOption[] {
        return this.documentTypeList
            .filter(
                (doc) =>
                    doc.categoryId ===
                    'bankruptcyobjectionsandmotionsdocumenttype'
            )
            .map((doc) => ({
                value: doc.id,
                label: doc.name
            }));
    }

    generateDocuments = async ({
        bankruptcyCaseId,
        claimantIds,
        tractIds
    }: {
        bankruptcyCaseId: string;
        claimantIds: string[];
        tractIds: string[];
    }): Promise<IDocumentGenerationResult[] | undefined> => {
        try {
            this.loading = true;
            if (!this.selectedCategory || !this.selectedDocumentDetails) {
                throw new Error(
                    'Document category or document detials are not selected'
                );
            }
            const response = await generateDocuments({
                bankruptcyCaseId,
                categoryId: toJS(this.selectedCategory) ?? '',
                documentIds: toJS(this.selectedDocuments) ?? [],
                details: toJS(this.selectedDocumentDetails),
                claimantIds,
                tractIds
            });
            if (response) {
                // Set the results list to the response
                // and reset the selected category and documents
                this.setResultsList(response);
                // Creating documents affects several properties all over the case. 
                // We need to reload all the data to ensure everything is up to date.
                await this.reloadBankruptyCaseData();
            }
            return response;
        } catch (error) {
            console.error('Error generating documents:', error);
        } finally {
            this.loading = false;
        }
    };

    reloadBankruptyCaseData = async () => {
        const forceLoad=true;
        await this.bankruptcyRootStore.caseDetailsStore.getCase(
            this.caseId || ''
        );
        await this.bankruptcyRootStore.participantStore.loadParticipants(
            this.caseId || '', forceLoad
        );
        await this.bankruptcyRootStore.claimantStore.loadClaimants(
            this.caseId || '', forceLoad
        );
        await this.bankruptcyRootStore.tractStore.loadTracts(
            this.caseId || '', forceLoad
        );
        await this.bankruptcyRootStore.attorneyStore.loadAttorneys(
            this.caseId || '', forceLoad
        );
        await this.bankruptcyRootStore.bankruptcyCaseHistoryStore.loadHistory(
            this.caseId || '', forceLoad
        );
    }

    loadLists = async () => {
        try {
            this.loading = true;
            const lists = await generateDocumentSetup();
            if (lists) {
                this.documentCategoryList = lists.documentCategories;
                this.documentTypeList = lists.documentTypes;
            }
        } catch (error) {
            console.error('Error loading document generation lists:', error);
        } finally {
            this.loading = false;
        }
    };

    /**
     * Methods used to setup document generation
     */

    resetDocumentGeneration = () => {
        this.selectedCategory = undefined;
        this.selectedDocuments = [];
        this.selectedDocumentDetails = undefined;
        this.caseId = undefined;
        this.resultsList = [];
    };

    setCaseId = (caseId: string) => {
        this.caseId = caseId;
    };

    setCategory = (categoryId: string) => {
        this.selectedCategory = categoryId;
    };

    setDocuments = (data: IBankrtuptcyDocumentTypeFormData) => {
        this.selectedDocuments = data.DocumentTypes;
    };

    setDocumentDetails = (data: IBankrtuptcyDocumentDetailsFormData) => {
        this.selectedDocumentDetails = data;
    };

    setResultsList = (data: IDocumentGenerationResult[]) => {
        this.resultsList = data;
    };

    /**
     * Methods to determine which document fields should be displayed
     */
    displayTaxYears = () => {
        return (
            this.selectedDocuments.includes('dropbalancewithcheckletter') ||
            this.selectedDocuments.includes('droptaxletter')
        );
    };

    infoTaxYears = (): string[] => {
        const l1 = this.selectedDocuments.includes('dropbalancewithcheckletter')
            ? this.getDocumentLabel('dropbalancewithcheckletter')
            : '';
        const l2 = this.selectedDocuments.includes('droptaxletter')
            ? this.getDocumentLabel('droptaxletter')
            : '';

        return [l1, l2];
    };

    displayCheckNumber = () => {
        return this.selectedDocuments.includes('dropbalancewithcheckletter');
    };

    infoCheckNumber = (): string[] => {
        return [this.getDocumentLabel('dropbalancewithcheckletter')];
    };

    displayClaimClass = () => {
        return this.selectedDocuments.includes('objectiontoplanchapter11');
    };

    infoClaimClass = (): string[] => {
        return [this.getDocumentLabel('objectiontoplanchapter11')];
    };

    displayCheckAmount = () => {
        return this.selectedDocuments.includes('dropbalancewithcheckletter');
    };

    infoCheckAmount = (): string[] => {
        return [this.getDocumentLabel('dropbalancewithcheckletter')];
    };

    displayTacCalculationMonth = () => {
        return this.selectedDocuments.includes('adminexpenseclaim');
    };

    infoTacCalculationMonth = (): string[] => {
        return [this.getDocumentLabel('adminexpenseclaim')];
    };

    displayTaxCalculationYear = () => {
        return this.selectedDocuments.includes('adminexpenseclaim');
    };

    infoTaxCalculationYear = (): string[] => {
        return [this.getDocumentLabel('adminexpenseclaim')];
    };

    displayPlanTitle = () => {
        return (
            this.selectedDocuments.includes('objectiontoplanchapter11') ||
            this.selectedDocuments.includes('objectiontouseofcashcollateral')
        );
    };

    infoPlanTitle = (): string[] => {
        const l1 = this.selectedDocuments.includes('objectiontoplanchapter11')
            ? this.getDocumentLabel('objectiontoplanchapter11')
            : '';
        const l2 = this.selectedDocuments.includes(
            'objectiontouseofcashcollateral'
        )
            ? this.getDocumentLabel('objectiontouseofcashcollateral')
            : '';

        return [l1, l2];
    };

    displayAmendedProofOfClaim = () => {
        return this.selectedDocuments.includes('proofofclaim');
    };

    infoAmendedProofOfClaim = (): string[] => {
        return [this.getDocumentLabel('proofofclaim')];
    };

    displayAdequateProtectionLanguage = () => {
        return this.selectedDocuments.includes(
            'objectiontouseofcashcollateral'
        );
    };

    infoAdequateProtectionLanguage = (): string[] => {
        return [this.getDocumentLabel('objectiontouseofcashcollateral')];
    };
}
