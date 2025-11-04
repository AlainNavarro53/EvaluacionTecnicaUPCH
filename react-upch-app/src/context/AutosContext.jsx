import React, { createContext } from 'react';
import { useAutos } from '../hooks/useAutos';

const AutosContext = createContext(null);

export const AutosProvider = ({ children }) => {
  const autosData = useAutos();
  return <AutosContext.Provider value={autosData}>{children}</AutosContext.Provider>;
};

export { AutosContext };

