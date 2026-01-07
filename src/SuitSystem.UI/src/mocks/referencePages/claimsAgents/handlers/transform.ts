
import { NORTH_AMERICAN_STATE_LIST } from '../../../../app/constants/NORTH_AMERICA_STATE_LIST';
import { findListOption } from '../../../../app/utilities/listOption/findListOption';
import { Request as UpdateRequest } from '../../../../TypeScript/CommonClaimsAgentsReactController.Update.request';
import { Request as CreateRequest } from '../../../../TypeScript/CommonClaimsAgentsReactController.Create.request';
import { createId } from '../../../../app/stores/storage/generateId';
import { CommonClaimsAgentReactModel } from '../../../../TypeScript/CommonClaimsAgentReactModel';


function transformRequest(req: any) {
    return {
                AgentName: req.AgentName,
                MailingAddress: {
                    CareOf: req.MailingAddress?.CareOf ?? '',
                    City: req.MailingAddress?.City ?? '',
                    Street: req.MailingAddress?.Street ?? '',
                    State: {
                        Key: req.MailingAddress?.StateKey ?? '',
                        Description:
                            findListOption(
                                req.MailingAddress?.StateKey ?? '',
                                NORTH_AMERICAN_STATE_LIST
                            )?.label ?? ''
                    },
                    ZipCode: req.MailingAddress?.ZipCode ?? '',
                    ZipPlus: req.MailingAddress?.ZipPlus ?? ''
                },
                ShippingAddress: {
                    CareOf: req.ShippingAddress?.CareOf ?? '',
                    City: req.ShippingAddress?.City ?? '',
                    Street: req.ShippingAddress?.Street ?? '',
                    State: {
                        Key: req.ShippingAddress?.StateKey ?? '',
                        Description:
                            findListOption(
                                req.ShippingAddress?.StateKey ?? '',
                                NORTH_AMERICAN_STATE_LIST
                            )?.label ?? ''
                    },
                    ZipCode: req.ShippingAddress?.ZipCode ?? '',
                    ZipPlus: req.ShippingAddress?.ZipPlus ?? ''
                },
                Phone: {
                    Extension: req.Phone?.Extension ?? '',
                    Number: req.Phone?.Number ?? ''
                },
                Website: req.Website ?? '',
                Inactive: req.Inactive ?? false,
    }
}


export function transformClaimAgentUpdateRequestToClaimAgent(req: UpdateRequest): CommonClaimsAgentReactModel {
    return {
        Id: req.Id,
        ...transformRequest(req),
        CanDownloadLabel: true
    }
}

export function transformClaimAgentCreateRequestToClaimAgent(req: CreateRequest): CommonClaimsAgentReactModel {
    return {
        Id: createId(), 
        ...transformRequest(req),
        CanDownloadLabel: true
    }
}
