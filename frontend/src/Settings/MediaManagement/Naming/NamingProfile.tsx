import React, { useCallback, useState } from 'react';
import Label from 'Components/Label';
import ConfirmModal from 'Components/Modal/ConfirmModal';
import SettingsCard from 'Components/SettingsCard/SettingsCard';
import SettingsCardAction from 'Components/SettingsCard/SettingsCardAction';
import SettingsCardStatus from 'Components/SettingsCard/SettingsCardStatus';
import { icons, kinds } from 'Helpers/Props';
import translate from 'Utilities/String/translate';
import EditNamingProfileModal from './EditNamingProfileModal';
import { useDeleteNamingProfile } from './useNamingProfiles';

interface NamingProfileProps {
  id: number;
  name: string;
  isDefault: boolean;
  renameEpisodes: boolean;
  onCloneNamingProfilePress: (id: number) => void;
}

function NamingProfile({
  id,
  name,
  isDefault,
  renameEpisodes,
  onCloneNamingProfilePress,
}: NamingProfileProps) {
  const { deleteNamingProfile, isDeleting } = useDeleteNamingProfile(id);

  const [isEditModalOpen, setIsEditModalOpen] = useState(false);
  const [isDeleteModalOpen, setIsDeleteModalOpen] = useState(false);

  const handleEditPress = useCallback(() => {
    setIsEditModalOpen(true);
  }, []);

  const handleEditModalClose = useCallback(() => {
    setIsEditModalOpen(false);
  }, []);

  const handleDeletePress = useCallback(() => {
    setIsEditModalOpen(false);
    setIsDeleteModalOpen(true);
  }, []);

  const handleDeleteModalClose = useCallback(() => {
    setIsDeleteModalOpen(false);
  }, []);

  const handleConfirmDelete = useCallback(() => {
    deleteNamingProfile();
  }, [deleteNamingProfile]);

  const handleClonePress = useCallback(() => {
    onCloneNamingProfilePress(id);
  }, [id, onCloneNamingProfilePress]);

  return (
    <SettingsCard
      name={name}
      aria-label={translate('EditNamingProfileName', { name })}
      actions={
        <SettingsCardAction
          title={translate('CloneProfile')}
          aria-label={translate('CloneProfile')}
          name={icons.CLONE}
          onPress={handleClonePress}
        />
      }
      onPress={handleEditPress}
    >
      <SettingsCardStatus
        dot={renameEpisodes ? 'active' : undefined}
        segments={[
          translate(renameEpisodes ? 'RenameEpisodes' : 'RenameEpisodesOff'),
          isDefault ? (
            <Label key="default">{translate('Default')}</Label>
          ) : null,
        ]}
      />

      <EditNamingProfileModal
        id={id}
        isOpen={isEditModalOpen}
        onModalClose={handleEditModalClose}
        onDeleteNamingProfilePress={handleDeletePress}
      />

      <ConfirmModal
        isOpen={isDeleteModalOpen}
        kind={kinds.DANGER}
        title={translate('DeleteNamingProfile')}
        message={translate('DeleteNamingProfileMessageText', { name })}
        confirmLabel={translate('Delete')}
        isSpinning={isDeleting}
        onConfirm={handleConfirmDelete}
        onCancel={handleDeleteModalClose}
      />
    </SettingsCard>
  );
}

export default NamingProfile;
