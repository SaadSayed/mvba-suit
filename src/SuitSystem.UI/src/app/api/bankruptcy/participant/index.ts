
import { create } from "domain";
import { createCustom } from "./createCustom";
import { createDebtor } from "./createDebtor";
import { createParticipant } from "./createParticipant";
import { deleteParticipant } from "./deleteParticipant";
import { getParticipant } from "./getParticipant";
import { getParticipantList } from "./getParticipantList";
import { updateClaimsAgent } from "./updateClaimsAgent";
import { updateCustom } from "./updateCustom";
import { updateDebtor } from "./updateDebtor";
import { updateParticipant } from "./updateParticipant";
import { updateTrustee } from "./updateTrustee";
import { updateUSTrustee } from "./updateUSTrustee";
import { createClaimsAgent } from "./createClaimsAgent";
import { createTrustee } from "./createTrustee";
import { createUSTrustee } from "./createUSTrustee";

export default {
    getParticipantList,
    getParticipant,
    createParticipant,
    updateParticipant,
    deleteParticipant,

    // create methods
    createDebtor,
    createCustom,
    createClaimsAgent,
    createTrustee,
    createUSTrustee,

    // Update Methods
    updateDebtor,
    updateCustom,
    updateClaimsAgent,
    updateTrustee,
    updateUSTrustee,
   
}