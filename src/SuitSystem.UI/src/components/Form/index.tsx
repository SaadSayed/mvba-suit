// Form components that use React-Hook-Form
import { Checkbox } from './CheckBox';
import { CheckGroup } from './CheckGroup';
import { ClerkType } from './ClerkType';
import { CourtesyTitle } from './CourtesyTitle';
import { Currency } from './Currency';
import { DatePicker } from './DatePicker';
import { DualList } from './DualList';
import { Dropdown } from './Dropdown';
import { DateRange } from './DateRange';
import { DisplayError } from './DisplayError';
import { Select } from './Select';
import { Email } from './Email';
import { FaxWithExtension } from './FaxWithExtension';
import { FileUpload } from './FileUpload';
import { InputContainer } from './InputContainer';
import { Context } from "./Context";
import { ListBuilder } from './ListBuilder';
import { MonthSelector } from './MonthSelector';
import { Phone } from './Phone';
import { PhoneWithExtension } from './PhoneWithExtension';
import { PartyType } from './PartyType';
import { Website } from './Website';

import { Spacer } from './Spacer';
import { Span } from './Span';
import { SubHeading } from './SubHeading';
import { TextArea } from './TextArea';
import { TextBox } from './TextBox';
import { Toggle } from './Toggle';
import { ToggleSelection } from './ToggleSelection';
import { RadioGroup } from './RadioGroup';

// Address Components
import { Address } from './Address';
import { City } from './Address/City';
import { Country } from './Address/Country';
import { County } from './Address/County';
import { InternationalAddress } from './InternationalAddress';
import { PhysicalAddress } from './PhysicalAddress';
import { PhysicalInternationalAddress } from './PhysicalInternationalAddress';
import { State } from './Address/State';
import { Street } from './Address/Street';
import { Zip } from './Address/Zip';

// Button Components
import { ButtonContainer } from './buttons/ButtonContainer';
import { ResetButton } from './buttons/ResetButton';
import { SaveButton } from './buttons/SaveButton';

// Interfaces.
import { FormWidth } from './interfaces';

// Validation Schema
import { addressValidation } from './Address/validation';
import { addressValidationRequired } from "./Address/validation";
import { validateCurrency } from "./validateSchema";
import { physicalAddressValidation } from './Address/validation';
import { internationalAddressValidation} from './InternationalAddress/validation';
import { physicalInternationalAddressValidation} from './PhysicalInternationalAddress/validation';

import { emailValidation } from './Email/validation';
import { validateFileUpload } from './validateSchema';
import { validateListOption } from './validateSchema';
import { validateMultiSelect } from "./validateSchema";
import { phoneValidation } from './PhoneWithExtension/validation';
import { faxValidation } from './PhoneWithExtension/validation';
import { validateDate } from './validateSchema';
import { validateEmail } from './validateSchema';
import { validatePhoneNumber } from './validateSchema';
import { validatePhoneExtension } from './validateSchema';
import { validateYear } from "./validateSchema";
import { validateZipCode } from './validateSchema';
import { validateZipPlus } from './validateSchema';
import { validatePostalCode } from './validateSchema';

// Form Names 
import { PHONE_WITH_EXTENSION_FORM_NAMES, FAX_WITH_EXTENSION_FORM_NAMES } from './PhoneWithExtension/constants';
import { ADDRESS_FORM_NAMES, PHYSICAL_ADDRESS_FORM_NAMES,  } from './Address/interface';
import { INTERNATIONAL_ADDRESS_FORM_NAMES } from './InternationalAddress/constants';
import { PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES } from './PhysicalInternationalAddress/constants';
import { EMAIL_FORM_NAMES } from './Email/constants';
import useFormContext from "../../hooks/useFormContext";
import { List } from './List';

/**
 * React-Hook-Form Builder.
 * import Form from "/thisLocation"
 *
 * <Form.InputContainer>
 *   <Form.TexBox />
 * </Form.InputContainer>
 *
 * Separate Buttons from Form Elements to avoid unintended behavior.
 * IE: Two different form submit calls will interfere with each other. (update || new)
 * <Form.ButtonContainer>
 *   <Form.SaveButton />
 * </Form.ButtonContainer>
 */
export default {
    Checkbox,
    CheckGroup,
    ClerkType,
    CourtesyTitle,
    Currency,
    DatePicker,
    DateRange,
    Dropdown,
    DualList,
    Date: DatePicker,
    DisplayError,
    Select,
    Email,
    FaxWithExtension,
    FileUpload,
    Context,
    Input: TextBox,
    InputContainer,
    List,
    ListBuilder,
    MonthSelector,
    PartyType,
    Phone,
    PhoneWithExtension,
    RadioGroup,
    Spacer,
    Span,
    SubHeading,
    TextArea,
    TextBox,
    Toggle,
    ToggleSelection,
    Website,

    // context
    useFormContext,

    // Address Components
    Address,
    City,
    County,
    Country,
    InternationalAddress,
    PhysicalAddress,
    PhysicalInternationalAddress,
    State,
    Street,
    Zip,

    // Buttons
    ButtonContainer,
    ResetButton,
    SaveButton,

    // Interfaces
    FormWidth,

    // Validation Schema
    validateCurrency,
    faxValidation,
    validateDate,
    emailValidation,
    phoneValidation,


    // validators TODO: update naming convention
    validateFileUpload,
    validateListOption,  
    validateMultiSelect,
    validatePostalCode,
    validatePhoneNumber,
    validateEmail,
    validatePhoneExtension,
    validateYear,
    validateZipCode,
    validateZipPlus,

    // Address Validation
    addressValidation,
    addressValidationRequired,
    physicalAddressValidation,
    internationalAddressValidation,
    physicalInternationalAddressValidation,

    // Form Names 
    PHONE_WITH_EXTENSION_FORM_NAMES,
    FAX_WITH_EXTENSION_FORM_NAMES,
    EMAIL_FORM_NAMES,
    ADDRESS_FORM_NAMES,
    PHYSICAL_ADDRESS_FORM_NAMES,
    INTERNATIONAL_ADDRESS_FORM_NAMES,
    PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES,
};
