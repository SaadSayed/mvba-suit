import { useContext } from 'react';
import FormContext from '../contexts/formContext';

const useFormContext = () => useContext(FormContext);

export default useFormContext;
