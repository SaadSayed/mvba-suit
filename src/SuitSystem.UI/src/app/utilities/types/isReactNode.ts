import React from "react";

export function isReactNode(node: any): node is React.ReactNode {
    return  React.isValidElement(node)
  }