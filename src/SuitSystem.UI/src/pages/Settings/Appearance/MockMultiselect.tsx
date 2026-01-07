import * as yup from 'yup';
import { validateMultiSelect } from '../../../components/Form/validateSchema';
import Form from '../../../components/Form';
export const MockMultiselect = () => {

const commonPets = [
  "Dog",
  "Cat",
  "Freshwater fish",
  "Bird (Parakeet, Canary, Finch)",
  "Rabbit",
  "Guinea pig",
  "Hamster",
  "Mouse / Rat",
  "Reptile (Gecko, Bearded Dragon)",
  "Ferret",
  "Horse",
  "Saltwater fish"
];

    const formDefaults = {
        Pet: ['dog', 'cat']
    }
    const validationSchema = yup.object({
        Pet: validateMultiSelect()
    })
    return (<>
        <Form.Context
            defaultValues={formDefaults}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Form.ListBuilder
                    name="Pet"
                    label="Favorite pets"
                    list={commonPets.map((pet) => ({
                        label: pet,
                        value: pet.toLowerCase().replace(/\s/g, '-')
                    }))}
                />
            </Form.InputContainer>
        </Form.Context>
    
    </>)
}