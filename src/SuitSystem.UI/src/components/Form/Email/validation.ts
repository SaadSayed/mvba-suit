import { validateEmail } from "../validateSchema";
import { EMAIL_FORM_NAMES } from "./constants";

export const emailValidation = {
    Email: validateEmail(),
}