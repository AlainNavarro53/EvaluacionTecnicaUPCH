import { useContext } from 'react';
import { AutosContext } from '../context/AutosContext';

export const useAutosContext = () => {
  const context = useContext(AutosContext);
  if (!context) {
    throw new Error('useAutosContext debe ser usado dentro de AutosProvider');
  }
  return context;
};

