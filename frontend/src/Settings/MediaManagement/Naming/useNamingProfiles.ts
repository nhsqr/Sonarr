import ModelBase from 'App/ModelBase';
import useApiQuery from 'Helpers/Hooks/useApiQuery';
import {
  useDeleteProvider,
  useManageProviderSettings,
  useProviderSettings,
} from 'Settings/useProviderSettings';
import { QueryParams } from 'Utilities/Fetch/getQueryString';
import translate from 'Utilities/String/translate';
import { NamingExamples, NamingSettingsModel } from './useNamingSettings';

export interface NamingProfileModel extends ModelBase, NamingSettingsModel {
  name: string;
  isDefault: boolean;
}

const PATH = '/namingprofile';

export const useNamingProfile = (id: number | undefined) => {
  const { data } = useNamingProfiles();

  if (id === undefined) {
    return undefined;
  }

  return data.find((profile) => profile.id === id);
};

export const useNamingProfilesData = () => {
  const { data } = useNamingProfiles();

  return data;
};

export const useNamingProfiles = () => {
  return useProviderSettings<NamingProfileModel>({
    path: PATH,
    queryOptions: {
      staleTime: 30 * 1000,
    },
  });
};

export const useManageNamingProfile = (
  id: number | undefined,
  cloneId: number | undefined
) => {
  const { schema, isSchemaLoading, isSchemaFetched, schemaError } =
    useNamingProfileSchema(cloneId == null);

  const profile = useNamingProfile(cloneId);

  if (cloneId && !profile) {
    throw new Error(`Naming Profile with ID ${cloneId} not found`);
  }

  const manage = useManageProviderSettings<NamingProfileModel>(
    id,
    cloneId && profile
      ? {
          ...profile,
          id: 0,
          isDefault: false,
          name: translate('DefaultNameCopiedProfile', {
            name: profile.name,
          }),
        }
      : schema,
    PATH
  );

  return {
    ...manage,
    isSchemaLoading: cloneId ? false : isSchemaLoading,
    isSchemaFetched: cloneId ? true : isSchemaFetched,
    schemaError: cloneId ? undefined : schemaError,
  };
};

export const useDeleteNamingProfile = (id: number) => {
  const result = useDeleteProvider<NamingProfileModel>(id, PATH);

  return {
    ...result,
    deleteNamingProfile: result.deleteProvider,
  };
};

export const useNamingProfileSchema = (enabled: boolean) => {
  const { isLoading, isFetched, error, data } = useApiQuery<NamingProfileModel>(
    {
      path: `${PATH}/schema`,
      queryOptions: {
        enabled,
      },
    }
  );

  return {
    isSchemaLoading: isLoading,
    isSchemaFetched: isFetched,
    schemaError: error,
    schema: data ?? ({} as NamingProfileModel),
  };
};

export const useNamingProfileExamples = (
  settings: Partial<NamingProfileModel> | undefined
) => {
  const { data, error, isFetching } = useApiQuery<NamingExamples>({
    path: `${PATH}/examples`,
    method: 'GET',
    queryParams: settings as QueryParams,
    queryOptions: {
      enabled: !!settings,
    },
  });

  return {
    examples: data,
    isExamplesFetching: isFetching,
    examplesError: error,
  };
};
