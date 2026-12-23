import React, { useCallback, useEffect, useMemo } from 'react';
import { useNamingProfilesData } from 'Settings/MediaManagement/Naming/useNamingProfiles';
import { EnhancedSelectInputChanged } from 'typings/inputs';
import sortByProp from 'Utilities/Array/sortByProp';
import translate from 'Utilities/String/translate';
import EnhancedSelectInput, {
  EnhancedSelectInputProps,
  EnhancedSelectInputValue,
} from './EnhancedSelectInput';

const useValues = (
  includeNoChange: boolean,
  includeNoChangeDisabled: boolean,
  includeMixed: boolean
) => {
  const namingProfiles = useNamingProfilesData();

  return useMemo(() => {
    const values: EnhancedSelectInputValue<number | string>[] = [
      ...namingProfiles,
    ]
      .sort(sortByProp('name'))
      .map((namingProfile) => {
        return {
          key: namingProfile.id,
          value: namingProfile.name,
        };
      });

    if (includeNoChange) {
      values.unshift({
        key: 'noChange',
        get value() {
          return translate('NoChange');
        },
        isDisabled: includeNoChangeDisabled,
      });
    }

    if (includeMixed) {
      values.unshift({
        key: 'mixed',
        get value() {
          return `(${translate('Mixed')})`;
        },
        isDisabled: true,
      });
    }

    return values;
  }, [namingProfiles, includeNoChange, includeNoChangeDisabled, includeMixed]);
};

export interface NamingProfileSelectInputProps
  extends Omit<
    EnhancedSelectInputProps<
      EnhancedSelectInputValue<number | string>,
      number | string
    >,
    'values'
  > {
  name: string;
  includeNoChange?: boolean;
  includeNoChangeDisabled?: boolean;
  includeMixed?: boolean;
}

function NamingProfileSelectInput({
  name,
  value,
  includeNoChange = false,
  includeNoChangeDisabled = true,
  includeMixed = false,
  onChange,
  ...otherProps
}: NamingProfileSelectInputProps) {
  const namingProfiles = useNamingProfilesData();
  const values = useValues(
    includeNoChange,
    includeNoChangeDisabled,
    includeMixed
  );

  const handleChange = useCallback(
    ({ value }: EnhancedSelectInputChanged<string | number>) => {
      onChange({ name, value });
    },
    [name, onChange]
  );

  useEffect(() => {
    if (
      !includeNoChange &&
      (!value || !values.some((option) => option.key === value))
    ) {
      const defaultProfile = namingProfiles.find(
        (profile) => profile.isDefault
      );
      const firstValue = values.find(
        (option) => typeof option.key === 'number'
      );
      const nextValue = defaultProfile?.id ?? firstValue?.key;

      if (nextValue != null) {
        onChange({ name, value: nextValue });
      }
    }
  }, [includeNoChange, name, value, values, namingProfiles, onChange]);

  return (
    <EnhancedSelectInput
      {...otherProps}
      name={name}
      value={value}
      values={values}
      onChange={handleChange}
    />
  );
}

export default NamingProfileSelectInput;
