# Индекс файлов репозитория

> Сводный навигационный индекс. Это не полный рекурсивный перечень файлов; для актуального полного дерева используйте GitHub. Локальный дополнительный справочник `Reference_Local/7dtd_ui_data/` не входит в Git.

```text
PowerStones-7DTD/
  .editorconfig
  .gitattributes
  .github/workflows/validate.yml
  .gitignore
  README.md
  CHANGELOG.md
  PUBLISH_TO_GITHUB.md
  AI/
    AI_START_HERE.md
    API_REFERENCE_INDEX.md
    ARCHITECTURE.md
    CURRENT_STATUS.md
    DECISIONS.md
    FILE_INDEX.md
    LOCAL_REFERENCE_SETUP.md
    MODDING_RULES.md
    PROJECT_CONTEXT.md
    SYSTEMS_INDEX.md
    TESTING.md
    WORKFLOW.md
    Archive/
  7dtd_kit/
    README.md
    FINDINGS.md
    00_ATLAS.md
    console.xlsx
    console_commands.csv
    Config/
    src/
    7dtd_atlas/
      01_XML_CONFIG.md
      02_REGISTRIES.md
      03_SUBSYSTEMS.md
      04_DOMAINS/
      05_ENUMS.md
      06_KEY_API.md
      07_CONSOLE_COMMANDS.md
      INDEX_types.tsv
      INDEX_members.tsv
      INDEX_xml_names.tsv
  Mod/
    ModInfo.xml
    PowerStones.dll
    Config/
      XUi_InGame/windows.xml   (пустая заглушка; карточка XUi не используется)
    UIAtlases/ItemIconAtlas/
  Source/
    PowerStones.csproj
    Commands/
    Generation/
    Patches/
    Runtime/
  Scripts/
    COMMIT_DEV.ps1
    package_mod.py
    publish_to_github.ps1
    validate_project.py
  Tests/
    Fixtures/
  Tools/
    Tests/
    gen_buffs.py
```

## Назначение основных корневых папок

- `7dtd_kit/` — публично доступный read-only справочник базовой игры; по его README набор относится к 7 Days to Die 3.50 (build 16). Проверяйте совместимость с фактическим build владельца.
- `AI/` — инструкции, контекст, архитектура, статус и рабочий процесс ИИ.
- `Mod/` — только runtime-пакет PowerStones для установки в игру.
- `Source/` — исходный код самого PowerStones.
- `Scripts/`, `Tools/`, `Tests/` — разработка, проверки, генерация и тестовые данные.

Внутри `7dtd_kit/` есть два файла с одинаковым содержимым и Git blob SHA: `00_ATLAS.md` и `7dtd_atlas/00_ATLAS.md`. Оба пути сохранены; не удаляйте один из них без отдельной проверки зависимостей.

См. `AI/AI_START_HERE.md` для порядка чтения и `AI/LOCAL_REFERENCE_SETUP.md` для правил доступа к справочникам.
