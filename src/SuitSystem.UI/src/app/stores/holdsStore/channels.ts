import HoldStore from ".";

export const subscribeHolds = (store: HoldStore) => {
   store.broadcastChannel.onmessage = (e) => {
        switch(e.data.message) {
            case "update":
                store.loadHoldList();
                store.getHoldById(e.data.id);
                break;
  
            case "create":
                store.loadHoldList();
                break;
        }
    }
}