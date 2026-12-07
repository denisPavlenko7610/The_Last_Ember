# World narrative texts

The Russian reading version of the full narrative catalog. English and Ukrainian variants are in `05_LOCALIZATION_CATALOG.json`. Each context is a proposed binding to a place, event or item. Not all objects exist now. Do not replace the GDD geography for the sake of lines.

A find text must not block actions; the player decides whether to read it. Do not repeat optional lines on every load. Short thoughts need no voice-over, and echoes need no NPC dialogue: a phrase from memory on approach/inspection. Show texts about rules and properties only when the corresponding functionality exists.

## The eight canonical GDD lines

| Key | Stage | Context | RU text |
|---|---|---|---|
| `story.awake` | P0 | First control at the cart; optional thought | Кажется, здесь когда-то проходила дорога. |
| `story.first_shift` | P0 | First actual transformation, once | Фонарь погас. Но свет остался в тебе. |
| `story.bridge.echo` | P0 | Q01: first track recording | Он всё ещё пытается перейти на другой берег. |
| `story.bridge.done` | P0 | Q01: successful repair | Сегодня дорога ведёт дальше. |
| `story.valley.memory` | Full | Q05: memory of closing the gates | Мы закрыли ворота. Думали, что так спасём дома. |
| `story.warden` | Full | Q11: the warden's memory | Если кто-то найдёт этот свет, пусть не гасит его. |
| `story.identity` | Full | Q12: after discovering the memory of the shell being passed on | Это не чужой облик. Это память, которую тебе доверили. |
| `story.ending` | Full | Q12: after the travelers are freed | Они наконец нашли дорогу домой. |

## Notes, inscriptions and observations

| Key | Stage | Context | RU text |
|---|---|---|---|
| `lore.forest.cart` | Demo | The cart at the start; optional, no spoiler | На дне ящика осталась дорожная пыль. На крышке — три короткие риски. |
| `lore.forest.table` | Demo | Two cups in the house | Две чашки. Одна стоит ближе к окну, словно кто-то ждал гостя. |
| `lore.forest.door` | Demo | Inscription at the threshold | Если вернёшься поздно, не стучи. Огонь оставлю. |
| `lore.forest.bench` | Demo | Bench by the lake | Здесь лучше всего слышно, как ветер проходит над водой. |
| `lore.forest.bridge_note` | Demo | Next to the mechanism after the Q01 repair | Пружину убрал под плиту. До утра никто мост не тронет. |
| `lore.forest.stone` | Demo | Road sign near the waymarker | Не гаси чужой огонь. На дороге он может стать твоим. |
| `lore.forest.garden` | Demo | Stone marker by the garden | Лунолист срезать только после раскрытия. Семена оставить для следующего путника. |
| `lore.forest.cellar` | Demo | Shelf, Q04 | Сухое — наверх. Мокрое — к двери. Ключ не прятать под ковриком, как в прошлый раз. |
| `lore.forest.wall` | Demo | A child's or household notch, no separate model | Семь рисок роста на дверном косяке. Восьмая осталась недорезанной. |
| `lore.forest.lantern` | Demo | Hook at a roadside shelter | Для тех, кто идёт после нас. |
| `lore.forest.shelf` | Demo | A note among the furniture | Взял одеяло. Верну, когда доберусь до долины. |
| `lore.forest.milestone` | Demo | Old waymarker after Q03 | До долины — один долгий день. До дома — сколько понадобится. |
| `lore.valley.orders` | Full | The miller's board, Q06 | Два мешка муки для заставы. Один для дороги. Остальное заберут утром. |
| `lore.valley.wheel` | Full | Mill mechanism | Колесо остановили не из-за поломки. Крепление снято аккуратно. |
| `lore.valley.market` | Full | Empty market stall | На доске цены. Последняя запись — «для путников бесплатно». |
| `lore.valley.orchard` | Full | Sign by a row of trees | Если не вернёмся к осени, соберите плоды. Не дайте саду пропасть. |
| `lore.valley.gate_order` | Full | After the second Q05 mark, not earlier | Приказ: закрыть ворота до окончания ритуала. Не размыкать печати по отдельности. |
| `lore.valley.gate_margin` | Full | Next to the order | А если люди ещё в пути? |
| `lore.valley.caravan` | Full | Crate at the fork | Возчик сменил маршрут. Кто-то нарисовал на крышке вторую дорогу, в обход ворот. |
| `lore.valley.seeds` | Full | The gardener's shelf | Семена на весну. Не тратить весь запас, даже если будет голодно. |
| `lore.valley.camp` | Full | Caravan campfire | Семь человек. Восемь кружек. Последнюю взяли для того, кого встретим по дороге. |
| `lore.valley.workshop` | Full | After Q05, does not reveal the finale | Память удерживает форму, пока хотя бы один из знаков отвечает на зов. |
| `lore.valley.seal` | Full | At the stone seal | Камень хранит не голос, а прикосновение. |
| `lore.valley.route` | Full | On the signpost | Через мельницу быстрее. Через пост надёжнее. |
| `lore.north.mittens` | Full | Post shelf, Q10 | Сушить у огня. Забрать утром. |
| `lore.north.fuel` | Full | Crate by the hearth | Оставь последние поленья тому, кто придёт после тебя. |
| `lore.north.first_post` | Full | First post | Вижу огонь второго поста. Дорога открыта. |
| `lore.north.second_post` | Full | Second post | Первый отвечает. Третий молчит. Ждём. |
| `lore.north.third_post` | Full | Third post | Огни погасли в обратном порядке. Не оставляйте вехи поодиночке. |
| `lore.north.shelter` | Full | Old shelter by the cliff | Снегом занесло дорогу, но не забыли путь. |
| `lore.north.warden_desk` | Full | At the warden's desk after Q11 | Если никто не придёт, придётся искать того, кто сможет пройти между огнями. |
| `lore.north.last_ritual` | Full | Only after Q12 remembered | Оболочку доверяю тому, кто сможет нести её дальше. Пускай он сам выберет дорогу. |
| `lore.north.empty_lantern` | Full | After the Q12 memory | Фонарь пуст. Знакомый знак на оправе светится в такт твоему ядру. |
| `lore.north.after` | Full | Only after the finale | В снегу остались следы. В этот раз они уходят вдаль. |

## Echo lines

| Key | Stage | Context | RU text |
|---|---|---|---|
| `echo.bridge.01` | Demo | Q01; next to the slab; instead of voice-over, not together with story.bridge.echo | Успеть бы до темноты… |
| `echo.bridge.02` | Demo | Q01; after the repair, the first following night | Вот она. Дорога домой. |
| `echo.gardener.01` | Demo | Q02; at the bud | Не сейчас. Когда взойдёт луна. |
| `echo.cellar.01` | Demo | Q04; track by the crates | Ключ здесь. Утром заберу. |
| `echo.waystone.01` | Demo | Q03; waymarker | Дальше по дороге. До следующего огня. |
| `echo.caravan.01` | Full | Q05; first fork | Через мельницу быстрее. |
| `echo.caravan.02` | Full | Q05; second fork | Нет. Дождёмся остальных у поста. |
| `echo.caravan.03` | Full | Q05; after the second mark | Ворота закрыты. Нас не слышат. |
| `echo.miller.01` | Full | Q06; track by the workshop | До утра хватит. Потом починю. |
| `echo.orchard.01` | Full | Q07; orchard | Один мешок оставим здесь. |
| `echo.camp.01` | Full | Q09; camp | Ещё немного. Скоро разрешат идти. |
| `echo.post.01` | Full | Q10; post | Положи дрова ближе к двери. |
| `echo.warden.01` | Full | Q11; first waymarker | Первый огонь вижу. |
| `echo.warden.02` | Full | Q11; third waymarker | Не отвечает. Нужно вернуться. |
| `echo.warden.03` | Full | Q12; after the memory | Теперь ты можешь идти сам. |
| `echo.final.01` | Full | Q12; only after activation | Открыто. Идём. |

## Short atmospheric thoughts

| Key | Stage | Context | RU text |
|---|---|---|---|
| `ambient.home.first_fire` | Demo | Fire lit for the first time; after the hint | Здесь можно остаться до утра. |
| `ambient.home.first_rest` | Demo | First successful rest | Наконец-то можно не спешить. |
| `ambient.home.rain` | Demo | Inside the house during the first rain | Дождь стучит по крыше. |
| `ambient.home.first_chest` | Demo | After the first chest is placed | Теперь не всё нужно носить с собой. |
| `ambient.home.first_crop` | Demo | After the first harvest of any crop | У этого места появилось будущее. |
| `ambient.home.return` | Demo | Returning after the first night outing | Знакомый огонь виден издалека. |
| `ambient.forest.dawn` | Demo | Rare thought at dawn, not the first hint | Птицы снова здесь. |
| `ambient.forest.fog` | Demo | First fog in the forest | В тумане лес кажется гораздо больше. |
| `ambient.forest.echo` | Demo | First visible Ranger, without a goal | Он не смотрит на тебя. Он смотрит на дорогу. |
| `ambient.forest.echo_end` | Demo | The traveler left before the mark; only if the track is available | Отголосок исчез, но след ещё здесь. |
| `ambient.forest.bridge_again` | Demo | First walk across the bridge after the repair | Ещё вчера здесь заканчивалась дорога. |
| `ambient.forest.moon` | Demo | First visible bud on a moon night | Листья тянутся не к солнцу. |
| `ambient.spirit.ember` | Demo | First use of the Spark in Demo | Тепло исходит не от фонаря. |
| `ambient.spirit.verdant` | Demo | First Verdant detection, after unlock | Трава едва заметно отвечает на твоё присутствие. |
| `ambient.valley.mill` | Full | After the wheel starts turning | Снова слышна вода и скрип дерева. |
| `ambient.valley.orchard` | Full | On first entering the orchard | Даже без садовника деревья пережили столько осеней. |
| `ambient.valley.road` | Full | First walk along the restored highway | Дорога стала короче. Мир — немного ближе. |
| `ambient.north.snow` | Full | First snow in the region | Снег скрывает камни, но не их память. |
| `ambient.north.fire` | Full | After the first northern post | Огонь здесь кажется ярче, чем в лесу. |
| `ambient.north.storm_end` | Full | After the first completed blizzard | Снова видно дорогу. |
| `ambient.spirit.stone` | Full | First safe use of Stone | Камень больше не кажется холодным. |
| `ambient.ending.home` | Full | First return home after the finale | Теперь здесь есть куда возвращаться. |
| `ambient.ending.night` | Full | First night after the finale | Ночь всё ещё полна голосов. Но не все зовут на помощь. |

## Place names and signposts

| Key | Stage | Context | RU text |
|---|---|---|---|
| `sign.forest.home` | Demo | Shelter, after discovery | Дорожное убежище |
| `sign.forest.bridge` | Demo | At the crossing | Старая переправа |
| `sign.forest.lake` | Demo | By the lake | Тихое озеро |
| `sign.forest.garden` | Demo | After the POI is discovered | Лунный сад |
| `sign.forest.waystone` | Demo | At the waymarker | Путевой камень |
| `sign.forest.cellar` | Demo | By the Q04 house | Дом у дороги |
| `sign.region.forest` | Demo | Region name | Шепчущий лес |
| `sign.region.valley` | Demo | Transition/map | Янтарная долина |
| `sign.region.north` | Full | Map after Q09 | Северная застава |
| `sign.valley.mill` | Full | Mill | Старая мельница |
| `sign.valley.orchard` | Full | Garden | Сад хранителей |
| `sign.valley.camp` | Full | Camp | Караванный привал |
| `sign.valley.fork` | Full | Fork | Две дороги |
| `sign.north.post1` | Full | First post | Первый пост |
| `sign.north.post2` | Full | Second post | Второй пост |
| `sign.north.post3` | Full | Third post | Третий пост |
| `sign.north.sanctuary` | Full | Final shrine | Последняя веха |

## Item names and descriptions

| Key | Stage | Context | RU text |
|---|---|---|---|
| `item.wood.name` | P0 | Name of an existing or approved item; candidate ID, map to the real one | Древесина |
| `item.wood.desc` | P0 | Short description; numeric effects separately from the definition | Для огня, ремонта и простых построек. |
| `item.stone.name` | P0 | Name of an existing or approved item; candidate ID, map to the real one | Камень |
| `item.stone.desc` | P0 | Short description; numeric effects separately from the definition | Основа очагов и прочных сооружений. |
| `item.bridge_part.name` | P0 | Name of an existing or approved item; candidate ID, map to the real one | Деталь моста |
| `item.bridge_part.desc` | P0 | Short description; numeric effects separately from the definition | Старая деталь переправы. Нужна для ремонта моста. |
| `item.fiber.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Волокно |
| `item.fiber.desc` | Demo | Short description; numeric effects separately from the definition | Гибкие растительные нити для ремесла. |
| `item.resin.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Смола |
| `item.resin.desc` | Demo | Short description; numeric effects separately from the definition | Липкая янтарная смола для фонарей и деталей. |
| `item.berries.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Ягоды |
| `item.berries.desc` | Demo | Short description; numeric effects separately from the definition | Простой запас еды, который можно найти у дороги. |
| `item.seed_root.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Семя светокорня |
| `item.seed_root.desc` | Demo | Short description; numeric effects separately from the definition | Посади на грядке в подходящем климате. |
| `item.root_food.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Светокорень |
| `item.root_food.desc` | Demo | Short description; numeric effects separately from the definition | Плотный корнеплод. Лучше раскрывает вкус у огня. |
| `item.road_fragment.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Фрагмент вехи |
| `item.road_fragment.desc` | Demo | Short description; numeric effects separately from the definition | На сколе видна часть знакомого дорожного знака. |
| `item.seed_moon.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Семя лунолиста |
| `item.seed_moon.desc` | Demo | Short description; numeric effects separately from the definition | Бутон ждёт лунного окна; зрелый урожай дождётся тебя утром. |
| `item.moon_leaf.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Лунолист |
| `item.moon_leaf.desc` | Demo | Short description; numeric effects separately from the definition | Серебристый лист для лечебного настоя. |
| `item.moon_relic.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Лунная реликвия |
| `item.moon_relic.desc` | Demo | Short description; numeric effects separately from the definition | Сохранила память о саде и его ночном цветении. |
| `item.iron_scrap.name` | Full | Name of an existing or approved item; candidate ID, map to the real one | Металлолом |
| `item.iron_scrap.desc` | Full | Short description; numeric effects separately from the definition | Старые металлические детали для новых инструментов. |
| `item.cloth.name` | Full | Name of an existing or approved item; candidate ID, map to the real one | Ткань |
| `item.cloth.desc` | Full | Short description; numeric effects separately from the definition | Для одежды и домашнего уюта. |
| `item.sun_leaf.name` | Full | Name of an existing or approved item; candidate ID, map to the real one | Солнцелист |
| `item.sun_leaf.desc` | Full | Short description; numeric effects separately from the definition | Ароматные листья для согревающего настоя. |
| `item.frost_mushroom.name` | Full | Name of an existing or approved item; candidate ID, map to the real one | Морозный гриб |
| `item.frost_mushroom.desc` | Full | Short description; numeric effects separately from the definition | Растёт там, где другим растениям слишком холодно. |
| `item.stone_relic.name` | Full | Name of an existing or approved item; candidate ID, map to the real one | Каменная реликвия |
| `item.stone_relic.desc` | Full | Short description; numeric effects separately from the definition | Помнит прикосновения тех, кто строил дороги. |
| `item.star_shard.name` | Full | Name of an existing or approved item; candidate ID, map to the real one | Звёздный осколок |
| `item.star_shard.desc` | Full | Short description; numeric effects separately from the definition | Редкий материал для светильников и украшений. |
| `item.roasted_root.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Жареный светокорень |
| `item.roasted_root.desc` | Demo | Short description; numeric effects separately from the definition | Сытнее сырого корня. Удобно взять в дорогу. |
| `item.stew.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Дорожная похлёбка |
| `item.stew.desc` | Demo | Short description; numeric effects separately from the definition | Горячая еда для долгого пути. |
| `item.moon_infusion.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Лунный настой |
| `item.moon_infusion.desc` | Demo | Short description; numeric effects separately from the definition | Помогает восстановиться после опасной вылазки. |
| `item.warming_infusion.name` | Full | Name of an existing or approved item; candidate ID, map to the real one | Согревающий настой |
| `item.warming_infusion.desc` | Full | Short description; numeric effects separately from the definition | На время облегчает путь по холодным землям. |
| `item.dried_berries.name` | Full | Name of an existing or approved item; candidate ID, map to the real one | Сушёные ягоды |
| `item.dried_berries.desc` | Full | Short description; numeric effects separately from the definition | Долго хранящийся дорожный запас. |
| `item.stone_axe.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Каменный топор |
| `item.stone_axe.desc` | Demo | Short description; numeric effects separately from the definition | Простой инструмент для добычи древесины. |
| `item.upgraded_lantern.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Улучшенный фонарь |
| `item.upgraded_lantern.desc` | Demo | Short description; numeric effects separately from the definition | Освещает дорогу. Не удерживает человеческий облик вне укрытия. |
| `item.hearth.name` | P0 | Name of an existing or approved item; candidate ID, map to the real one | Очаг |
| `item.hearth.desc` | P0 | Short description; numeric effects separately from the definition | Действующий очаг внутри укрытия закрепляет человеческий облик ночью. |
| `item.workbench.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Верстак |
| `item.workbench.desc` | Demo | Short description; numeric effects separately from the definition | Место для ремесла в человеческом облике. |
| `item.garden_bed.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Грядка |
| `item.garden_bed.desc` | Demo | Short description; numeric effects separately from the definition | Для посева и выращивания растений. |
| `item.chest.name` | Demo | Name of an existing or approved item; candidate ID, map to the real one | Сундук |
| `item.chest.desc` | Demo | Short description; numeric effects separately from the definition | Храни припасы дома, чтобы не носить всё с собой. |
| `item.stone_hearth.name` | Full | Name of an existing or approved item; candidate ID, map to the real one | Каменный очаг |
| `item.stone_hearth.desc` | Full | Short description; numeric effects separately from the definition | Улучшенный очаг для длительного обогрева. |
