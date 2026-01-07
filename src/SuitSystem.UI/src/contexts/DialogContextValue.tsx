// src/contexts/DialogContext.tsx
import React, { createContext, useContext } from "react";
import dialogStore from "../app/stores/layoutStore/dialogStore";

const DialogContext = createContext(dialogStore);
export const DialogProvider = ({ children }: { children: React.ReactNode }) => (
  <DialogContext.Provider value={dialogStore}>{children}</DialogContext.Provider>
);

export const useDialogStore = () => useContext(DialogContext);
