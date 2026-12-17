# Работа с приватным репозиторием PowerStones

Репозиторий уже создан: `https://github.com/Thip-s-Devs/PowerStones-7DTD`. Его нужно оставить **Private**. Не создавайте второй репозиторий и не переключайте текущий в Public.

## Куда поместить 7dtd_kit

Папка должна находиться непосредственно в корне рабочей копии, рядом с `AI/`, `Mod/` и `Source/`:

```text
PowerStones-7DTD/
├── 7dtd_kit/
├── AI/
├── Mod/
├── Source/
└── ...
```

Скопируйте саму папку `7dtd_kit` (не только её содержимое) в это место. Внутренние файлы должны лежать сразу под `7dtd_kit/`; не создавайте `7dtd_kit/7dtd_kit/`. Не помещайте набор в `Reference_Local/`, `Mod/` или `Source/`.

## Добавление в Git

В локальном клоне выберите `main` — именно в этой ветке подготовлены правила и документация:

```powershell
git switch main
git status --short -- 7dtd_kit
git add 7dtd_kit/
git diff --cached --stat
git commit -m "Add private 7DTD reference kit"
git push origin main
```

Перед коммитом проверьте `git diff --cached --stat` и список staged-файлов: должны добавляться только файлы `7dtd_kit/`, без изменений в `Mod/` или `Source/`. Корневая `7dtd_kit/` специально больше не исключается через `.gitignore`. `Reference_Local/` и `7dtd_ui_data/` по-прежнему остаются локальными исключениями.

Если репозитория ещё нет на компьютере, клонируйте существующую ветку:

```powershell
git clone --branch main https://github.com/Thip-s-Devs/PowerStones-7DTD.git
```

## Архив для игроков

Для распространения мода запускайте из корня:

```powershell
python Scripts/package_mod.py
```

Скрипт создаёт `dist/PowerStones.zip` только из `Mod/`. Не публикуйте ZIP всего репозитория и не копируйте `7dtd_kit/` в игровую папку мода. Проверка скрипта упаковки показала, что он обходит только `Mod.rglob("*")`; исходники и справочники из корня в release archive не включаются.
