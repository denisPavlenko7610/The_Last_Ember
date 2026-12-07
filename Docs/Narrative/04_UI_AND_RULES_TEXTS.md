# Interface, hints and settings

The full set of proposed functional texts in Russian. EN/UK and context are in the JSON. Key names are tentative except the already approved `story.*`. Use the real IDs of the existing localization and a mapping table instead of duplicating.

- An action button is shown only when the action exists, or it explains why it is blocked. Do not hide why a form action is not allowed.
- A success message only after a successful operation. An empty inventory, a save error or a missing DLC must not be masked by "success" text.
- With needs disabled, do not show warnings/meters. Hide unsupported settings. `manualSaveMode` is Full in this catalog; it can move to Demo if the implementation is confirmed. `permadeath` — Later.
- Do not duplicate repair costs, need values or bonuses in a string: format the real data from definitions and WorldRules. `{title}`, `{current}`, `{total}`, `{day}`, `{time}`, `{stat}`, `{value}` are named tokens; check compatibility with the localization system. Do not translate tokens; do not use `string.Format` directly for named arguments without an adapter.
- RU/EN/UK must fit in the existing UI Toolkit: test 720p, 1080p and enlarged scale; wrapping and accessibility matter more than decoration.

## Functional strings

| Key | Stage | Context | RU text |
|---|---|---|---|
| `ui.action.interact` | P0 | Interaction prompt | Взаимодействовать |
| `ui.action.remember` | P0 | Available mark | Запомнить след |
| `ui.action.inspect` | P0 | Inspect | Осмотреть |
| `ui.action.restore` | P0 | Repair | Восстановить |
| `ui.action.open` | P0 | Container/door | Открыть |
| `ui.action.take` | P0 | Pickup | Взять |
| `ui.action.ignite` | P0 | Extinguished hearth | Разжечь очаг |
| `ui.action.human` | P0 | Spirit at night at an active hearth | Принять человеческий облик |
| `ui.action.spirit` | P0 | Human at night at an active hearth | Принять облик духа |
| `ui.action.save` | P0 | Valid manual save | Сохранить мир |
| `ui.action.continue` | P0 | After menu/pause | Продолжить |
| `ui.form.human` | P0 | HUD | Человек |
| `ui.form.spirit` | P0 | HUD | Дух |
| `ui.form.ember` | P0 | State | Искра |
| `ui.form.verdant` | Demo | After unlock | Смоляной дух |
| `ui.form.stone` | Full | After unlock | Каменный дух |
| `ui.phase.day` | P0 | HUD | День |
| `ui.phase.dusk` | P0 | HUD | Сумерки |
| `ui.phase.night` | P0 | HUD | Ночь |
| `ui.phase.dawn` | P0 | HUD | Рассвет |
| `ui.warn.dusk` | P0 | Once per dusk | Сумерки. Вне укрытия облик изменится. |
| `ui.warn.unprotected` | P0 | Grace period started; disappears on cancel | В темноте человеческий облик исчезнет. |
| `ui.warn.hearth_out` | P0 | Hearth went out at night; priority over unprotected | Очаг погас. Человеческий облик больше не защищён. |
| `ui.info.sanctuary` | P0 | Human at night in sanctuary, first entry | Очаг удерживает твой облик. |
| `ui.info.spirit` | P0 | After the first transformation, not together with story.first_shift | Ты видишь следы, которых не видел днём. |
| `ui.info.remembered` | P0 | Successful remembering | Место запомнено. |
| `ui.info.dawn_marked` | P0 | Dawn after remembered, while the cache is not found | Отметка осталась. Вернись сюда человеком. |
| `ui.error.human_required` | P0 | Tool/craft/repair ban | Для этого нужен человеческий облик. |
| `ui.error.spirit_required` | P0 | Track unavailable to Human | Этот след виден только духу. |
| `ui.error.night_required` | P0 | Daytime attempt to read a night mark | Вернись после наступления ночи. |
| `ui.error.sanctuary_required` | P0 | Manual form change outside a valid area | Нужен действующий очаг в укрытии. |
| `ui.error.combat` | P0 | On state change, rest, save per the rules | Сначала уйди от опасности. |
| `ui.error.materials` | P0 | Operation not performed; list separately | Не хватает материалов. |
| `ui.error.inventory_full` | P0 | Output left in a container/the world | Инвентарь заполнен. Освободи место. |
| `ui.error.already_taken` | P0 | Repeat inspection of a unique cache | Здесь больше ничего нет. |
| `ui.info.saved` | P0 | Only after a successful write | Мир сохранён. |
| `ui.error.save_failed` | P0 | Write error; do not mention the backup without checking | Не удалось сохранить мир. Проверь доступ к файлам и свободное место. |
| `ui.error.load_failed` | P0 | Load error | Не удалось загрузить сохранение. |
| `ui.menu.journal` | P0 | Tab | Журнал |
| `ui.menu.map` | P0 | Tab | Карта |
| `ui.menu.inventory` | P0 | Tab | Инвентарь |
| `ui.quest.new` | P0 | Short notification with the name substituted | Новая запись: {title} |
| `ui.quest.updated` | P0 | If there is a new goal, not on reload | Цель обновлена |
| `ui.quest.completed` | P0 | One-time completion | Завершено: {title} |
| `ui.action.rest` | Demo | Rest | Отдохнуть |
| `ui.action.refuel` | Demo | Hearth | Добавить топливо |
| `ui.action.set_home` | Demo | Safe point | Закрепить точку возвращения |
| `ui.action.plant` | Demo | Empty garden bed | Посадить |
| `ui.action.harvest` | Demo | Ripe crop | Собрать урожай |
| `ui.action.craft` | Demo | Recipe | Изготовить |
| `ui.action.cook` | Demo | Food recipe | Приготовить |
| `ui.action.eat` | Demo | Food | Съесть |
| `ui.action.build` | Demo | Building | Построить |
| `ui.action.rotate` | Demo | Preview | Повернуть |
| `ui.action.cancel` | Demo | Preview/menu | Отмена |
| `ui.action.echo_sight` | Demo | Ability after implementation | Эхо-взгляд |
| `ui.action.pulse` | Demo | Ability | Духовный импульс |
| `ui.info.home_set` | Demo | After the actual change | Точка возвращения установлена. |
| `ui.info.recipe` | Demo | Recipe unlocked | Новый рецепт: {title} |
| `ui.info.form_unlocked` | Demo | State actually unlocked | Новое состояние духа: {title} |
| `ui.error.cooldown` | Demo | Ability unavailable | Способность ещё восстанавливается. |
| `ui.error.build_blocked` | Demo | Invalid placement | Здесь нельзя разместить постройку. |
| `ui.error.exit_blocked` | Demo | The build blocks a mandatory exit | Постройка перекрывает проход. |
| `ui.error.room_incomplete` | Demo | Sanctuary check after D06 | Для укрытия нужны стены, крыша и действующий очаг. |
| `ui.warn.door_open` | Demo | Only with a real threat at an open door | Дверь открыта. Враги могут войти. |
| `ui.warn.fuel_low` | Demo | Remaining fuel threshold | В очаге мало топлива. |
| `ui.farm.empty` | Demo | Garden bed | Грядка пуста. |
| `ui.farm.growing` | Demo | Growth | Растёт |
| `ui.farm.ripe` | Demo | Ripeness | Готово к сбору |
| `ui.farm.moon_wait` | Demo | Bud waiting for a suitable window | Бутон раскроется в лунную ночь. |
| `ui.farm.seed_missing` | Demo | No seed | Нет подходящего семени. |
| `ui.info.echo_none` | Demo | Echo sight, no active track in range | Поблизости нет явных следов. |
| `ui.info.nocturnal_mark` | Demo | Forewarning without exact coordinates | Сегодня ночью у старой дороги может появиться отголосок. |
| `ui.warn.hunger` | Demo | Only with food enabled | Ты голоден. Поешь, пока есть возможность. |
| `ui.warn.health` | Demo | Low health | Мало здоровья. Найди безопасное место. |
| `ui.death.title` | Demo | Death screen | Дорога ещё не закончена |
| `ui.death.respawn` | Demo | Button after choosing a safe point | Вернуться к убежищу |
| `ui.death.bag` | Demo | Only if a bag actually appeared | Часть вещей осталась там, где ты погиб. |
| `ui.weather.clear` | Demo | HUD | Ясно |
| `ui.weather.rain` | Demo | HUD | Дождь |
| `ui.weather.fog` | Demo | HUD | Туман |
| `ui.night.normal` | Demo | Calendar | Обычная ночь |
| `ui.night.echo` | Demo | Calendar | Ночь отголосков |
| `ui.night.moon` | Demo | Calendar | Лунная ночь |
| `ui.warn.rain` | Demo | Forewarning | Приближается дождь. |
| `ui.warn.fog` | Demo | Forewarning | Ожидается туман. Держись знакомых ориентиров. |
| `ui.menu.settings` | Demo | Menu | Настройки |
| `ui.menu.world_rules` | Demo | Creation/world menu | Правила мира |
| `ui.menu.almanac` | Demo | Tab | Альманах |
| `ui.menu.crafting` | Demo | Tab | Ремесло |
| `ui.menu.new_world` | Demo | Button | Создать мир |
| `ui.menu.load_world` | Demo | Button | Загрузить мир |
| `ui.menu.exit_save` | Demo | When saving is possible | Сохранить и выйти |
| `ui.mode.cozy` | Demo | Preset | Уютный |
| `ui.mode.cozy_desc` | Demo | Preset | Меньше угроз. Больше времени для дома и путешествий. |
| `ui.mode.standard` | Demo | Preset | Обычный |
| `ui.mode.standard_desc` | Demo | Preset | Выживание, приключения и ночные открытия. |
| `ui.mode.custom` | Demo | Preset | Пользовательский |
| `ui.mode.echo_exception` | Demo | With random events Off | Сюжетные ночи останутся доступными. |
| `ui.demo.end_title` | Demo | After a finished chapter, not after Q01 P0 | Дорога продолжается |
| `ui.demo.end_body` | Demo | At the real demo boundary | Ты открыл путь из Шепчущего леса. За его пределами ждут другие дороги. Здесь можно продолжать жить и исследовать. |
| `ui.demo.wishlist` | Demo | Before release and when a link is available | Добавить полную игру в желаемое |
| `ui.demo.store` | Demo | After release and when a link is available | Открыть страницу полной игры |
| `ui.demo.stay` | Demo | After the demo ends | Остаться в лесу |
| `ui.warn.cold` | Full | When the need is active | Ты замерзаешь. Найди тепло или укрытие. |
| `ui.warn.fatigue` | Full | When fatigue is enabled | Нужен отдых. |
| `ui.warn.wet` | Full | When wetness is enabled | Ты промок. У огня можно высохнуть. |
| `ui.warn.spoilage` | Full | When spoilage is enabled, for food | Эта еда скоро испортится. |
| `ui.farm.cold_wait` | Full | Northern plant, growth paused | Слишком холодно. Рост приостановлен. |
| `ui.weather.snow` | Full | HUD | Снег |
| `ui.weather.blizzard` | Full | HUD | Метель |
| `ui.warn.blizzard` | Full | Forewarning | Приближается метель. Подготовь запас топлива. |
| `ui.night.star` | Full | Calendar | Звёздная ночь |
| `ui.night.fog` | Full | Calendar | Туманная ночь |
| `ui.night.restless` | Full | Calendar | Беспокойная ночь |
| `ui.warn.restless` | Full | Forewarning | Сегодня ночью дозорные будут особенно активны. |
| `ui.mode.hard` | Full | Preset | Суровый |
| `ui.mode.hard_desc` | Full | Preset | Усталость, влажность и свежесть еды требуют внимания. |
| `ui.mode.merciless` | Full | Preset | Безжалостный |
| `ui.mode.merciless_desc` | Full | Preset | Больше угроз, меньше ресурсов. Ручной сейв у безопасного огня. |
| `ui.error.manual_save` | Full | AtFire, outside a safe place | Ручное сохранение доступно у безопасного огня. |
| `ui.full.ending_title` | Full | Finale | Дорога домой |
| `ui.full.ending_continue` | Full | Button | Продолжить путешествие |
| `ui.full.ending_credits` | Full | Button | Титры |
| `ui.dlc.missing` | Full | Required content missing, the original save is kept | Для этой области недоступно необходимое дополнение. |
| `ui.rules.off` | Demo | Frequency value | Выкл. |
| `ui.rules.low` | Demo | Frequency value | Редко |
| `ui.rules.normal` | Demo | Frequency value | Обычно |
| `ui.rules.high` | Demo | Frequency value | Часто |
| `ui.rules.reset` | Demo | Button | Сбросить к пресету |
| `ui.rules.apply` | Demo | Button | Применить правила |
| `ui.rules.confirm` | Demo | Preset change dialog | Применить изменённые правила к этому миру? |
| `ui.rules.next_day` | Demo | Day length change | Новая длительность суток вступит в силу со следующего дня. |
| `ui.rules.seed` | Demo | World creation field | Семя мира |
| `ui.rules.seed_locked` | Demo | After creation | Семя нельзя изменить после создания мира. |
| `ui.rules.anywhere` | Demo | Save anywhere | В любом месте |
| `ui.rules.safe_fire` | Demo | Save at a fire | У безопасного огня |
| `ui.rules.group.survival` | Demo | Tab | Выживание |
| `ui.rules.group.world` | Demo | Tab | Мир и погода |
| `ui.rules.group.combat` | Demo | Tab | Противники |
| `ui.rules.group.farming` | Demo | Tab | Ресурсы и ферма |
| `ui.rules.group.saves` | Demo | Tab | Сохранения |
| `ui.rules.group.help` | Demo | Tab | Помощь |
| `ui.settings.master` | Demo | Slider | Общая громкость |
| `ui.settings.music` | Demo | Slider | Музыка |
| `ui.settings.ambient` | Demo | Slider | Атмосфера |
| `ui.settings.sfx` | Demo | Slider | Звуковые эффекты |
| `ui.settings.ui` | Demo | Slider | Звуки интерфейса |
| `ui.settings.story_toasts` | Demo | Accessibility option, candidate | Атмосферные надписи |
| `ui.settings.camera_shake` | Demo | Accessibility option | Тряска камеры |
| `ui.settings.flashes` | Demo | Accessibility option | Интенсивность вспышек |
| `ui.hud.health` | Demo | Meter | Здоровье |
| `ui.hud.hunger` | Demo | Meter | Сытость |
| `ui.hud.day` | Demo | Game day number | День {day} |
| `ui.hud.night_in` | Demo | Timer | До ночи: {time} |
| `ui.hud.dawn_in` | Demo | Timer | До рассвета: {time} |
| `ui.tooltip.protected` | Demo | Key item | Не теряется при смерти. |
| `ui.tooltip.effect` | Demo | Value from data, formatted by the locale | {stat}: {value} |
| `ui.hud.warmth` | Full | Meter | Тепло |
| `ui.hud.energy` | Full | Meter | Энергия |
| `ui.hud.wetness` | Full | Meter | Влажность |
| `ui.tooltip.freshness` | Full | Remaining shelf life from data | Свежесть: {time} |
| `ui.full.import_demo` | Full | Button only when a compatible save is found | Импортировать мир из демо |
| `ui.full.import_done` | Full | Only after a successful copy | Мир импортирован. Исходное сохранение демо не изменено. |
| `ui.full.import_failed` | Full | Import error; only if the original save actually stayed unchanged | Не удалось импортировать мир. Исходное сохранение не изменено. |

## All 30 world parameters from GDD §12.1

| Key | Stage | Context | RU text |
|---|---|---|---|
| `rules.daySeconds.name` | Demo | Setting title from GDD §12.1 | Длительность дня |
| `rules.daySeconds.desc` | Demo | Setting description; show only if implemented | Время дневной фазы, включая сумерки. |
| `rules.nightSeconds.name` | Demo | Setting title from GDD §12.1 | Длительность ночи |
| `rules.nightSeconds.desc` | Demo | Setting description; show only if implemented | Время для ночных событий и духовных экспедиций. |
| `rules.hungerEnabled.name` | Demo | Setting title from GDD §12.1 | Питание |
| `rules.hungerEnabled.desc` | Demo | Setting description; show only if implemented | Нужно периодически есть. |
| `rules.hungerRate.name` | Demo | Setting title from GDD §12.1 | Расход питания |
| `rules.hungerRate.desc` | Demo | Setting description; show only if implemented | Как быстро расходуется запас питания. |
| `rules.fatigueEnabled.name` | Full | Setting title from GDD §12.1 | Усталость |
| `rules.fatigueEnabled.desc` | Full | Setting description; show only if implemented | Для восстановления энергии нужен отдых. |
| `rules.fatigueRate.name` | Full | Setting title from GDD §12.1 | Накопление усталости |
| `rules.fatigueRate.desc` | Full | Setting description; show only if implemented | Как быстро персонаж устаёт. |
| `rules.wetnessEnabled.name` | Full | Setting title from GDD §12.1 | Влажность |
| `rules.wetnessEnabled.desc` | Full | Setting description; show only if implemented | Дождь и мокрый снег могут усилить охлаждение. |
| `rules.spoilageEnabled.name` | Full | Setting title from GDD §12.1 | Порча продуктов |
| `rules.spoilageEnabled.desc` | Full | Setting description; show only if implemented | Еда постепенно теряет свежесть. |
| `rules.spoilageRate.name` | Full | Setting title from GDD §12.1 | Скорость порчи |
| `rules.spoilageRate.desc` | Full | Setting description; show only if implemented | Как быстро портится пища. |
| `rules.coldEnabled.name` | Full | Setting title from GDD §12.1 | Холод |
| `rules.coldEnabled.desc` | Full | Setting description; show only if implemented | В холодных областях требуется тепло. |
| `rules.coldRate.name` | Full | Setting title from GDD §12.1 | Потеря тепла |
| `rules.coldRate.desc` | Full | Setting description; show only if implemented | Как быстро холод снижает запас тепла. |
| `rules.fuelRate.name` | Demo | Setting title from GDD §12.1 | Расход топлива |
| `rules.fuelRate.desc` | Demo | Setting description; show only if implemented | Как быстро горящие очаги расходуют топливо. |
| `rules.enemyEnabled.name` | Demo | Setting title from GDD §12.1 | Враждебные существа |
| `rules.enemyEnabled.desc` | Demo | Setting description; show only if implemented | Отключение убирает боевые угрозы, но сохраняет сюжетные следы. |
| `rules.enemyDamage.name` | Demo | Setting title from GDD §12.1 | Урон врагов |
| `rules.enemyDamage.desc` | Demo | Setting description; show only if implemented | Сила вражеских атак. |
| `rules.enemyFrequency.name` | Demo | Setting title from GDD §12.1 | Частота врагов |
| `rules.enemyFrequency.desc` | Demo | Setting description; show only if implemented | Как часто появляются обычные противники. |
| `rules.simultaneousAttackers.name` | Full | Setting title from GDD §12.1 | Одновременные атакующие |
| `rules.simultaneousAttackers.desc` | Full | Setting description; show only if implemented | Максимум врагов, атакующих одновременно. |
| `rules.resourceYield.name` | Demo | Setting title from GDD §12.1 | Выход ресурсов |
| `rules.resourceYield.desc` | Demo | Setting description; show only if implemented | Количество обычных материалов за сбор. |
| `rules.resourceRegen.name` | Full | Setting title from GDD §12.1 | Возобновление ресурсов |
| `rules.resourceRegen.desc` | Full | Setting description; show only if implemented | Скорость восстановления возобновляемых источников. |
| `rules.cropGrowth.name` | Demo | Setting title from GDD §12.1 | Рост растений |
| `rules.cropGrowth.desc` | Demo | Setting description; show only if implemented | Скорость роста при подходящих условиях. |
| `rules.cropYield.name` | Full | Setting title from GDD §12.1 | Урожайность |
| `rules.cropYield.desc` | Full | Setting description; show only if implemented | Количество обычного урожая. Гарантированные семена сохраняются. |
| `rules.weatherFrequency.name` | Demo | Setting title from GDD §12.1 | Частота погоды |
| `rules.weatherFrequency.desc` | Demo | Setting description; show only if implemented | Как часто меняются необязательные погодные условия. |
| `rules.fogEnabled.name` | Demo | Setting title from GDD §12.1 | Туман |
| `rules.fogEnabled.desc` | Demo | Setting description; show only if implemented | Туман может сокращать дальность видимости. |
| `rules.blizzardFrequency.name` | Full | Setting title from GDD §12.1 | Частота метелей |
| `rules.blizzardFrequency.desc` | Full | Setting description; show only if implemented | Как часто метели приходят в холодные регионы. |
| `rules.randomNightEvents.name` | Demo | Setting title from GDD §12.1 | Случайные ночные события |
| `rules.randomNightEvents.desc` | Demo | Setting description; show only if implemented | Частота необязательных ночей. Сюжетные события не отключаются. |
| `rules.manualSaveMode.name` | Full | Setting title from GDD §12.1 | Ручное сохранение |
| `rules.manualSaveMode.desc` | Full | Setting description; show only if implemented | Везде или у безопасного огня. Сохранение при выходе остаётся доступным. |
| `rules.autosaveSeconds.name` | Full | Setting title from GDD §12.1 | Интервал автосохранения |
| `rules.autosaveSeconds.desc` | Full | Setting description; show only if implemented | Промежуток между плановыми автосохранениями. |
| `rules.deathDropPercent.name` | Demo | Setting title from GDD §12.1 | Потери при смерти |
| `rules.deathDropPercent.desc` | Demo | Setting description; show only if implemented | Доля обычных ресурсов, оставляемых в мешке. Ключевые предметы защищены. |
| `rules.questHints.name` | Demo | Setting title from GDD §12.1 | Подсказки заданий |
| `rules.questHints.desc` | Demo | Setting description; show only if implemented | Показывать дополнительные указания к текущей цели. |
| `rules.questMarkers.name` | Demo | Setting title from GDD §12.1 | Метки заданий |
| `rules.questMarkers.desc` | Demo | Setting description; show only if implemented | Показывать доступные ориентиры на карте. |
| `rules.permadeath.name` | Later | Setting title from GDD §12.1 | Окончательная смерть |
| `rules.permadeath.desc` | Later | Setting description; show only if implemented | После гибели мир помечается завершённым. Не удаляет резервную копию. |
