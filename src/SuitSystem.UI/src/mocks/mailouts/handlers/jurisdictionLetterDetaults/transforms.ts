import { JurisdictionLetterDefaultModel } from '../../../../TypeScript/JurisdictionLetterDefaultModel';
import { Request as UpdateRequest } from '../../../../TypeScript/JurisdictionLetterDefaultsController.Update.request';

const setupInfo = {
    LetterTemplateName: 'County of Anderson',
    LetterName: 'County of Anderson',
    PaymentInformation: '',
    ElectronicPayment:
        'If you would like to pay by credit card, please visit www.certifiedpayments.net or call (866) 549-1010 (Bureau Code 9106177). There will be a nominal fee charged for this service.',
    PayInPerson: '',
    SpecialParagraph1:
        '**** ASSISTANCE FOR PAYMENT OF DELINQUENT PROPERTY TAXES MAY BE AVAILABLE FOR HOMEOWNERS THROUGH THE TEXAS DEPARTMENT OF HOUSING AND COMMUNITY AFFAIRS. FOR INFORMATION GO TO WWW.TEXASHOMEOWNERSASSISTANCE.COM OR CALL (833) 651-3874*****',
    SpecialParagraph2:
        '***IF THIS PROPERTY IS LOCATED IN FRANKSTON ISD, CAYUGA ISD, SLOCUM ISD OR ELKHART ISD, THE AMOUNTS SHOWN DO NOT INCLUDE THOSE TAXES.***',
    ReturnAddressList: [
        {
            OfficeType: 'jurisdiction',
            Address: {
                CareOf: '',
                City: 'Palestine',
                State: {
                    Key: 'tx',
                    Description: 'Texas'
                },
                Street: 'P.O. Drawer 1990',
                ZipCode: '75802',
                ZipPlus: '1990'
            }
        },
        {
            OfficeType: 'branchoffice',
            Address: {
                CareOf: '',
                City: 'Waco',
                State: {
                    Key: 'tx',
                    Description: 'Texas'
                },
                Street: 'P.O. Box 1669',
                ZipCode: '76703',
                ZipPlus: '1669'
            }
        }
    ],
    LetterheadAddressList: [
        {
            OfficeType: 'branchoffice',
            Address: {
                CareOf: '',
                City: 'Waco',
                State: {
                    Key: 'tx',
                    Description: 'Texas'
                },
                Street: 'P.O. Box 1669',
                ZipCode: '76703',
                ZipPlus: '1669'
            }
        },
        {
            OfficeType: 'fieldoffice',
            Address: {
                CareOf: '',
                City: 'Palestine',
                State: {
                    Key: 'tx',
                    Description: 'Texas'
                },
                Street: '703 N. Mallard, Suite 104A',
                ZipCode: '75801',
                ZipPlus: '2923'
            }
        }
    ],
    LetterPhoneNumberList: [
        {
            PhoneType: 'jurisdiction',
            Phone: '(903) 723-7423'
        },
        {
            PhoneType: 'alternate',
            Phone: '(903) 723-7866'
        }
    ]
};

// NOTE: the API request property types do not match the response property types
export function transformUpdateRequestToResponse(
    req: UpdateRequest,
    jurisdictionId = 'L001',
    letterId = 'salenotice'
): JurisdictionLetterDefaultModel {
    return {
        Id: req.Id,
        SelectedReturnAddress: req.SelectedReturnAddress ?? '',
        SelectedLetterheadAddress: req.SelectedLetterheadAddress ?? '',
        SelectedLetterPhoneNumber: req.SelectedLetterPhoneNumber ?? '',
        UsePaymentInformation: req.UsePaymentInformation,
        UseElectronicPayment: req.UseElectronicPayment,
        UsePayInPerson: req.UsePayInPerson,
        UseSpecialParagraph1: req.UseSpecialParagraph1,
        UseSpecialParagraph2: req.UseSpecialParagraph2,

        // Spanish Payment Information Defaults
        UsePaymentInformationSpanish: req.UsePaymentInformationSpanish,
        UseElectronicPaymentSpanish: req.UseElectronicPaymentSpanish,
        UsePayInPersonSpanish: req.UsePayInPersonSpanish,
        UseSpecialParagraph1Spanish: req.UseSpecialParagraph1Spanish,
        UseSpecialParagraph2Spanish: req.UseSpecialParagraph2Spanish,

        LetterNameSpanish: '',
        PaymentInformationSpanish: '',
        ElectronicPaymentSpanish: '',
        PayInPersonSpanish: '',
        SpecialParagraph1Spanish: '',
        SpecialParagraph2Spanish: '',
        IncludeSpanish: false,

        NumberOfMonths: req.NumberOfMonths ?? '',
        MinimumTaxAmount: req.MinimumTaxAmount ?? '',
        LetterTemplateId: letterId,
        JurisdictionDefaultId: jurisdictionId,

        ...setupInfo
    };
}
