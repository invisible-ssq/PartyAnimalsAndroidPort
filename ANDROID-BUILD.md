# Party Animals Demo — сборка APK для Android (ARM64) через GitHub Actions

## Как это устроено
- `Assets/Assembly-CSharp/` — декомпилированный исходник (Mono, Unity 2019.4).
- `Assets/Scripts/TouchGamepad.cs` — виртуальный джойстик (тоUCH-зона левый-низ) + кнопки (правый-низ, OnGUI). Читает `Input.touches`.
- `Assets/Scripts/TouchGamepadAutoAttacher.cs` — спавнит объект с TouchGamepad через `RuntimeInitializeOnLoadMethod` (без правки YAML сцен).
- `Assets/Assembly-CSharp/Character/MainController.cs` — патч `GetInputData()`: `moveValue += touch`, `inputData.X = player.GetButton(id) || touch.X`.
- `Assets/Plugins/Editor/AndroidBuildSetup.cs` — в CI принудительно включает Android + IL2CPP + ARM64 (не попадает в APK).

## Ввод — где он живёт
- Реиверд: `ReInput.players.GetPlayer(localId)` (Rewired 1.x из `Assets/Plugins/*.dll`, конфигурация в baks).
- Оси: `Player.GetAxis(0/1)` = move, `GetAxis(65/66)` = lobby selection.
- Кнопки: `GetButton(2)=Jump, 3=Punch, 4=Headbutt, 5=Kick, 6=Run, 9=Grab, 73=mouseAction`.
- Слук: `CharacterInputPlayer` → `MainController.InputData`. Патчим верхний слук.

## Подводные камни
1. **Сцены `levelN.unity` — бинарные UnityFS-бандлы**, не YAML. AssetRipper их не распечатывает в читабельные .unity.
   - Вариант A: собрать с новым пустым стартовым YAML-сценом + `Bootstrap`-скрипт, который загружает оригинальные бандлы из `StreamingAssets`.
   - Вариант B: копнуть бандлы напрямую и `LoadScene` по имени через `AssetBundle.Load()` — но нужен правильный `BuildPlayerSceneList` / scene hash. Самый надёжный путь — Variant A.
2. **StreamingAssets (~2.5 ГБ)** — весь контент игры лежит в оригинальной сборке. Нужно скопировать `StreamingAssets` и `Resources` из оригинального билда в `Assets/` порта (иначе игра стартует, но уровней нет).
3. **IL2CPP на 2019.4.0f1** — CI скачает 2019.4.36f1 (или любую 2019.4.x) — бинарно совместимо. IL2CPP-компиляция тяжёлая: жди 20–40 мин на GitHub Actions.
4. **Rewired** — 118 DLL в `Assets/Plugins` уже включают `DesperateDevs.dll` (Rewired). Не добавляй вторую копию Rewired из NuGet/Asset Store — будет конфликт типов.
5. **Двойной Assembly-CSharp** — оригинальный DLL удалён; если в `Assets/Plugins` найдётся `Assembly-CSharp*.dll`, удали, иначе дубликаты типов.
6. **Steam/Net** — `SteamManager.cs` в `Assets/Scripts` уже зашит (нет ошибки "Steam offline"). Серверы-хосты в демо могут быть недоступны — игра в локальном режиме.
7. **RAM/перф** — IL2CPP + 12 ГБ ОПы: на Snapdragon 7 Gen 4 (12 ГБ) с 600x800 ~3-4 fps, 480x640 лучше. Не запускай на 1080x1440.

## Пошаговый план (телефон → APK)
### Шаг 1: Собрать репо
```bash
# в Termux
cd "/storage/emulated/0/Download/Party Animals Demo Android Port"
# если нет StreamingAssets — скопировать из оригинальной сборки:
cp -r /storage/emulated/0/Download/PartyAnimalsDemo/StreamingAssets ./Assets/StreamingAssets 2>/dev/null || true
git init && git add -A && git commit -m "Party Animals Demo Android Port (source)"
```
### Шаг 2: GitHub
1. github.com/new — репо `party-animals-android-port`, private, без default file.
2. Push из Termux: `git remote add origin git@github.com:USER/repo.git && git push -u origin main`.

### Шаг 3: Секреты
- Настройки GitHub (personal): `Settings → Developer settings` → токены или просто аккаунт.
- В репо: `Settings → Secrets and variables → Actions` → добавить:
  - `UNL_USERNAME`, `UNL_PASSWORD`, `UNL_EMAIL` — аккаунт Unity Personal (для активации лицензии в CI).

### Шаг 4: Запуск сборки
- В репо: `Actions` → `Build Party Animals Demo APK` → `Run workflow`.
- Ждать ~30-40 мин. На выходе: артефакт `PartyAnimalsDemo-APK` → скачать `.apk`.

### Шаг 5: Установка
- APK: `adb install` не нужен — просто перенести файл на телефон и открыть (разрешить "неизвестные источники").
- Если 64-bit APK: `arm64-v8a` уже в составе.

## После первого запуска
1. Если стартует в меню — всё ок. Кнопки джойстика появятся в левом нижнем углу.
2. Если "No scenes" — сцены не загрузились; добавить `Bootstrap`-сцену (см. пункт 1 подводных камней).
3. Если краш на "Steam" — проверить, что `SteamManager.cs` зашит, а не оригинальный.

