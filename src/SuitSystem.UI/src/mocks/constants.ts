import { AlertType } from "../app/interfaces/AlertType"
import { Alert } from "../TypeScript/Alert"
import { ReactPhoneModel } from "../TypeScript/ReactPhoneModel"
import { ReactUsAddressModel } from "../TypeScript/ReactUsAddressModel"

export const MOCK_ReactUsAddressModel: ReactUsAddressModel = {
    CareOf: '',
    City: '',
    Street: '',
    ZipCode: '',
    ZipPlus: '',
    State: {
        Key: '',
        Description: ''
    }
}

export const MOCK_ReactPhoneModel: ReactPhoneModel = {
    Number: '',
    Extension: ''
}

export const MOCK_Alert = {
    Text: '',
    Type: AlertType.Success
} as Alert