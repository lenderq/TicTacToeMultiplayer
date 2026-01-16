# Multiplayer Tic-Tac-Toe (Unity Relay)

<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/bc45cdd7-a940-4561-b01f-a644a9f80342" />
<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/a1bd6b5d-cf0e-4f83-8fc3-ab52b684d08a" />
<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/f03c6864-ad3f-4e95-9985-3772fba85895" />
<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/5c1a0e1f-382d-453a-81d5-9a42444e4f8e" />

## Описание проекта

**Multiplayer Tic-Tac-Toe** — это сетевая реализация классической игры "Крестики-нолики", построенная на базе **Unity Netcode for GameObjects (NGO)**. Проект демонстрирует работу с сервер-авторитарной логикой, синхронизацию переменных (`NetworkVariable`) и подключение игроков через интернет с использованием **Unity Relay** (без необходимости проброса портов/IP).

**Скачать релиз**: [Releases](https://github.com/lenderq/TicTacToeMultiplayer/releases/tag/1.0)

## Ключевые возможности

- **Онлайн мультиплеер**: Подключение двух игроков через интернет с использованием Join Code (Unity Relay).
- **Синхронизация состояния**:
  - Полная синхронизация ходов и игрового поля через сервер.
  - Репликация счета и индикаторов текущего хода.
- **Игровой цикл**:
  - Определение победителя (горизонталь, вертикаль, диагонали).
  - Обработка ничьей и система реваншей (Rematch).
  - Визуализация победной линии.
- **Интерфейс (UI)**:
  - Меню подключения (Host/Client с вводом кода).
  - Динамическое отображение статуса "You Win/Lose".
  - Индикаторы "Ваш ход" (стрелки).

## Техническая реализация

- **GameManager**: Центральный NetworkBehaviour, управляющий логикой на сервере. Использует `NetworkVariable` для хранения текущего игрока и счета. Реализует RPC (`ServerRpc` / `ClientRpc`) для обработки кликов и событий победы.
- **Unity Relay Integration**: Скрипт `TestRelay` обрабатывает асинхронную авторизацию (`AuthenticationService`) и создание/подключение к аллокациям Relay.
- **GameVisualManager**: Отвечает за спавн визуальных префабов (крестики, нолики, линии) на клиентах.
- **Grid System**: Система координат для маппинга кликов мыши в ячейки игрового поля.

## Установка и запуск

1. **Скачивание билда**:
   Перейдите в раздел [Releases](https://github.com/lenderq/TicTacToeMultiplayer/releases/tag/1.0) и скачайте актуальную версию.

2. **Запуск игры**:
   - Запустите приложение.
   - **Игрок 1 (Host)**: Нажмите `Start Host`. Скопируйте появившийся код (например, `A1B2C`).
   - **Игрок 2 (Client)**: Введите код в поле и нажмите `Connect`.

3. **Запуск в редакторе Unity**:
   - Клонируйте репозиторий.
   - Убедитесь, что установлены пакеты `Netcode for GameObjects` и `Unity Transport`.
   - Настройте проект в Unity Dashboard для получения доступа к Relay.
   - Откройте сцену `GameScene` и запустите.

## Управление

- **ЛКМ**: Установка фигуры (Крестик/Нолик).
- **Интерфейс**: Взаимодействие с UI кнопками для подключения и реванша.
