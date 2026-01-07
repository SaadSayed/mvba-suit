import { Alert } from "../../../../TypeScript/Alert";

export const TAX_YEAR_FILTER_LIST = {
    "Values": [
        {
            "Identifier": "all",
            "DisplayText": "all"
        },
        {
            "Identifier": "between",
            "DisplayText": "between years inclusive"
        },
        {
            "Identifier": "forCurrentYear",
            "DisplayText": "for current year"
        },
        {
            "Identifier": "priorToAndIncludingCurrentYear",
            "DisplayText": "prior to and including 2024"
        },
        {
            "Identifier": "priorToCurrentYear",
            "DisplayText": "prior to current year"
        }
    ],
    "Alert": {
        "Text": "",
        "Type": "success"
    } as Alert
}