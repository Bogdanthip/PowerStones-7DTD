# 7 Days to Die 3.50 (build 16): справочник для моддинга

Справочник хранится в корне публичного репозитория PowerStones: [`7dtd_kit/`](https://github.com/Thip-s-Devs/PowerStones-7DTD/tree/main/7dtd_kit). ИИ, который может читать репозиторий, должен обращаться к этим файлам напрямую; повторно прикреплять весь архив к каждому чату не требуется.

| Что | Где |
|---|---|
| C#-исходники Assembly-CSharp.dll (ilspycmd) | `src/` |
| XML игры (копия `Data\Config`) | `Config/` |
| Проверенные выводы | `FINDINGS.md` |
| Консольные команды | `console_commands.csv` |

## Как работать (для ИИ)
- Сначала прочитать `FINDINGS.md`, дальше искать по `src/` и `Config/`. Интернет не нужен.
- Отделять то, что видно в коде, от догадок. В игре выводы не проверялись.
- В `src/` только Assembly-CSharp: `LogLibrary`, `Assembly-CSharp-firstpass` и Unity сюда не входят.
- Ассетов (модели, префабы, значения из инспектора Unity) здесь нет.

## После обновления игры (PowerShell)
```powershell
$g = "D:\Steam\steamapps\common\7 Days To Die"
$m = "$g\7DaysToDie_Data\Managed"
$out = "$HOME\Desktop\7dtd_src"
if (Test-Path $out) { Remove-Item $out -Recurse }
ilspycmd -p -o $out -r $m "$m\Assembly-CSharp.dll"
Compress-Archive -Path $out -DestinationPath "$out.zip" -Force
Compress-Archive -Path "$g\Data\Config" -DestinationPath "$HOME\Desktop\7dtd_config.zip" -Force
```
Не щёлкать мышью внутри окна PowerShell, пока команды работают: вывод встанет на паузу.
