import { IBankruptcyParticipant } from "../interfaces";

export function getItemArr(participant: IBankruptcyParticipant): string[] {
    return [
        participant.participantType.label,
        participant.name,
        participant.corporateTaxId,
        participant.address.singleLineAddress,
        participant.phone.formattedNumber,
        participant.email,
        participant.serviceType.label
    ];
}