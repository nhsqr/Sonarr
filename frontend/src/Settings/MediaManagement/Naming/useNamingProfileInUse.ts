import { useMemo } from 'react';
import useSeries from 'Series/useSeries';
import { useImportListsData } from 'Settings/ImportLists/ImportLists/useImportLists';

function useNamingProfileInUse(id: number | undefined) {
  const { data: series = [] } = useSeries();
  const importLists = useImportListsData();

  return useMemo(() => {
    if (!id) {
      return {
        seriesCount: 0,
        importListCount: 0,
      };
    }

    return {
      seriesCount: series.filter((s) => s.namingProfileId === id).length,
      importListCount: importLists.filter((list) => list.namingProfileId === id)
        .length,
    };
  }, [id, series, importLists]);
}

export default useNamingProfileInUse;
