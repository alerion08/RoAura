# RoAura 3.8.1

## Русский

- **Ragnarok+.** Исправлено преждевременное исчезновение активных бафов с панели «Эффекты» при кратком пропуске данных в захвате игрового соединения.

## English

- **Ragnarok+.** Fixed active buffs disappearing early from the Effects panel when packet capture briefly misses data on the current game connection.

---

# RoAura 3.8.0

## Русский

- **Анализ хранилища (BETA).** Просматривайте остатки Softcore и Hardcore в Ragnarok+, сравнивайте стоимость запасов и отслеживайте историю количества предметов. Обновление и вход в Ragnarok+ доступны рядом в верхней панели.
- **Мастер крафта.** Проверяйте готовность рецептов и обменов, количество доступных изготовлений и стоимость результата. Если цены Vending нет, используйте оценку продажи реагентов NPC с наценкой 10-го уровня.
- **База данных Ragnarok+.** Обновлены карточки, фильтры, избранное и отображение иконок. Из обмена можно создать список добычи с нужными материалами. Обновляемый каталог содержит боевые характеристики и места появления монстров.
- **Таймеры и панели эффектов.** Группируйте таймеры во вкладках, меняйте их порядок перетаскиванием и включайте быстрый перезапуск для отдельных таймеров. В панелях эффектов можно настраивать сетку и менять порядок иконок.
- **Горячие клавиши.** Поиск предмета под курсором в базе, продаже и скупке доступен как BETA. Сочетания по умолчанию не назначены.
- **Статистика и навигация.** Настройки префиксов [Q], [C] и [S] собраны в одном месте. «Анализ хранилища» можно скрыть в настройках навигации.

## English

- **Storage Analysis (BETA).** Inspect Ragnarok+ Softcore and Hardcore stock, compare values and review item quantity history. Refresh and sign-in controls are together in the toolbar.
- **Crafting Assistant.** Check recipe and barter readiness, craftable quantities and output values. When there is no Vending price, the assistant estimates the NPC sale value of the materials with level 10 Overcharge.
- **Ragnarok+ database.** Updated cards, filters, Favorites and item icons. Create a loot list from barter requirements. The downloadable catalog includes monster combat stats and spawn locations.
- **Timers and effect panels.** Organize timers in tabs, reorder them by dragging and enable quick restart per timer. Customize effect panel grids and reorder their icons.
- **Hotkeys.** Hovered item lookup in the database and both Market offer types is available in BETA with no default shortcuts.
- **Statistics and navigation.** [Q], [C] and [S] prefix settings are grouped together. Storage Analysis can be hidden through Navigation settings.

---

# RoAura 3.7.1

## Русский

- Исправлено автоматическое определение эффектов и напоминаний на Ragnarok+. При наложении баффа на себя RoAura пропускает служебный статус 46 и определяет ID самого баффа.
- Если у баффа ранее сохранился ID 46, запустите определение снова и примените бафф на себя.

## English

- Fixed automatic effect and reminder status detection on Ragnarok+. When a buff is cast on yourself, RoAura skips post-cast delay status 46 and learns the buff's status ID.
- If a buff was previously assigned status 46, run detection again and cast the buff on yourself.

---

# RoAura 3.7.0

## Gold Goblin и статистика

- Добавлена вкладка «Список добычи» (BETA). Создавайте списки из карточек предметов или импортируйте материалы задания из ROQuestie. У каждой позиции есть цель, счётчик добычи с ручной корректировкой и галочка отображения в трекере. Списки отображаются отдельными карточками, выполненные цели выделяются зелёным.
- Gold Goblin запоминает ширину колонок и панелей, сохраняет первый столбец при горизонтальной прокрутке и позволяет исключить предмет из расчёта стоимости.
- В уведомлениях о добыче можно выделять квестовые предметы отдельным цветом и префиксом [Q]. Для Ragnarok+ доступен учёт Steal с разбивкой в истории сессий.

## ROQuestie и база данных

- Добавлены задания Ragnarok+ и Hunting Quests с фильтрами по фракции и награде репутацией. В гайдах есть сводка материалов, ссылки на карточки предметов и монстров и отметки NPC на мини-картах.
- Карточки предметов показывают связанные задания, рецепты и варианты изготовления. Добавление в избранное доступно через меню списков на карточке.
- Для трекера квестов можно настроить цвет и прозрачность фона и выбрать общий фон или отдельный для каждой карточки.

## Оверлеи и оформление

- Кулдауны, эффекты, напоминания и экипировка поддерживают импорт и экспорт настроек. В режиме размещения можно скрывать, закреплять и менять порядок отображения панелей.
- Добавлен офлайн-каталог иконок навыков с поиском по названию, коду и ID, а также фильтром по профессии. Для экипировки можно выбрать иконку предмета из локальной базы или поместить текст поверх иконки.

## English

- Gold Goblin adds loot lists (BETA) with quest material import, manual progress, individual tracker visibility and green completion indicators. Session tables remember their layout and support excluding items from valuation.
- ROQuestie adds Ragnarok+ quests, Hunting Quest filters, material summaries and NPC map pins. Database cards link back to quests and offer list-based favorites.
- Overlay configurations support import and export. Layout mode adds visibility, locking and layer controls. An offline skill icon catalog offers name, code, ID and profession search.

---

# RoAura 3.6.0

## Русский

### Ragnarok+

- Добавлена поддержка Ragnarok+ в RoAura. Выберите сервер в настройках, чтобы использовать его базу, рынок и отслеживание персонажа.
- Офлайн-база Ragnarok+ загружается через «Настройки → Основные → Локальные базы». Установленная база содержит предметы, монстров, карты, изображения и цены продажи NPC.
- Поиск по рынку показывает предложения продажи и скупки, цены, остатки и расположение магазина. Для продажи и скупки доступны отдельные уведомления.
- В карточках базы появились рецепты, избранное, фильтры поиска и расчёт ожидаемой добычи по монстрам на карте.

### Gold Goblin и статистика

- В истории появились фильтры по датам, предметам, длительности и меткам. Сводка показывает выручку, расходы, чистый доход, медиану и лучшую сессию по выручке.
- Добавлены сравнение сессий, графики Base EXP, Job EXP и зени, учёт расходов на расходники и пересчёт стоимости сохранённого лута по текущим ценам.

### Таймеры, эффекты и интерфейс

- Добавлены настройки окончания таймеров, подсветка истекающих эффектов и визуальные предупреждения для напоминаний. Для обратного отсчёта можно настроить цвет и показ десятых долей секунды.
- Режим настройки интерфейса получил привязку к сетке, выравнивание, изменение размера выбранной панели и отмену действия. Плотность таблиц можно изменить в настройках оформления.

## English

- Added Ragnarok+ support with an optional offline catalog, sell and buy market searches, separate market watches, favorites and farming estimates.
- Gold Goblin adds session history filters, revenue summaries, session comparisons, progression charts and consumable costs.
- Added countdown and expiry controls for timers, effects and reminders, plus snapping, resizing and undo in overlay layout mode.

---

# RoAura 3.5.0

## Русский

### Новые возможности

- **Таймеры монстров.** В приложении и в игре можно создать таймер для MVP или обычного монстра. Таймеры показывают код карты и открывают мини-карту с маркером при наведении. Цвет, прозрачность фона и обводку панели можно настроить.
- **Горячие клавиши таймеров.** Назначьте до 12 сочетаний для перезапуска по номеру. Клавиша открывает заполненную форму, где можно поставить новый маркер и подтвердить перезапуск.
- **Полосы Base EXP и Job EXP.** Показывают прогресс, опыт в час и время с первого наблюдения текущего уровня. Ширина и высота настраиваются, полосу Job EXP можно скрыть отдельно.
- **Профиль MuhRO.** Добавлена поддержка пакетных кулдаунов, эффектов, напоминаний, экипировки и статистики. Ручные таймеры и статистика доступны и в общих профилях.
- **Видеоинструкции.** Пять роликов открываются прямо в RoAura. Три посвящены эффектам и их панелям, ещё два доступны по кнопке «Как это работает?» в «Статистике» и Gold Goblin.

### Исправления

- Улучшено определение персонажа при смене подключения. Добавлена обработка старого формата пакетов опыта и чтение Base/Job Level при входе для поддерживаемых форматов списка персонажей.
- Исправлена обработка экипировки после переподключения и выбор игрового соединения.
- В выборе эффекта для панели показывается его название. Кнопка «Добавить» включает эффект и привязывает его к текущей панели.
- Кнопки управления сессией в «Статистике» сохраняют обычную высоту. Статус захвата на главной показывает короткое сообщение.

Скачайте portable ZIP или Setup для Windows x64. Для пакетных функций нужен Npcap. Релиз использует существующие данные RoAura. Настройки из RoAura-Dev хранятся отдельно.

## English

### New features

- **Monster timers.** Create timers for MVPs and regular monsters in the app or in game. Each timer shows its map code and opens a minimap with the kill marker on hover. The panel background, opacity, and border are configurable.
- **Timer shortcuts.** Assign up to 12 restart shortcuts by timer number. A shortcut opens a prefilled form where you can place a new marker and confirm the restart.
- **Base EXP and Job EXP bars.** See progress, EXP per hour, and elapsed time since the current level was first observed. Resize the bars and hide Job EXP separately.
- **MuhRO profile.** Added packet support for cooldowns, effects, reminders, equipment, and statistics. Manual timers and statistics are also available in generic profiles.
- **Video guides.** Five guides play inside RoAura. Three cover effects and their panels. The other two are under “How does it work?” in Statistics and Gold Goblin.

### Fixes

- Improved character identification when the connection changes. Added legacy EXP packet support and Base/Job Level detection on login for supported character-list formats.
- Fixed equipment tracking after reconnecting and improved game connection discovery.
- The effect picker displays effect names. Add enables the selected effect and assigns it to the current panel.
- Statistics session buttons retain their normal height. The home screen shows a concise packet capture status.

Download the portable ZIP or Setup for Windows x64. Packet features require Npcap. The release uses your existing RoAura data. RoAura-Dev settings are stored separately.

# RoAura 3.4.0

## Русский

### Новые возможности

- **Управление сессией.** В статистике и Gold Goblin доступны общие кнопки начала и паузы сессии. Для этих действий можно назначить горячие клавиши.
- **Общий опыт за сессию.** В статистике можно включить поля `Total B.XP` и `Total J.XP`, показывающие суммарный базовый и профессиональный опыт.
- **История сессий Gold Goblin.** Сессии хранятся локально. В истории показаны персонаж, дата, длительность, количество предметов, полученные Zeny и стоимость добычи. Подробный список открывается кнопкой «Открыть» или двойным щелчком. Цена предмета фиксируется в момент получения, включая вендинг-цену, если она используется. Сессию можно удалить вместе с её локальным файлом.
- **Настройка дохода Gold Goblin.** Галочка «Не учитывать» в правилах цен исключает выбранные предметы из расчёта. Параметр «Не учитывать получение Zeny» позволяет исключить прямое получение Zeny, например от торговли или продажи NPC.
- **Уведомления маркета.** При добавлении предмета в отслеживание можно включить «Не уведомлять о текущих предложениях». Приложение запоминает предложения при первой успешной полной проверке и затем уведомляет о новых лотах.
- **Карты MVP.** При создании таймера можно выбрать локацию и отметить место убийства на мини-карте. В игровом оверлее карта с отметкой появляется при наведении на название MVP или значок лупы. Карты включены в приложение и доступны без интернета.
- **Добавление MVP в игре.** Горячая клавиша открывает компактное окно создания таймера поверх игры. По умолчанию назначена F4; повторное нажатие закрывает окно.
- **Режим настройки интерфейса.** Позволяет перемещать группы оверлеев с помощью значков перемещения. Подписи показывают, к какому разделу или группе относится панель. MVP-таймеры и квестовый трекер перемещаются целиком. Для включения режима нужно назначить горячую клавишу в настройках.
- **Настройка горячих клавиш.** Клавишу или сочетание можно назначить нажатием на клавиатуре либо выбрать «Не назначена». Добавлена проверка конфликтов; действия сгруппированы по разделам.
- **Менеджер персонажей.** Добавлена возможность удаления персонажа.

### Исправления и улучшения

- **Полный сброс сессии.** Кнопка «Сбросить сессию» в статистике и Gold Goblin одинаково сбрасывает опыт, добычу, Zeny и время текущей сессии.
- **Объединение уведомлений.** Каждое новое получение опыта или предмета заново запускает отсчёт заданного интервала объединения.
- **MVP-таймеры.** Исправлены загрузка карт и автоматический выбор первой доступной локации. Кнопка «Перезапустить» сбрасывает прежний отсчёт и запускает полный интервал от текущего времени.
- **Скриншоты в игре.** Исправлена работа Print Screen и Win+Shift+S при активных оверлеях.
- **История отслеживания предметов.** Можно просматривать историю всех отслеживаемых предметов; в общей таблице отображаются их названия.
- **Интерфейс.** Исправлены отображение карточек напоминаний в тёмной теме, перекрытие подсказки с картой MVP и доступность кнопок Gold Goblin. Локации и мини-карта в панели таймера размещены рядом. Текст таблиц выровнен по центру ячеек по высоте. В настройках вкладка «Основное» расположена перед «Оформлением».

## English

### New features

- **Session controls.** Statistics and Gold Goblin share session Start and Pause controls. Both actions support configurable hotkeys.
- **Total session EXP.** Optional `Total B.XP` and `Total J.XP` fields show the total base and job experience earned during the session.
- **Gold Goblin session history.** Sessions are stored locally. History shows the character, date, duration, item count, Zeny earned and loot value. Use Open or double-click a session to view its loot. Item prices are recorded when the item is received, including the vending price when used. Deleting a session also deletes its local file.
- **Gold Goblin income settings.** Exclude selected items from calculations using the checkbox in price rules. A separate setting excludes direct Zeny income, such as trading or selling items to NPCs.
- **Market notifications.** When adding an item to the watchlist, you can suppress notifications for existing offers. The first successful full check records current offers; subsequent checks notify you about new listings.
- **MVP maps.** Select a location and mark the kill position on its mini-map when creating a timer. Hover over the MVP name or magnifier in the game overlay to view the marked map. Maps are included with the app and work offline.
- **Add MVP timers in game.** A hotkey opens a compact timer creation window over the game. The default is F4; pressing it again closes the window.
- **Interface layout mode.** Move overlay groups using drag handles, with labels identifying each section or group. MVP timers and the quest tracker move as complete panels. Assign a hotkey in settings to enable this mode.
- **Hotkey customization.** Assign a key or combination by pressing it, or leave an action unassigned. Conflict checks and settings grouped by section are included.
- **Character manager.** Characters can be deleted from the manager.

### Fixes and improvements

- **Complete session reset.** Reset Session clears the current session's EXP, loot, Zeny and elapsed time consistently from both Statistics and Gold Goblin.
- **Reward notifications.** Each new EXP or item gain restarts the configured notification merging interval.
- **MVP timers.** Fixed map loading and automatic selection of the first available location. Restart clears the previous countdown and starts a full interval from the current time.
- **In-game screenshots.** Fixed Print Screen and Win+Shift+S support while overlays are active.
- **Item watch history.** You can view history for all watched items, with item names shown in the combined table.
- **Interface.** Fixed dark-theme Reminder cards, overlapping MVP map tooltips and access to Gold Goblin buttons. Locations and the mini-map sit side by side in the timer panel. Table text is centered vertically. General appears before Appearance in settings.

# RoAura 3.3.0

## Русский

- **ROQuestie:** большое внутриигровое окно квестов и отдельный компактный трекер. Каталог и новое прохождение показывают полностью подготовленные RU/EN квесты: 28 заданий и 420 этапов в этом снимке базы.
- Две панели прохождения: краткие этапы и подробная инструкция. Есть выделение предметов, NPC, координат и ответов, копирование `/navi` и текста ответа, ручные отметки выполнения и переход к текущему этапу.
- Требования и награды упорядочены; альтернативные награды опытом показываются диапазоном. Комментарии доступны на русском и английском.
- Трекер показывает до пяти квестов, поддерживает сворачивание и отдельные горячие клавиши. Каталог загружается автоматически, если это включено в настройках. Прогресс хранится локально по персонажу или явно выбранному профилю.
- **Тёмная тема:** «Настройки → Оформление». Темы приложения и игровых окон выбираются независимо, применяются сразу и сохраняются. Есть предпросмотр. Пользовательские цвета, прозрачность и положения прозрачных оверлеев сохраняются.
- В окнах базы и ROQuestie обновлены таблицы, поля, кнопки, подсказки и смысловые выделения для тёмного оформления. Текст и значки кнопок Twitch, Discord и Donate выровнены по центру.
- В portable и установщик включены обе базы ROQuestie, уведомления об источниках и лицензии данных. Исследовательские скрипты и личные данные в пакеты не входят.

### Установка и ограничения

Windows x64: `RoAura-3.3.0-portable.zip` или `RoAura-3.3.0-Setup.exe`. Перед обновлением полностью закройте прежнюю RoAura. Основные настройки и пресеты сохраняются в `%APPDATA%\RoAura`; ручной прогресс квестов хранится отдельно и не заменяется базой.

Квесты — справочная база: наличие на конкретном сервере не гарантируется. Выполнение этапов подтверждает пользователь; приложение не проходит задания автоматически. Некоторые квесты пока не переработаны и отсутствуют в каталоге. Поля без данных и отсутствующие скриншоты не заполняются выдуманными значениями.

Пакетным функциям нужен Npcap; чтение пакетов может противоречить правилам сервера. Реальная игра, разные DPI и несколько клиентов требуют проверки пользователем. Проверки сборки не заменяют такую проверку.

## English

- **ROQuestie:** an in-game quest browser and a separate compact tracker. Catalog and walkthrough use complete RU/EN readiness: this snapshot contains 28 prepared quests and 420 steps.
- Two-pane walkthrough, structured highlights, coordinate/answer copying, manual completion marks and current-step navigation. Requirements and rewards are ordered; alternative experience grants use ranges. Fact comments support RU/EN.
- Up to five tracker quests, collapsible cards, independent hotkeys and optional automatic catalog loading. Manual progress remains local and character/profile-specific.
- **Dark appearance:** Settings → Appearance independently controls application and game-window themes, with live previews and persistence. Existing transparent HUD colors, opacity and coordinates are retained.
- Database/quest controls and highlights support dark palettes. Twitch, Discord and Donate footer icons/text are centered.
- Portable and installer packages contain both quest databases and data attribution/license notices; research scripts and personal configuration are excluded.

Close the previous process before updating. Use the Windows x64 portable archive or installer. Quest guides are references, not server verification or automatic gameplay. Unprepared quests remain excluded. Real-game, mixed-DPI and multi-client checks remain manual. Packet features require Npcap and may conflict with server rules.


# RoAura 3.2.0

See [3.2.0 release notes](docs/releases/3.2.0.md) for ToC, Settings, character-targeted overlays and UI improvements.

# RoAura 3.1.1

See [3.1.1 release notes](docs/releases/3.1.1.md) for the completed character identification and statistics release.

## Previous release: RoAura 3.1.0

See [3.1.0 release notes](docs/releases/3.1.0.md) for the SpringRO status and identity update.

## Previous release: RoAura 3.0

## Русский

Крупное обновление интерфейса и настроек RoAura для Ragnarok Online.

- **Новый интерфейс:** общие стили разделов, категории «Оверлеи» и «Сервисы», скруглённые поля, единые списки и ползунки, палитра с HEX и прозрачностью, новые логотип и иконки.
- **Пресеты персонажей:** полный набор настроек всех разделов и расположение панелей переключаются без перезапуска. Снимки хранятся локально под своими названиями; создание и обновление выполняются явно.
- **Маркет SpringRO:** добавление предметов по звёздочке, максимальная или любая цена, пауза отдельных правил и настраиваемые уведомления. Локальная история магазинов предотвращает повторные уведомления после перезапуска; срок хранения задаётся в днях.
- **Удобное редактирование:** исправлены скачки числового ввода, обрезание текста, выбор MVP и случайная перезапись расположения оверлеев при изменении размеров окна игры.
- **Работа с оверлеями:** при активной RoAura оверлеи остаются видимыми над игрой, скрываясь только под окном настроек и его диалогами. Это позволяет видеть изменения на втором мониторе.
- Сохранены кулдауны, эффекты и панели баффов, напоминания, точные варианты экипировки, MVP-таймеры, уведомления о добыче/Zeny/EXP, статистика, оценка стоимости добычи в Gold Goblin и внутриигровая база данных.
- Улучшены сохранение и восстановление настроек, захват пакетов и переподключение, работа горячих клавиш, обработка ошибок и обновление приложения.

### Установка и обновление

- **Portable:** распакуйте `RoAura-3.0.0-portable.zip` в отдельную папку и запустите `RoAura.exe`.
- **Установщик:** запустите `RoAura-3.0.0-Setup.exe`. Для работы нужен Npcap: https://npcap.com/#download
- Перед обновлением полностью закройте старую RoAura. Настройки и пресеты остаются в `%APPDATA%\RoAura`; личные данные не входят в дистрибутив.
- Для проверки файлов опубликован `SHA256SUMS.txt`. Инструкции на русском и английском включены в оба пакета.

## English

A major interface and settings update for the Ragnarok Online overlay.

- **Redesigned interface:** consistent section headers, Overlays/Services navigation, rounded editors, shared dropdowns/sliders, a HEX/alpha color palette, and new branding.
- **Character presets:** switch all feature settings and panel layouts without restarting. Named local snapshots use explicit Create/Update actions.
- **SpringRO Market:** item watchlists, maximum/any-price conditions, per-rule pause and customizable alerts. Persistent local shop history prevents repeated alerts after restarting; retention is configurable in days.
- Fixed numeric-input jumps, clipped field text, stale MVP selection and layout coordinates being overwritten after game-window resizing.
- Game overlays remain visible while RoAura settings are active, except beneath the settings window and its dialogs, including multi-monitor editing.
- Existing cooldowns, effect/buff panels, reminders, exact equipment variants, MVP timers, loot/Zeny/EXP notifications, statistics, Gold Goblin loot valuation and in-game databases remain available.
- Improved settings persistence/recovery, packet capture/reconnection, hotkeys, error handling and updating.

### Install or update

Extract `RoAura-3.0.0-portable.zip` or run `RoAura-3.0.0-Setup.exe`. Close the previous instance first. Npcap is required: https://npcap.com/#download

Settings and presets remain under `%APPDATA%\RoAura`. Packages exclude personal data and include RU/EN guides. `SHA256SUMS.txt` contains file verification hashes.

---

# RoAura 2.14.0 — development history included in 3.0

## Русский

- Изменение размеров окна игры и переключение клиентов больше не обрезают и не перезаписывают сохранённые позиции всех оверлеев.

- Исправлены скачки значений при вводе размеров иконок и текста. Поля размеров, отступов, координат и прозрачности сохраняют ввод отдельно от настроек; Enter или выход из поля применяет число целиком, Escape отменяет ввод. В «О программе» виден идентификатор сборки.

- Повреждённый `settings.json` больше не затирается: файл переносится в карантин, приложение стартует с настройками по умолчанию и сообщает об этом.
- Применённый пресет больше не перезаписывается прежними настройками при выходе из программы.
- Запускается только один экземпляр RoAura; повторный запуск активирует уже открытое окно.
- Ошибка первого открытия Npcap показывается сразу вместо бесконечного ожидания захвата.
- Снижена задержка захвата пакетов (immediate mode) и стоимость низкоуровневого хука клавиатуры.
- `debug.log` ротируется по размеру вместо неограниченного роста.
- Снижена нагрузка оверлеев на CPU; окна базы данных корректно масштабируются на мониторах с разным DPI.
- HTTP-запросы к GitHub и SpringRO получили таймауты; индекс цен маркета ускорен.
- Сборка: версия задаётся только в `RoAura.csproj`, встроенные PDB, установщик проверяет Npcap и единственный экземпляр, CI публикует релиз только при создании нового тега.

## English

- Game-window resizing and client switching no longer clamp and overwrite saved positions across all overlays.

- Fixed icon/text size values jumping while typing. Size, padding, spacing, coordinate and opacity fields keep a separate text draft; Enter or focus loss applies the complete number, Escape cancels. About shows the build revision.

- A corrupted `settings.json` is no longer overwritten: it is quarantined, the app starts with defaults and reports it.
- An applied preset is no longer overwritten by the previous settings on exit.
- Only one RoAura instance runs at a time; a second launch activates the existing window.
- A failure to open Npcap on first start is surfaced immediately instead of spinning forever.
- Lower capture latency (immediate mode) and a cheaper low-level keyboard hook.
- `debug.log` is rotated by size instead of growing without limit.
- Lower overlay CPU usage; database panels scale correctly across monitors with different DPI.
- HTTP requests to GitHub and SpringRO now have timeouts; the market price index is faster.
- Build: the version is set only in `RoAura.csproj`, PDBs are embedded, the installer checks for Npcap and a running instance, and CI publishes a release only when a new tag is created.

# RoAura 2.13.2

## Русский

- Исправлена нулевая стоимость добычи в Gold Goblin после установки через Setup.
- База NPC-цен SpringRO теперь включается не только в portable-архив, но и в установщик.
- В релизную сборку добавлена обязательная проверка наличия базы предметов и базы цен.

## English

- Fixed Gold Goblin loot values showing as zero after installing RoAura through Setup.
- The SpringRO NPC price database is now included in both the portable archive and the installer.
- Added a release validation check for the item and NPC price databases.

# RoAura 2.13.1

## Русский

- Исправлено непредсказуемое изменение высоты таблиц Gold Goblin: обе таблицы получили минимальную высоту и управляемый разделитель.
- Таблица особых правил больше не схлопывается до одной строки.
- Добавлены подсказки предметов из базы SpringRO при вводе названия; ошибочное произвольное название не добавляется.
- Добавлен индикатор `Zeny Total`, а порядок статистических индикаторов теперь можно менять кнопками «Выше» и «Ниже».
- Item ID 7539 распознаётся как `Poring Coin`.
- В таблицу Gold Goblin можно вручную добавлять и удалять предметы, а также редактировать количество и цену.

## English

- Fixed unpredictable Gold Goblin table sizing: both tables now have usable minimum heights and a controlled splitter.
- The special pricing rules table no longer collapses to a header-only row.
- Added SpringRO item suggestions while typing; invalid arbitrary names are rejected.
- Added the `Zeny Total` indicator and Up/Down controls for ordering farming statistics.
- Item ID 7539 is now recognized as `Poring Coin`.
- Gold Goblin rows can now be added or removed manually, with editable item count and unit cost.

# RoAura 2.13.0

## Русский

- Добавлен новый раздел Gold Goblin: таблица всей добычи за сессию с количеством, ценой за единицу и общей стоимостью.
- В комплект включена отдельная база NPC sell value, собранная со страниц предметов SpringRO.
- Добавлены особые правила цены: минимальная цена продажи с Vending и ручная цена с автоматическим fallback.
- Добавлена настройка Overcharge 0–10; бонус применяется только к предметам, оцениваемым по NPC.
- Loot-уведомления могут показывать стоимость предмета в Zeny, а Zeny per hour — учитывать стоимость добычи Gold Goblin.
- Добавлены отдельные пиксельные иконки Gold Goblin и базы данных.

## English

- Added the new Gold Goblin section: a session loot table with item count, unit cost, and total value.
- Bundled a dedicated NPC sell-value database collected from the official SpringRO item pages.
- Added special pricing rules using the lowest current Vending sell price and a manual fallback price.
- Added Overcharge levels 0–10; the bonus applies only to NPC-valued items.
- Loot notifications can show the calculated Zeny value, and Zeny per hour can include Gold Goblin loot value.
- Added dedicated pixel-art icons for Gold Goblin and the database.

# RoAura 2.12.2

- Исправлен запуск RoAura через галочку «Запустить RoAura» на последней странице установщика: приложение теперь запускается системным ShellExecute с корректной обработкой UAC вместо ошибки CreateProcess 740.
- Для запуска из установщика явно задаётся рабочая папка приложения.

## English

- Fixed the “Launch RoAura” checkbox on the final installer page. The application now starts through Windows ShellExecute, allowing UAC to be handled correctly instead of producing CreateProcess error 740.
- The installer now explicitly sets the RoAura installation directory as the application working directory.

# RoAura 2.12.1

- Исправлена блокировка временного файла при автоматическом обновлении: поток загрузки теперь гарантированно закрывается до проверки SHA-256, переименования и запуска установщика.
- Расширенный поиск монстров получил читаемые подписи полей и корректное раскрытие без наложения текста.
- Карточка монстра дополнена полными Stats, Element Damage, Skills и Behavior из базы SpringRO.
- Маркет ищет мгновенно по локальному снимку и обновляет результаты автоматически после фоновой загрузки.
- Окна базы привязаны к окну Ragnarok как owned overlays, чтобы первый клик по игре не прятал их за полноэкранным клиентом; Alt, Ctrl и Shift пропускаются системным хуком.
- Дополнена английская локализация новых функций и оверлеев.

## English

- Fixed the temporary-file lock that prevented the automatic updater from verifying and launching the installer.
- Rebuilt Advanced Monster Search with visible field labels and a clean expandable layout.
- Monster details now include complete Stats, Element Damage, Skills, and Behavior from SpringRO.
- Market searches now return immediately from a local snapshot and refresh automatically in the background.
- Database panels are owned by the Ragnarok window so the first in-game click no longer sends them behind fullscreen clients, while Alt, Ctrl, and Shift remain available.
- Completed English localization for the new database controls and overlay messages.

# RoAura 2.12.0

- Карточки предметов SpringRO показывают изображение, описание, NPC sell value и актуальное количество экземпляров на сервере.
- Для монстров добавлен расширенный поиск по расе, элементу, размеру, уровню, HP, Base/Job EXP, уровню элемента, Aggressive, Boss и MVP.
- Маркет полностью обновляется в фоне и сохраняется локально, поэтому поиск использует готовый снимок вместо ожидания SpringRO.
- В настройках базы добавлен интервал фонового обновления маркета.
- Карточка торгового предложения показывает миникарту и точное положение торговца красной отметкой.
- Оверлеи сразу скрываются, когда другое окно перекрывает клиент Ragnarok, но остаются на игровом мониторе при работе на втором экране.
- Убрана операция Hide/Show, вызывавшая исчезновение базы после первого клика; Shift, Alt и Ctrl остаются доступными.

## English

- SpringRO item cards show the image, description, NPC sell value, and current server circulation.
- Added advanced monster filters for race, element, size, level, HP, Base/Job EXP, element level, Aggressive, Boss, and MVP.
- The market database refreshes in the background, persists locally, and supports a configurable refresh interval.
- Market listings show a minimap with the merchant position marked in red.
- Overlay visibility now follows the Ragnarok client instead of unrelated windows.

# RoAura 2.11.0

- Добавлена автоматическая проверка последнего стабильного релиза через публичный GitHub Releases API.
- При наличии новой версии RoAura показывает отдельное окно с версией и описанием изменений.
- Добавлена кнопка «Проверить обновления» / `Check for updates` в окне «О программе».
- Установщик новой версии скачивается автоматически с отображением прогресса.
- Перед запуском обновления выполняется обязательная проверка SHA-256 по digest, опубликованному GitHub.
- Обновление устанавливается без удаления настроек и пресетов из `%APPDATA%\RoAura`.
- Ошибки сети и установки записываются в диагностический лог; доступен переход на страницу релиза для ручного обновления.
- В Setup добавлен отсутствовавший файл `Data\database.springro.json`, необходимый игровому оверлею базы SpringRO.

# RoAura 2.10.10

- Удалены персональные стартовые настройки разработчика: адрес RTM, Night Menace, Devil Raid, Harvest и тестовые Skill/Status ID больше не создаются у нового пользователя.
- Чистая установка запускается с пустыми списками Cooldowns и Buffs / Debuffs; пользователь добавляет нужные записи самостоятельно.
- Сборщик релиза перед упаковкой удаляет `settings.json`, пресеты, резервные копии, кеш маркета и логи из каталога публикации.
- После создания portable ZIP выполняется обязательная проверка, что приватные конфигурационные файлы не попали в архив.
- Существующие настройки владельца в `%APPDATA%\RoAura` не удаляются и не изменяются при сборке.

# RoAura 2.10.9

- Окна игровой базы заранее инициализируются при запуске RoAura, чтобы первое открытие вело себя так же стабильно, как повторное.
- При первом клике по полноэкранному клиенту панели базы нативно восстанавливаются поверх игры без изменения логического состояния и без повторной блокировки клавиш-модификаторов.
- Добавлен постоянный кеш маркета SpringRO в `%APPDATA%\RoAura\springro-market-cache.json`.
- Сохранённые результаты отображаются сразу, а устаревшие данные обновляются в фоне каждые пять минут.
- Ошибка или медленный ответ SpringRO больше не удаляет ранее полученные результаты маркета.

# RoAura 2.10.8

- Исправлено исчезновение панелей игровой базы после первого клика по полноэкранному клиенту Ragnarok: панели теперь безопасно возвращаются поверх окна игры без смены фокуса.
- Состояние открытия базы больше не расходится с её видимым состоянием при передаче фокуса игре.
- Привязка через `GWL_HWNDPARENT` не возвращалась, поэтому исправление не должно снова блокировать Alt, Ctrl и Shift.

# RoAura 2.10.7

- По видеозаписи подтверждено, что SpringRO поднимает игровую поверхность в topmost-слой и перекрывает обычный `HWND_TOP`.
- Основной оверлей и окна базы получают `TOPMOST` только пока активно окно Ragnarok; при переходе в другое приложение флаг немедленно снимается.
- Ownership-привязка к окну игры не возвращена, поэтому исправление Alt, Ctrl и Shift сохраняется.

# RoAura 2.10.6

- Исправлено исчезновение всех оверлеев при переключении фокуса на Ragnarok.
- При активном окне RO оверлей поднимается через безопасный `HWND_TOP` без `Topmost`, активации и ownership-привязки к процессу игры.
- Сохраняется исправление Alt, Ctrl и Shift из 2.10.5.

# RoAura 2.10.5

- Восстановлен проверенный механизм горячих клавиш из рабочей версии 2.8.1.
- Оверлей больше не назначается owned-окном процесса Ragnarok через `GWL_HWNDPARENT`; эта новая связь была главным отличием, активировавшимся сразу при запуске и способным конфликтовать с Gepard.
- Оверлей по-прежнему следует координатам окна RO и размещается непосредственно над ним через безопасный Z-order.
- Alt, Ctrl и Shift пропускаются даже при открытой базе данных.

# RoAura 2.10.4

- Исправлено многократное журналирование одного старого пакета `INVENTORY EQUIPMENT 0x0B39` при каждом новом TCP-сегменте.
- Кэш экипировки теперь обновляется только при получении нового снимка инвентаря, а не при повторном просмотре сохранённого хвоста потока.
- Устранён лишний рост `debug.log` и снижена нагрузка пакетного анализатора.

# RoAura 2.10.3

- Служба горячих клавиш полностью переведена с постоянного опроса клавиатуры на стандартный Windows API `RegisterHotKey`.
- RoAura больше не считывает и не перехватывает Alt, Ctrl и Shift ни при запуске, ни при работе оверлеев.
- Подпись базы данных исправлена: активен ввод в поиск, а не глобальная блокировка клавиатуры игры.

# RoAura 2.10.2

- Полностью удалён системный низкоуровневый перехватчик клавиатуры. RoAura больше не может блокировать или оставлять в некорректном состоянии Alt, Ctrl и Shift.
- Настраиваемые горячие клавиши продолжают работать через безопасный опрос состояния клавиш без их захвата.

# RoAura 2.10.1

- Исправлена блокировка клавиш Shift, Ctrl, Alt и Windows при открытом внутриигровом оверлее базы данных.
- Для вкладок «Монстры», «Предметы», «Карты» и «Маркет» сохраняются независимые поисковые запросы.

# RoAura 2.10.0

- Добавлен верхний выбор сервера: RTM, SpringRO и «Другой»; разделы и базы автоматически подстраиваются под выбранный профиль.
- Для SpringRO доступна внутриигровая база; для RTM используются RTM-базы MVP и предметов; профиль «Другой» скрывает серверозависимые разделы.
- Исправлено двойное срабатывание горячей клавиши, из-за которого база могла закрываться сразу после первого открытия.
- Все игровые оверлеи стали дочерними для окна Ragnarok: они остаются над игрой при работе на втором мониторе, но не перекрывают посторонние приложения.
- Убрано повреждение сохранённых координат при временном уменьшении или перезапуске окна клиента.
- Все основные таблицы и таблица статистики получили перетаскиваемую нижнюю границу.
- Добавлен отдельный индикатор расчётного времени до следующего Job Level.

# RoAura 2.9.1

- Исправлен `NullReferenceException` при запуске: XAML-событие выбора режима базы данных больше не обращается к ещё не созданным элементам окна.
- Настройки и база данных присваиваются до построения визуального дерева, что исключает повторение ошибки при ранних событиях WPF.
- Сохранена привязка всех игровых оверлеев к клиентской области окна Ragnarok Online.

# RoAura 2.9.0

## 2.9.0

- All gameplay overlays now use coordinates relative to the Ragnarok client area instead of desktop coordinates.
- The overlay host follows the game window when it is moved or resized and remains clipped to its client area.
- Existing screen-based coordinates are converted automatically once, including saved presets.
- Cooldowns, effect notifications, reminders, buff panels, equipment, MVP timers, rewards and rate indicators are constrained to the game area.
- Overlays no longer remain above unrelated applications when Ragnarok is not active.
- Database and market panels now use the Ragnarok client area rather than the outer window frame.
- Removed the CS1998 build warning from the database mode handler.

## 2.8.5

- Fixed a startup crash caused by the database section change handler accessing the Search button before WPF finished initializing the window.

## 2.8.4

- Market searches no longer start automatically with an empty query.
- The previous database result and details are cleared immediately while a market search is running.
- Market responses are cached for two minutes, repeated searches are instant, and stale empty results expire quickly.
- A normal successful search loads one SpringRO page instead of two; the second page is checked only when needed.
- Starting a new search, changing sections, or closing the overlay cancels the obsolete request.

## 2.8.3

- Поиск в SpringRO Market теперь фильтрует результаты строго по названию предмета; совпадения только по названию лавки или владельцу исключаются.
- В режиме маркета добавлена подсказка «Поиск только по названию предмета».

## 2.8.2

- Тайм-аут SpringRO Market увеличен с 15 до 60 секунд: медленный ответ сайта больше не обрывается раньше времени.
- Добавлены браузерные HTTP-заголовки, поддержка gzip/deflate/brotli и одна автоматическая повторная попытка.

## 2.8.1

- Исправлена сборка сервиса SpringRO Market: явно подключены `System.Net.Http`, потоки и задачи.

## 2.8.0

- Добавлен живой раздел SpringRO Market с режимами «Продажа» и «Покупка» и поиском по предмету, магазину или владельцу.
- Карточка предложения показывает цену, количество, заточку, карты, магазин, владельца и координаты.
- Кнопка Navi копирует команду `/navi map x/y` в буфер обмена.
- Окна базы больше не скрываются физически при потере фокуса: вне Ragnarok они снимаются с режима Topmost, а при возврате в игру снова поднимаются поверх клиента.

## 2.7.5

- Максимизированное окно теперь ограничивается рабочей областью текущего монитора: нижние кнопки не обрезаются панелью задач или краем экрана.
- Для карт SpringRO рассчитана плотность опыта: средний Base EXP и Job EXP за одного монстра с учётом численности каждого вида на карте.
- Плотность опыта показывается рядом с названием карты в результатах и отдельным блоком в карточке карты.

## 2.7.4

- Окно базы больше не исчезает при первом клике: добавлена защита от краткого промежуточного состояния фокуса.
- Блокировка клавиатуры действует только когда активен процесс Ragnarok Online; другие приложения больше не блокируются.
- Исправлены поле поиска и обе кнопки закрытия, включая обрезанную кнопку правой панели.
- Убрана прямоугольная подложка за скруглёнными углами окон базы.

## 2.7.3

- Opening the database no longer hides the main RoAura settings window.
- F8 remains available while database keyboard blocking is active.
- Database panels remain open when the player clicks inside the RO client.
- Panels automatically hide over unrelated applications and return when RO becomes active.
- Added repeated native topmost positioning for borderless/fullscreen-optimized clients.
- Fixed crowded database category labels and added wrapping for long detail links.

## 2.7.2

- Replaced the large centered database window with two compact edge panels.
- Search and the result list are anchored to the left edge of the active RO client.
- The selected monster/item/map card is anchored to the right edge.
- The center of the game is now completely unobstructed and receives mouse clicks directly.
- Reduced search, result row, header and detail-card dimensions.

## 2.7.1

- Fixed initialization of the database service in the in-game database overlay.
- Removed the CS8618 and CS0649 build warnings for `DatabaseOverlayWindow._database`.

## 2.7.0

- Added the in-game SpringRO database overlay with a configurable F7 hotkey.
- Added fast offline search across 281 monsters, 1,370 items and 171 maps.
- Added linked navigation: monster drops and maps, item drop sources, and map monster lists.
- The database overlay is positioned and sized inside the Ragnarok Online client window.
- Keyboard focus stays in the database while it is open; pressing the hotkey again closes it and restores the game.

## 2.6.2

- Rebuilt preset management around immutable snapshots and a separate mutable working copy.
- Split preset creation from selection to prevent accidental overwrites.
- Added explicit Load, Update selected, Create new and Delete actions.
- Loading a preset now preserves the previous working configuration in Recovery.
- All settings and preset writes are atomic.

## 2.6.1

- Fixed preset isolation: autosave now writes only to the mutable working settings and cannot overwrite a saved preset.
- Applying a preset copies its snapshot into the working settings before restart.
- Explicitly overwriting a preset now creates a timestamped backup; the ten newest backups are retained.

## 2.6.0

- Added independent RTM and SpringRO item databases for loot and equipment names.
- Removed the global Item ID 12333 → Black Heart override; names now come only from the selected server database.
- Added independent RTM and SpringRO MVP catalogs. SpringRO contains only the 19 MVPs marked in the supplied database.
- Added named presets that save the complete application configuration and selected server databases.
- Switching presets restarts RoAura automatically with the selected configuration.

- Fixed the primary cause of intermittent packet tracking loss: saving settings, moving overlays, hiding the window and completing ID learning no longer restart Npcap or clear the TCP/equipment session when the capture endpoint has not changed.
- Npcap is now restarted only after an actual enabled/IP/port change or an explicit Npcap check. A real capture-session change resets stale AID and packet-derived overlay state safely.
- A missed TCP segment no longer blocks the stream waiting forever. RoAura drops only the incomplete packet tail and immediately resynchronizes on following data.
- Reused TCP connections with restarted sequence numbers are detected and recovered instead of being mistaken for endless retransmissions.
- Npcap adapters that stop after a VPN, ExitLag or route transition are reopened automatically without requiring an AID reset or character relog.
- Equipment identity caches now survive every ordinary UI save, so a successful learning event is not erased immediately and later swaps remain observable while RO is inactive.

## 2.5.3

- Fixed tracked equipment remaining in `not equipped` after a valid `0x0999` event. Matching now uses strict priority: exact variant fingerprint, then current-session inventory index plus Item ID, then Item ID only for legacy entries without a fingerprint.
- The previous item in a wear slot is no longer cleared before RoAura has fully resolved the incoming equipment event; a tracked target is then selected using the prioritized matcher.
- Removed the two-second post-login suppression that could discard a legitimate equip action and make learning succeed only intermittently.
- Equipment state continues to be maintained by packet events independently of which application currently owns keyboard focus.
- Added TCP sequence reassembly and cross-adapter retransmission deduplication. Split packets are processed in order, while delayed duplicates from Ethernet, loopback, ExitLag or VPN adapters can no longer restore stale equipment state after Alt-Tab.
- Added detailed logging for fully resolved but unmatched equipment packets.

## 2.5.2

- Unified the equipment identity cache across every Npcap adapter. Inventory packets captured on Ethernet, loopback, ExitLag or VPN interfaces can now resolve equip acknowledgements captured on another adapter.
- Added a pending equipment-event queue: if `0x0999`/`0x099A` arrives before the inventory identity table, the event is replayed with the complete Item ID, refine, cards and options as soon as the identity becomes available.
- Suppressed unidentified equipment events instead of letting them incorrectly clear the currently displayed item in the same wear slot.
- Capture generations now reject late packets from an obsolete adapter session after automatic IP/port switching.

## 2.5.1

- Fixed equipment learning after a cache-miss: the failed attempt is now disarmed before a relog, so login synchronization can no longer replace the selected entry with another equipped item (commonly the weapon).
- Equipment fields are committed only after Item ID and the complete variant fingerprint have been resolved; incomplete or false packets no longer overwrite the current entry.
- Inventory snapshots remain available for restoring overlay state but no longer count as a deliberate learning action.
- Ignored the short burst of repeated equip acknowledgements that some clients send immediately after an inventory snapshot during login.
- Fixed stale 20-second learning timers so an older failed attempt cannot cancel a newer retry for the same entry.
- Added rejection and logging for implausible unresolved equipment indexes caused by packet-ID byte patterns inside unrelated TCP data.

## 2.5.0

- Added a configurable icon-to-background gap to Cooldowns, Buff/Debuff notifications, Buff Panel groups, Reminder and Equipment; `0 px` gives the tightest image fill.
- Added automatic IP/port detection from established TCP connections owned by configured Ragnarok processes, plus a manual `Detect now` action and periodic endpoint refresh.
- Replaced left navigation glyphs with the supplied seven 50×50 Ragnarok-style PNG icons.
- Fixed the RTM `0x0B39` inventory type: `0` is inventory and `1` is cart. The previous mapping discarded the equipment identity table, leaving only Index and Slot.
- Equipment identity is now also cached from `0x0B41` item-add packets, including Item ID, refine, grade, four cards and random options.
- Normalized random-option fingerprints across inventory-list and item-add packets.

## 2.4.0

- Fixed RTM equipment inventory parsing by supporting both 67-byte pre-grade and 68-byte grade-aware `0x0B39` item records.
- Increased TCP carry storage so large inventory packets can be reconstructed instead of losing their header between network segments.
- Equipment learning now stores a variant fingerprint containing Item ID, refine level, grade, four card IDs and random options.
- Items with the same base Item ID but different cards, refinement or options can now be tracked independently.
- Added a readable detected-item field using the bundled RTM item and card names.

## 2.3.3

- Added a compatibility rendering mode that keeps WPF and the transparent overlay off the GPU used by legacy Ragnarok Direct3D clients and dgVoodoo.
- Equipment, status and skill learning no longer restart every Npcap adapter when packet capture is already running.
- Reduced the overlay refresh rate from 20 to 10 updates per second to lower compositor load without affecting packet processing or displayed cooldown accuracy.

## 2.3.2

- Restored the custom title-bar maximize/restore button, including the matching window-state glyph.
- Fixed the constrained scrollbar in ComboBox drop-down lists; the track now uses the full available height and keeps a usable thumb size.
- Introduced a Ragnarok-inspired typography hierarchy: Palatino Linotype for display and section titles, Trebuchet MS for navigation, labels and button captions.

## 2.3.1

- Added the first `Ragnarok Remastered` visual pass: custom window chrome, buttons, fields, selectors, checkboxes, tables, cards and scrollbars.
- Rebuilt the Cooldowns page as the reference design for the remaining modules.
- Added distinct primary, gold, danger, ghost and placement-control states.
- Removed the duplicate About button from the bottom bar; About remains in the left navigation.

## 2.3.0

- Rebuilt the settings window in a light Ragnarok Online-inspired blue/parchment style.
- Added persistent left navigation for Cooldowns, Buffs / Debuffs, Reminder, Equipment, MVP Timers and Loot / Zeny / EXP.
- Removed the separate right-side preview cards and widened the practical settings area.
- Preserved every existing packet-capture, ID-learning, overlay-placement and notification control.

## 2.2.2

- Added `Reset session` for farming statistics. It clears accumulated EXP/Zeny and elapsed rate time without resetting AID, current EXP, the level requirement or packet capture.
- A fresh statistics session begins with the next EXP or Zeny event, preventing long idle periods from permanently distorting hourly rates and time-to-level estimates.

## 2.2.1

- Added a configurable 1–60 second refresh interval for farming statistics; the default is 5 seconds to reduce visual noise.
- Added numbered groups and group placement mode for XP/hour, time-to-level and Zeny/hour indicators.
- Moved `Short names` and `READY label` from global settings into the Cooldowns tab.

## 2.2.0

- Fixed RTM Item ID 12333 so loot notifications display `Black Heart` instead of a numeric fallback.
- Expanded the bundled RTM item catalog with item categories and separate configurable colors for Equip, Card, Loot and Consumables.
- Added independently configurable XP/hour, time-to-level and Zeny/hour overlay indicators with individual enable flags and mouse placement.
- Fixed the Loot / Zeny / EXP General Settings help text so it wraps inside the visible settings area instead of forcing horizontal scrolling.

## 2.1.1

- Fixed a startup crash caused by a two-way WPF binding to the read-only reward channel name.
- Added a visible fatal-error dialog and detailed `debug.log` entry for future UI startup failures.

## 2.1.0

- Added packet-based inventory notifications with RTM item names and aggregation by Item ID, so repeated pickups become one `Item xN` line.
- Added aggregated positive Zeny notifications for rapid multi-monster rewards.
- Added Base/Job EXP notifications with the gained amount and percentage of the current level requirement.
- EXP safely omits the percentage until the server has supplied the current level requirement.
- Loot, Zeny and EXP now have independent colors, enable flags, display order and numbered notification groups.
- Every reward group has independent position, text size, duration, aggregation window, vertical gap and maximum visible line count, plus mouse placement and a test preview.
- Bundled the 3,827-entry RTM item catalog in both portable and installer releases.

## 2.0.1

- Fixed RTM equipment learning: `0x0999`/`0x099A` acknowledgements now use RTM/rAthena's inverted result semantics, and the `0x0B39` inventory packet supplies the Item ID mapping.
- Replaced the generic monster catalog with the 95 MVP records from RTM `db-mobs.json`; search now happens directly inside the editable MVP field by name or ID.
- MVP timer overlay is hidden whenever there are no running timers.
- Added an optional per-timer completion sound, volume control, and sound test.

## 2.0.0

- Added the Equipment overlay with packet-based learning, Item ID/inventory index/wear-slot tracking, icon/text appearance settings, individual/group placement, and live equipped state.
- Added independent MVP Timers with an editable JSON monster catalog, name/ID search, manual duration, restart/reset controls, a top-to-bottom overlay list, movable panel, and configurable visibility hotkey.
- Buffs / Debuffs now use the server-provided remaining duration. Active-effect icons can show a numeric countdown, remaining-time fill, both, or neither.
- Settings migration keeps existing cooldowns, effects, reminders, panel groups, hotkeys, and positions intact.
- Added Russian and English UI strings and updated both user guides for the new modules.

## 1.2.3

- Fixed stretched editor fields in Cooldowns and Reminder: every settings row now uses automatic height and every editor has a stable 28 px height.
- Added explicit four-sided borders to all text fields.
- Renamed ready/cooldown and active/inactive values so each label clearly states that it controls opacity.
- Split Buff Panel position/size and opacity settings into separate rows for cleaner spacing.
- Reflowed Reminder appearance into a vertical form so long color labels are never clipped.
- Removed the duplicated in-window About heading and simplified the development year to `2026`.

## 1.2.2

- Rebuilt the main layout so tabs, action log and footer never overlap.
- Added dedicated, scrollable settings cards to all three tabs.
- Cooldowns now has detailed main parameters, appearance and icon preview panels without removing table columns.
- Reminder now uses the same structured layout with a centered preview.
- Buffs / Debuffs appearance, sound and Buff Panel settings have consistent spacing and no longer collide when the window is resized.
- Separated packet capture status from the last-action log and added safe text trimming.

## 1.2.1

- Replaced exclusive Windows hotkey registration with non-reserving key polling; startup F8/F9/ESC conflict warnings are gone.
- Added configurable hotkeys for settings, overlay visibility and finishing placement.
- Restored the Buff Panel as independent numbered groups. Each group lays effects left-to-right and has its own position, icon size, and active/inactive opacity.
- Buff/debuff notifications now stack downward independently inside each numbered group.
- Expanded Reminder appearance: optional icon, background and border, independent icon/text sizes, colors, opacity, and centered placement.
- Fixed clipped links in the About window and updated the displayed version.
- Preserved separate appeared/disappeared sounds and volume controls.
- Discord: http://discord.gg/aleriontv
