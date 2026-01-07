
import { getJurisdictionDefaultList } from "./jurisdictionDefaults/getJurisdictionDefaultList";
import { getJurisdictionDefault } from "./jurisdictionDefaults/getJurisditionDefault";
import { updateJurisdictionDefault } from "./jurisdictionDefaults/updateJurisditionDefault";
import { createJurisdictionLetter } from "./jurisdictionLetterDetaults/createJurisdictionLetter";
import { deleteJurisdictionLetter } from "./jurisdictionLetterDetaults/deleteJurisdictionLetter";
import { getJurisdictionLetter } from "./jurisdictionLetterDetaults/getJurisdictionLetter";
import { getJurisdictionLetterList } from "./jurisdictionLetterDetaults/getJurisdictionLetterList";
import { updateJurisdictionLetter } from "./jurisdictionLetterDetaults/updateJurisdictionLetter";
import { createLetterTemplate } from "./letterTemplates/createLetterTemplate";
import { getLetterTemplate } from "./letterTemplates/getLetterTemplate";
import { getMassMailLetterTemplates } from "./letterTemplates/getMassMailLetterTemplates";
import { setIsActive } from "./letterTemplates/setIsActive";
import { setSortOrder } from "./letterTemplates/setSortOrder";
import { updateLetterTemplate } from "./letterTemplates/updateLetterTemplate";
import { getFullJurisdictionLetterList } from "./massAction/getFullJurisdictionLetterList";
import { createWorkOrder } from "./workOrders/createWorkOrder";
import { deleteWorkOrder } from "./workOrders/deleteWorkOrder";
import { deleteWorkOrderEvent } from "./workOrders/deleteWorkOrderEvent";
import { generateMassmail } from "./workOrders/generateMassmail";
import { getFiles } from "./workOrders/getFiles";
import { getTaxYearSeleectionFilterList } from "./workOrders/getTaxYearSelectionFilterList";
import { getWorkOrder } from "./workOrders/getWorkOrder";
import { getWorkOrderEvent } from "./workOrders/getWorkOrderEvent";
import { updateWorkOrder } from "./workOrders/updateWorkOrder";
import { uploadFile } from "./workOrders/uploadFile";
import { workOrderSearch } from "./workOrders/workOrderSearch";

export default [
    // Mass Actions
    getFullJurisdictionLetterList,

    // Letters 
    getLetterTemplate,
    updateLetterTemplate,
    createLetterTemplate,
    getMassMailLetterTemplates,
    setIsActive,
    setSortOrder,

    // Jurisdiction Defaults 
    getJurisdictionDefault,
    getJurisdictionDefaultList,
    updateJurisdictionDefault,

    // Jurisdiction Letters
    createJurisdictionLetter,
    updateJurisdictionLetter,
    getJurisdictionLetterList,
    getJurisdictionLetter,
    deleteJurisdictionLetter,

    // Work Orders
    getWorkOrder,
    getFiles,
    uploadFile,
    generateMassmail,
    updateWorkOrder,
    createWorkOrder,
    workOrderSearch,
    deleteWorkOrder,
    getWorkOrderEvent,
    deleteWorkOrderEvent,

    // Lists
    getTaxYearSeleectionFilterList
]