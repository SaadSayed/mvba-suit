

import { getMassMailFileFormatTypes } from '../lists/getMassMailFileFormatTypes';
import { getJurisdictionDefault } from './jurisdictionDefaults/getJurisdictionDefault';
import { getJurisdictionDefaultsList } from './jurisdictionDefaults/getJurisditionDefaultsList';
import { updateJurisdictionDefault } from './jurisdictionDefaults/updateJurisdictionDefault';
import { createJurisdictionLetter } from './jurisdictionLetterDefaults/createJurisdictionLetter';
import { deleteJurisdictionLetter } from './jurisdictionLetterDefaults/deleteJurisdictionLetter';
import { downloadCSV } from './jurisdictionLetterDefaults/downloadCSV';
import { getJurisdictionLetter } from './jurisdictionLetterDefaults/getJurisdictionLetter';
import { getJurisdictionLetterList } from './jurisdictionLetterDefaults/getJurisdictionLetterList';
import { updateJurisdictionLetter } from './jurisdictionLetterDefaults/updateJurisdictionLetter';
import { createLetterTemplate } from './letters/createLetterTemplate';
import { getLetterTemplate } from './letters/getLetterTemplate';
import { getLetterTemplateList } from './letters/getLetterTemplateList';
import { setIsActive } from './letters/setIsActive';
import { setSortOrder } from './letters/setSortOrder';
import { updateLetterTemplate } from './letters/updateLetterTemplate';
import { generateSampleLetters } from './massAction/generateSampleLetters';
import { getFullJurisdictionLetterList } from './massAction/getFullJurisdictionLetterList';
import { createWorkOrder } from './workOrders/createWorkOrder';
import { deleteWorkOrder } from './workOrders/deleteWorkOrder';
import { deleteFile } from './workOrders/files/deleteFile';
import { downloadFile } from './workOrders/files/downloadFile';
import { getFile } from './workOrders/files/getFile';
import { getFiles } from './workOrders/files/getFiles';
import { updateFile } from './workOrders/files/updateFile';
import { uploadFile } from './workOrders/files/uploadFile';
import { generateMassmail } from './workOrders/generateMassmail';
import { generateWorkOrderEventDocument } from './workOrders/generateWorkOrderEventDocument';
import { getWorkOrder } from './workOrders/getWorkOrder';
import { getWorkOrderEvent } from './workOrders/getWorkOrderEvent';
import { updateWorkOrder } from './workOrders/updateWorkOrder';
import { workOrderSearch } from './workOrders/workOrderSearch';

export default {
    // Letter Templates
    getLetter: getLetterTemplate,
    updateLetter: updateLetterTemplate,
    createLetter: createLetterTemplate,
    getLetterTemplateList,
    setIsActive,
    setSortOrder,
    
    // Jurisdiction Defaults
    getJurisdictionDefaultsList,
    getJurisdictionDefault,
    updateJurisdictionDefault,

     // Jurisdidction Letters
    createJurisdictionLetter,
    updateJurisdictionLetter,
    getJurisdictionLetter,
    deleteJurisdictionLetter,
    getJurisdictionLetterList,
    downloadJurisdictionDefaultCSV: downloadCSV,


    // Work Orders
    getWorkOrder,
    createWorkOrder,
    updateWorkOrder,
    workOrderSearch,
    deleteWorkOrder,
    generateMassmail,
    getWorkOrderEvent,
    generateWorkOrderEventDocument,

    // files 
    getFile,
    getFiles,
    uploadFile, 
    updateFile,
    deleteFile,
    downloadFile,

    // Mass Action
    getFullJurisdictionLetterList,
    generateSampleLetters,

    // Work Order File Format Types
    getMassMailFileFormatTypes
};
