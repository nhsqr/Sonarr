import React, { useCallback, useState } from 'react';
import FieldSet from 'Components/FieldSet';
import PageSectionContent from 'Components/Page/PageSectionContent';
import AddCard from 'Components/SettingsCard/AddCard';
import settingsCardStyles from 'Components/SettingsCard/SettingsCard.module.css';
import sortByProp from 'Utilities/Array/sortByProp';
import translate from 'Utilities/String/translate';
import EditNamingProfileModal from './EditNamingProfileModal';
import NamingProfile from './NamingProfile';
import { useNamingProfiles } from './useNamingProfiles';

function NamingProfiles() {
  const { data, error, isFetching, isFetched } = useNamingProfiles();

  const sortedItems = data ? [...data].sort(sortByProp('name')) : [];

  const [isNamingProfileModalOpen, setIsNamingProfileModalOpen] =
    useState(false);
  const [cloneProfileId, setCloneProfileId] = useState<number | null>(null);

  const handleAddNamingProfilePress = useCallback(() => {
    setCloneProfileId(null);
    setIsNamingProfileModalOpen(true);
  }, []);

  const handleAddNamingProfileClosePress = useCallback(() => {
    setCloneProfileId(null);
    setIsNamingProfileModalOpen(false);
  }, []);

  const handleCloneNamingProfilePress = useCallback((id: number) => {
    setCloneProfileId(id);
    setIsNamingProfileModalOpen(true);
  }, []);

  return (
    <FieldSet
      legend={translate('EpisodeNaming')}
      caption={translate('EpisodeNamingCaption')}
    >
      <PageSectionContent
        errorMessage={translate('NamingProfilesLoadError')}
        error={error}
        isFetching={isFetching}
        isPopulated={isFetched}
      >
        <div className={settingsCardStyles.grid}>
          {sortedItems.map((item) => {
            return (
              <NamingProfile
                key={item.id}
                {...item}
                onCloneNamingProfilePress={handleCloneNamingProfilePress}
              />
            );
          })}

          <AddCard
            label={translate('AddNamingProfile')}
            onPress={handleAddNamingProfilePress}
          />
        </div>

        <EditNamingProfileModal
          isOpen={isNamingProfileModalOpen}
          cloneId={cloneProfileId ?? undefined}
          onModalClose={handleAddNamingProfileClosePress}
        />
      </PageSectionContent>
    </FieldSet>
  );
}

export default NamingProfiles;
