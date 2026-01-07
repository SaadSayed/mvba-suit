
/**
 * There are several places where the API asks for an Alert object on a request. 
 * This is a mock of that object. 
 * The API doesn't appear to use the Alert object on a request.
 * However, to strongly type the request, we need to include it.
 */
export const MOCK_ALERT = {
    ErrorAlertType: "",
    SuccessAlertType: "",
    WarningAlertType: "",
    Text: "",
    Type: ""
}