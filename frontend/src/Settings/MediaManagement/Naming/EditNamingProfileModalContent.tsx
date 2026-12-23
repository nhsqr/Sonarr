import React, { useCallback, useEffect, useMemo, useState } from 'react';
import Alert from 'Components/Alert';
import Form from 'Components/Form/Form';
import FormInput from 'Components/Form/FormInput';
import FormInputButton from 'Components/Form/FormInputButton';
import FormInputHelpText from 'Components/Form/FormInputHelpText';
import FormLabel from 'Components/Form/FormLabel';
import FormRow from 'Components/Form/FormRow';
import { EnhancedSelectInputValue } from 'Components/Form/Select/EnhancedSelectInput';
import Icon from 'Components/Icon';
import Button from 'Components/Link/Button';
import SpinnerErrorButton from 'Components/Link/SpinnerErrorButton';
import LoadingIndicator from 'Components/Loading/LoadingIndicator';
import ModalBody from 'Components/Modal/ModalBody';
import ModalContent from 'Components/Modal/ModalContent';
import ModalFooter from 'Components/Modal/ModalFooter';
import ModalHeader from 'Components/Modal/ModalHeader';
import Popover from 'Components/Tooltip/Popover';
import useDebounce from 'Helpers/Hooks/useDebounce';
import useModalOpenState from 'Helpers/Hooks/useModalOpenState';
import usePrevious from 'Helpers/Hooks/usePrevious';
import { icons, inputTypes, kinds, sizes } from 'Helpers/Props';
import { InputChanged } from 'typings/inputs';
import translate from 'Utilities/String/translate';
import NamingModal, { NamingModalOptions } from './NamingModal';
import useNamingProfileInUse from './useNamingProfileInUse';
import {
  NamingProfileModel,
  useManageNamingProfile,
  useNamingProfileExamples,
} from './useNamingProfiles';
import styles from './EditNamingProfileModalContent.module.css';
import namingStyles from './Naming.module.css';

interface EditNamingProfileModalContentProps {
  id?: number;
  cloneId?: number;
  onDeleteNamingProfilePress?: () => void;
  onModalClose: () => void;
}

function EditNamingProfileModalContent({
  id,
  cloneId,
  onDeleteNamingProfilePress,
  onModalClose,
}: EditNamingProfileModalContentProps) {
  const {
    item,
    isSaving,
    saveError,
    isSchemaLoading,
    isSchemaFetched,
    schemaError,
    updateValue,
    saveProvider,
    validationErrors,
    validationWarnings,
  } = useManageNamingProfile(id, cloneId);

  const wasSaving = usePrevious(isSaving);
  const { seriesCount, importListCount } = useNamingProfileInUse(id);
  const isDefault = !!item.isDefault?.value;
  const isInUse = isDefault || seriesCount !== 0 || importListCount !== 0;

  const exampleSettings = useMemo(() => {
    return {
      id: item.id?.value ?? 0,
      name: item.name?.value,
      isDefault: item.isDefault?.value,
      renameEpisodes: item.renameEpisodes?.value,
      replaceIllegalCharacters: item.replaceIllegalCharacters?.value,
      colonReplacementFormat: item.colonReplacementFormat?.value,
      customColonReplacementFormat: item.customColonReplacementFormat?.value,
      multiEpisodeStyle: item.multiEpisodeStyle?.value,
      standardEpisodeFormat: item.standardEpisodeFormat?.value,
      dailyEpisodeFormat: item.dailyEpisodeFormat?.value,
      animeEpisodeFormat: item.animeEpisodeFormat?.value,
      seriesFolderFormat: item.seriesFolderFormat?.value,
      seasonFolderFormat: item.seasonFolderFormat?.value,
      specialsFolderFormat: item.specialsFolderFormat?.value,
    } as NamingProfileModel;
  }, [item]);

  const debouncedSettings = useDebounce(exampleSettings, 300);
  const { examples } = useNamingProfileExamples(
    debouncedSettings.standardEpisodeFormat ? debouncedSettings : undefined
  );
  const examplesPopulated = !!examples;

  const [isNamingModalOpen, setNamingModalOpen, setNamingModalClosed] =
    useModalOpenState(false);
  const [namingModalOptions, setNamingModalOptions] =
    useState<NamingModalOptions | null>(null);

  const handleInputChange = useCallback(
    ({ name, value }: InputChanged) => {
      // @ts-expect-error - change is not yet typed
      updateValue(name, value);
    },
    [updateValue]
  );

  const handleSavePress = useCallback(() => {
    saveProvider();
  }, [saveProvider]);

  const handleStandardNamingModalOpenClick = useCallback(() => {
    setNamingModalOpen();
    setNamingModalOptions({
      name: 'standardEpisodeFormat',
      season: true,
      episode: true,
      additional: true,
    });
  }, [setNamingModalOpen]);

  const handleDailyNamingModalOpenClick = useCallback(() => {
    setNamingModalOpen();
    setNamingModalOptions({
      name: 'dailyEpisodeFormat',
      season: true,
      episode: true,
      daily: true,
      additional: true,
    });
  }, [setNamingModalOpen]);

  const handleAnimeNamingModalOpenClick = useCallback(() => {
    setNamingModalOpen();
    setNamingModalOptions({
      name: 'animeEpisodeFormat',
      season: true,
      episode: true,
      anime: true,
      additional: true,
    });
  }, [setNamingModalOpen]);

  const handleSeriesFolderNamingModalOpenClick = useCallback(() => {
    setNamingModalOpen();
    setNamingModalOptions({
      name: 'seriesFolderFormat',
    });
  }, [setNamingModalOpen]);

  const handleSeasonFolderNamingModalOpenClick = useCallback(() => {
    setNamingModalOpen();
    setNamingModalOptions({
      name: 'seasonFolderFormat',
      season: true,
      seasonTitle: true,
    });
  }, [setNamingModalOpen]);

  const handleSpecialsFolderNamingModalOpenClick = useCallback(() => {
    setNamingModalOpen();
    setNamingModalOptions({
      name: 'specialsFolderFormat',
      season: true,
      seasonTitle: true,
    });
  }, [setNamingModalOpen]);

  useEffect(() => {
    if (wasSaving && !isSaving && !saveError) {
      onModalClose();
    }
  }, [isSaving, wasSaving, saveError, onModalClose]);

  const renameEpisodes = !!item.renameEpisodes?.value;
  const replaceIllegalCharacters = !!item.replaceIllegalCharacters?.value;

  const multiEpisodeStyleOptions: EnhancedSelectInputValue<number>[] = [
    { key: 0, value: translate('Extend'), hint: 'S01E01-02-03' },
    { key: 1, value: translate('Duplicate'), hint: 'S01E01.S01E02' },
    { key: 2, value: translate('Repeat'), hint: 'S01E01E02E03' },
    { key: 3, value: translate('Scene'), hint: 'S01E01-E02-E03' },
    { key: 4, value: translate('Range'), hint: 'S01E01-03' },
    { key: 5, value: translate('PrefixedRange'), hint: 'S01E01-E03' },
  ];

  const colonReplacementOptions: EnhancedSelectInputValue<number>[] = [
    { key: 0, value: translate('Delete') },
    { key: 1, value: translate('ReplaceWithDash') },
    { key: 2, value: translate('ReplaceWithSpaceDash') },
    { key: 3, value: translate('ReplaceWithSpaceDashSpace') },
    {
      key: 4,
      value: translate('SmartReplace'),
      hint: translate('SmartReplaceHint'),
    },
    {
      key: 5,
      value: translate('Custom'),
      hint: translate('CustomColonReplacementFormatHint'),
    },
  ];

  const standardEpisodeFormatHelpTexts = [];
  const standardEpisodeFormatErrors = [];
  const dailyEpisodeFormatHelpTexts = [];
  const dailyEpisodeFormatErrors = [];
  const animeEpisodeFormatHelpTexts = [];
  const animeEpisodeFormatErrors = [];
  const seriesFolderFormatHelpTexts = [];
  const seriesFolderFormatErrors = [];
  const seasonFolderFormatHelpTexts = [];
  const seasonFolderFormatErrors = [];
  const specialsFolderFormatHelpTexts = [];
  const specialsFolderFormatErrors = [];

  if (examplesPopulated) {
    if (examples.singleEpisodeExample) {
      standardEpisodeFormatHelpTexts.push(
        `${translate('SingleEpisode')}: ${examples.singleEpisodeExample}`
      );
    } else {
      standardEpisodeFormatErrors.push({
        message: translate('SingleEpisodeInvalidFormat'),
      });
    }

    if (examples.multiEpisodeExample) {
      standardEpisodeFormatHelpTexts.push(
        `${translate('MultiEpisode')}: ${examples.multiEpisodeExample}`
      );
    } else {
      standardEpisodeFormatErrors.push({
        message: translate('MultiEpisodeInvalidFormat'),
      });
    }

    if (examples.dailyEpisodeExample) {
      dailyEpisodeFormatHelpTexts.push(
        `${translate('Example')}: ${examples.dailyEpisodeExample}`
      );
    } else {
      dailyEpisodeFormatErrors.push({ message: translate('InvalidFormat') });
    }

    if (examples.animeEpisodeExample) {
      animeEpisodeFormatHelpTexts.push(
        `${translate('SingleEpisode')}: ${examples.animeEpisodeExample}`
      );
    } else {
      animeEpisodeFormatErrors.push({
        message: translate('SingleEpisodeInvalidFormat'),
      });
    }

    if (examples.animeMultiEpisodeExample) {
      animeEpisodeFormatHelpTexts.push(
        `${translate('MultiEpisode')}: ${examples.animeMultiEpisodeExample}`
      );
    } else {
      animeEpisodeFormatErrors.push({
        message: translate('MultiEpisodeInvalidFormat'),
      });
    }

    if (examples.seriesFolderExample) {
      seriesFolderFormatHelpTexts.push(
        `${translate('Example')}: ${examples.seriesFolderExample}`
      );
    } else {
      seriesFolderFormatErrors.push({ message: translate('InvalidFormat') });
    }

    if (examples.seasonFolderExample) {
      seasonFolderFormatHelpTexts.push(
        `${translate('Example')}: ${examples.seasonFolderExample}`
      );
    } else {
      seasonFolderFormatErrors.push({ message: translate('InvalidFormat') });
    }

    if (examples.specialsFolderExample) {
      specialsFolderFormatHelpTexts.push(
        `${translate('Example')}: ${examples.specialsFolderExample}`
      );
    } else {
      specialsFolderFormatErrors.push({ message: translate('InvalidFormat') });
    }
  }

  const showForm = id ? !!item.name : isSchemaFetched && !isSchemaLoading;

  return (
    <ModalContent onModalClose={onModalClose}>
      <ModalHeader>
        {id ? translate('EditNamingProfile') : translate('AddNamingProfile')}
      </ModalHeader>

      <ModalBody>
        {isSchemaLoading ? <LoadingIndicator /> : null}

        {!isSchemaLoading && schemaError ? (
          <Alert kind={kinds.DANGER}>
            {translate('NamingProfilesLoadError')}
          </Alert>
        ) : null}

        {showForm && !schemaError ? (
          <Form
            validationErrors={validationErrors}
            validationWarnings={validationWarnings}
          >
            <FormRow size={sizes.MEDIUM}>
              <FormLabel>{translate('Name')}</FormLabel>
              <FormInput
                type={inputTypes.TEXT}
                name="name"
                onChange={handleInputChange}
                {...item.name}
              />
            </FormRow>

            <FormRow size={sizes.MEDIUM}>
              <FormLabel>{translate('DefaultNamingProfile')}</FormLabel>
              <FormInputHelpText
                text={translate('DefaultNamingProfileHelpText')}
              />
              <FormInput
                type={inputTypes.CHECK}
                name="isDefault"
                isDisabled={isDefault}
                onChange={handleInputChange}
                {...item.isDefault}
              />
            </FormRow>

            <FormRow size={sizes.MEDIUM}>
              <FormLabel>{translate('RenameEpisodes')}</FormLabel>
              <FormInputHelpText text={translate('RenameEpisodesHelpText')} />
              <FormInput
                type={inputTypes.CHECK}
                name="renameEpisodes"
                onChange={handleInputChange}
                {...item.renameEpisodes}
              />
            </FormRow>

            <FormRow size={sizes.MEDIUM}>
              <FormLabel>{translate('ReplaceIllegalCharacters')}</FormLabel>
              <FormInputHelpText
                text={translate('ReplaceIllegalCharactersHelpText')}
              />
              <FormInput
                type={inputTypes.CHECK}
                name="replaceIllegalCharacters"
                onChange={handleInputChange}
                {...item.replaceIllegalCharacters}
              />
            </FormRow>

            {replaceIllegalCharacters ? (
              <FormRow size={sizes.MEDIUM}>
                <FormLabel>{translate('ColonReplacement')}</FormLabel>
                <FormInputHelpText
                  text={translate('ColonReplacementFormatHelpText')}
                />
                <FormInput
                  type={inputTypes.SELECT}
                  name="colonReplacementFormat"
                  values={colonReplacementOptions}
                  onChange={handleInputChange}
                  {...item.colonReplacementFormat}
                />
              </FormRow>
            ) : null}

            {replaceIllegalCharacters &&
            item.colonReplacementFormat?.value === 5 ? (
              <FormRow size={sizes.MEDIUM}>
                <FormLabel>{translate('CustomColonReplacement')}</FormLabel>
                <FormInputHelpText
                  text={translate('CustomColonReplacementFormatHelpText')}
                />
                <FormInput
                  type={inputTypes.TEXT}
                  name="customColonReplacementFormat"
                  onChange={handleInputChange}
                  {...item.customColonReplacementFormat}
                />
              </FormRow>
            ) : null}

            {renameEpisodes ? (
              <>
                <FormRow size={sizes.LARGE}>
                  <FormLabel>{translate('StandardEpisodeFormat')}</FormLabel>

                  {standardEpisodeFormatHelpTexts.map((text, index) => (
                    <FormInputHelpText key={index} text={text} />
                  ))}

                  <FormInput
                    inputClassName={namingStyles.namingInput}
                    type={inputTypes.TEXT}
                    name="standardEpisodeFormat"
                    buttons={
                      <FormInputButton
                        onPress={handleStandardNamingModalOpenClick}
                      >
                        ?
                      </FormInputButton>
                    }
                    onChange={handleInputChange}
                    {...item.standardEpisodeFormat}
                    errors={[
                      ...standardEpisodeFormatErrors,
                      ...(item.standardEpisodeFormat?.errors ?? []),
                    ]}
                  />
                </FormRow>

                <FormRow size={sizes.LARGE}>
                  <FormLabel>{translate('DailyEpisodeFormat')}</FormLabel>

                  {dailyEpisodeFormatHelpTexts.map((text, index) => (
                    <FormInputHelpText key={index} text={text} />
                  ))}

                  <FormInput
                    inputClassName={namingStyles.namingInput}
                    type={inputTypes.TEXT}
                    name="dailyEpisodeFormat"
                    buttons={
                      <FormInputButton
                        onPress={handleDailyNamingModalOpenClick}
                      >
                        ?
                      </FormInputButton>
                    }
                    onChange={handleInputChange}
                    {...item.dailyEpisodeFormat}
                    errors={[
                      ...dailyEpisodeFormatErrors,
                      ...(item.dailyEpisodeFormat?.errors ?? []),
                    ]}
                  />
                </FormRow>

                <FormRow size={sizes.LARGE}>
                  <FormLabel>{translate('AnimeEpisodeFormat')}</FormLabel>

                  {animeEpisodeFormatHelpTexts.map((text, index) => (
                    <FormInputHelpText key={index} text={text} />
                  ))}

                  <FormInput
                    inputClassName={namingStyles.namingInput}
                    type={inputTypes.TEXT}
                    name="animeEpisodeFormat"
                    buttons={
                      <FormInputButton
                        onPress={handleAnimeNamingModalOpenClick}
                      >
                        ?
                      </FormInputButton>
                    }
                    onChange={handleInputChange}
                    {...item.animeEpisodeFormat}
                    errors={[
                      ...animeEpisodeFormatErrors,
                      ...(item.animeEpisodeFormat?.errors ?? []),
                    ]}
                  />
                </FormRow>
              </>
            ) : null}

            <FormRow size={sizes.MEDIUM}>
              <FormLabel>{translate('SeriesFolderFormat')}</FormLabel>
              <FormInputHelpText
                text={translate('SeriesFolderFormatHelpText')}
              />
              {seriesFolderFormatHelpTexts.map((text, index) => (
                <FormInputHelpText key={index} text={text} />
              ))}
              <FormInput
                inputClassName={namingStyles.namingInput}
                type={inputTypes.TEXT}
                name="seriesFolderFormat"
                buttons={
                  <FormInputButton
                    onPress={handleSeriesFolderNamingModalOpenClick}
                  >
                    ?
                  </FormInputButton>
                }
                onChange={handleInputChange}
                {...item.seriesFolderFormat}
                errors={[
                  ...seriesFolderFormatErrors,
                  ...(item.seriesFolderFormat?.errors ?? []),
                ]}
              />
            </FormRow>

            <FormRow size={sizes.MEDIUM}>
              <FormLabel>{translate('SeasonFolderFormat')}</FormLabel>
              {seasonFolderFormatHelpTexts.map((text, index) => (
                <FormInputHelpText key={index} text={text} />
              ))}
              <FormInput
                inputClassName={namingStyles.namingInput}
                type={inputTypes.TEXT}
                name="seasonFolderFormat"
                buttons={
                  <FormInputButton
                    onPress={handleSeasonFolderNamingModalOpenClick}
                  >
                    ?
                  </FormInputButton>
                }
                onChange={handleInputChange}
                {...item.seasonFolderFormat}
                errors={[
                  ...seasonFolderFormatErrors,
                  ...(item.seasonFolderFormat?.errors ?? []),
                ]}
              />
            </FormRow>

            <FormRow size={sizes.MEDIUM}>
              <FormLabel>{translate('SpecialsFolderFormat')}</FormLabel>
              {specialsFolderFormatHelpTexts.map((text, index) => (
                <FormInputHelpText key={index} text={text} />
              ))}
              <FormInput
                inputClassName={namingStyles.namingInput}
                type={inputTypes.TEXT}
                name="specialsFolderFormat"
                buttons={
                  <FormInputButton
                    onPress={handleSpecialsFolderNamingModalOpenClick}
                  >
                    ?
                  </FormInputButton>
                }
                onChange={handleInputChange}
                {...item.specialsFolderFormat}
                errors={[
                  ...specialsFolderFormatErrors,
                  ...(item.specialsFolderFormat?.errors ?? []),
                ]}
              />
            </FormRow>

            <FormRow size={sizes.MEDIUM}>
              <FormLabel>{translate('MultiEpisodeStyle')}</FormLabel>
              <FormInput
                type={inputTypes.SELECT}
                name="multiEpisodeStyle"
                values={multiEpisodeStyleOptions}
                onChange={handleInputChange}
                {...item.multiEpisodeStyle}
              />
            </FormRow>

            {namingModalOptions ? (
              <NamingModal
                isOpen={isNamingModalOpen}
                {...namingModalOptions}
                value={
                  item[namingModalOptions.name as keyof NamingProfileModel]
                    ?.value as string
                }
                onInputChange={handleInputChange}
                onModalClose={setNamingModalClosed}
              />
            ) : null}
          </Form>
        ) : null}
      </ModalBody>

      <ModalFooter>
        {id ? (
          <div
            className={styles.deleteButtonContainer}
            title={
              isInUse ? translate('NamingProfileInUseSeriesList') : undefined
            }
          >
            <Button
              kind={kinds.DANGER}
              isDisabled={isInUse}
              onPress={onDeleteNamingProfilePress}
            >
              {translate('Delete')}
            </Button>

            {isInUse ? (
              <Popover
                title={translate('NamingProfileUsage')}
                body={
                  <div>
                    {isDefault ? (
                      <div>{translate('NamingProfileIsDefault')}</div>
                    ) : null}
                    {seriesCount ? (
                      <div>
                        {translate('NamingProfileUsedInCountSeries', {
                          count: seriesCount,
                        })}
                      </div>
                    ) : null}
                    {importListCount ? (
                      <div>
                        {translate('NamingProfileUsedInCountImportLists', {
                          count: importListCount,
                        })}
                      </div>
                    ) : null}
                  </div>
                }
                anchor={
                  <Icon
                    className={styles.deleteButtonInfoIcon}
                    name={icons.INFO}
                  />
                }
              />
            ) : null}
          </div>
        ) : null}

        <Button onPress={onModalClose}>{translate('Cancel')}</Button>

        <SpinnerErrorButton
          isSpinning={isSaving}
          error={saveError}
          onPress={handleSavePress}
        >
          {translate('Save')}
        </SpinnerErrorButton>
      </ModalFooter>
    </ModalContent>
  );
}

export default EditNamingProfileModalContent;
