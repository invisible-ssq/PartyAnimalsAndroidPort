# Party Animals Demo — Android Port (Unity Project)

Unity 2019.4.0f1, .NET Standard 2.0 / IL2CPP.

## С чего начать
1. Установить Unity 2019.4.0f1 (или откроется автоимпорт).
2. Open this folder in Unity Hub.
3. Импорт займёт время — в проекте ассеты + 119 плагинов (Assembly-CSharp, bolt, A* Pathfinding и т.д. из Assets/Plugins).

## Ключевые скрипты
- Assets/Scripts/SteamManager.cs — обход Steam API (Initialized = true), спавн 2 ботов (Crocodile, Nemo).
- Assets/Scripts/MenuSceneLoader.cs — принудительный LAN-режим без логина.
- Assets/Scripts/GlobalPatches.cs — заготовка под Harmony-патчи.

## Сборка под Android
- Build Settings -> Switch Platform: Android
- Scripting Backend: IL2CPP
- Target API Level: 28+
- Build And Run / Build APK

## Примечания
- .meta файлы отсутствуют — Unity сгенерирует GUID заново.
- Сцены (.unity/.prefab) в исходнике не найдены — они были бинарными в бандле;
  при запуске Unity создаст пустую иерархию, подключи SteamManager/MenuSceneLoader в пустую сцену
  (или используй Library из исходного билда, если нужен полный импорт).
