# MCP-мост Unity для Shooter3D

Локальный configuration-only плагин DeepSeek Harness. Он регистрирует
MCP-сервер `unity` (`@deepseek-ai/dsh-mcp-manager/server`) и запускает
`mcp-for-unity.exe --transport stdio` из изолированного окружения проекта.

## Что установлено

- `.unity-mcp/venv` — Python 3.12.16 и `mcpforunityserver==10.3.0`, без изменений системного Python;
  рядом лежат управляемый Python и `uv` для обновления окружения.
- `Packages/com.coplaydev.unity-mcp` — встроенный (embedded) пакет MCP for Unity 10.3.0 из тега `v10.3.0`.
- Этот плагин — строка `mcp-server-unity` в профиле DeepSeek Harness.

## Как пользоваться

1. Откройте проект Shooter3D в Unity 6000.5.8f1 и дождитесь окончания компиляции.
2. В новом сеансе DeepSeek Harness попросите агента загрузить нужный инструмент
   (`mcp__unity__load_tools`) либо просто сформулируйте задачу по проекту.
3. Для операций чтения и создания объектов Unity должна быть запущена. При
   необходимости можно сначала проверить подключение, запросив состояние редактора.

Сервер предлагает инструменты работы со сценами, GameObject, компонентами,
скриптами, ассетами, материалами, тестами и сборкой. Unity включает все группы
MCP for Unity (на момент настройки — 36 инструментов); группами можно управлять
через `manage_tools`. Инструменты генерации ассетов требуют собственных ключей
провайдеров в настройках Unity и не настраивались.

## Запуск и логи

DeepSeek Harness сам запускает `.unity-mcp/venv/Scripts/mcp-for-unity.exe` при
старте. Переменные сервера заданы в `cordis.patch.yml`:

- `UNITY_MCP_DEFAULT_INSTANCE=Shooter3D` — выбирать этот проект, если открыто
  несколько экземпляров Unity;
- `UNITY_MCP_LOG_DIR=.unity-mcp/logs` — логи Python-сервера;
- `APPDATA=.unity-mcp/appdata` — изолированный каталог данных Python-сервера
  внутри проекта вместо записи в `%APPDATA%` пользователя;
- `DISABLE_TELEMETRY=1` — отключить телеметрию сервера.

Транспорт между DeepSeek Harness и Python-сервером — `stdio`. Python-сервер
подключается к открытому редактору Unity через локальный TCP-мост пакета.
В настройках пакета выбран вариант `stdio` (`MCPForUnity.UseHttpTransport=false`
в EditorPrefs пользователя); мост запускается автоматически при открытии
редактора. Пакет пишет heartbeat в `%USERPROFILE%\.unity-mcp`.

Признак рабочего подключения: ресурс `mcpforunity://instances` показывает
`Shooter3D@064174a2` со статусом `running`, а `mcpforunity://editor/state`
возвращает активную сцену и `advice.ready_for_tools=true`.

## Отключение и обновление

- Отключить: выключить плагин **MCP-мост Unity** на странице плагинов DSH.
- Проверить окружение: `.unity-mcp/venv/Scripts/mcp-for-unity.exe --help`.
- Переустановить Python-сервер версии 10.3.0: команда `uv pip install` из
  `.unity-mcp/uv/uv.exe` в `.unity-mcp/venv` с пакетом `mcpforunityserver==10.3.0`.
- Обновить Unity-пакет: заменить `Packages/com.coplaydev.unity-mcp` содержимым
  каталога `MCPForUnity` из соответствующего тега
  [CoplayDev/unity-mcp](https://github.com/CoplayDev/unity-mcp) и обновить
  `mcpforunityserver` той же версии.

Исходники и условия лицензии: MIT, https://github.com/CoplayDev/unity-mcp.
