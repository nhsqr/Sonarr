import React from 'react';
import Modal from 'Components/Modal/Modal';
import { sizes } from 'Helpers/Props';
import EditNamingProfileModalContent from './EditNamingProfileModalContent';

interface EditNamingProfileModalProps {
  id?: number;
  cloneId?: number;
  isOpen: boolean;
  onDeleteNamingProfilePress?: () => void;
  onModalClose: () => void;
}

function EditNamingProfileModal({
  id,
  cloneId,
  isOpen,
  onDeleteNamingProfilePress,
  onModalClose,
}: EditNamingProfileModalProps) {
  return (
    <Modal isOpen={isOpen} size={sizes.LARGE} onModalClose={onModalClose}>
      <EditNamingProfileModalContent
        id={id}
        cloneId={cloneId}
        onDeleteNamingProfilePress={onDeleteNamingProfilePress}
        onModalClose={onModalClose}
      />
    </Modal>
  );
}

export default EditNamingProfileModal;
