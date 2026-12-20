#nullable enable annotations

using System;
using System.Collections.Generic;
using System.Globalization;

namespace ChaosArena.Shared
{
    /// <summary>
    /// Stable UI/content keys. Prefabs retain their English serialized text as
    /// a safe fallback, while this catalog owns the player-facing translation.
    /// </summary>
    public static class LocalizationCatalog
    {
        // Keep the player-facing title consistent with the selected storefront
        // language and its localized card metadata.
        public const string GameTitle = "brand.game_title";
        public const string NewRun = "menu.new_run";
        public const string Settings = "menu.settings";
        public const string Quit = "menu.quit";
        public const string BestFloor = "stats.best_floor";
        public const string Deaths = "stats.deaths";
        public const string TotalCoins = "stats.total_coins";
        public const string Kills = "stats.kills";
        public const string Sounds = "settings.sounds";
        public const string Music = "settings.music";
        public const string Return = "settings.return";
        public const string Language = "settings.language";
        public const string SettingsTitle = "settings.title";
        public const string Paused = "pause.title";
        public const string Continue = "pause.continue";
        public const string PauseExit = "pause.main_menu";
        public const string Floor = "pause.floor";
        public const string GameOver = "game_over.title";
        public const string EnemiesSlain = "game_over.enemies_slain";
        public const string CoinsCollected = "game_over.coins_collected";
        public const string RunTime = "game_over.run_time";
        public const string FloorReached = "game_over.floor_reached";
        public const string MainMenu = "game_over.main_menu";
        public const string FloorFormat = "transition.floor";
        public const string Item = "common.item";
        public const string ChooseItem = "chest.choose";
        public const string GladiatorGets = "chest.gladiator";
        public const string ItemSplit = "chest.split";
        public const string MerchantSwap = "shop.refresh";
        public const string NotEnoughCoins = "shop.no_coins";
        public const string MobileDash = "mobile.dash";
        public const string MobileInteract = "mobile.interact";
        public const string MobileHandLeft = "mobile.hand_left";
        public const string MobileHandRight = "mobile.hand_right";
        public const string TutorialDesktopMoveControl = "tutorial.desktop.move.control";
        public const string TutorialDesktopMoveAction = "tutorial.desktop.move.action";
        public const string TutorialDesktopAimControl = "tutorial.desktop.aim.control";
        public const string TutorialDesktopAimAction = "tutorial.desktop.aim.action";
        public const string TutorialDesktopDashControl = "tutorial.desktop.dash.control";
        public const string TutorialDesktopDashAction = "tutorial.desktop.dash.action";
        public const string TutorialDesktopInteractControl = "tutorial.desktop.interact.control";
        public const string TutorialDesktopInteractAction = "tutorial.desktop.interact.action";
        public const string TutorialTouchMoveControl = "tutorial.touch.move.control";
        public const string TutorialTouchMoveAction = "tutorial.touch.move.action";
        public const string TutorialTouchAimControl = "tutorial.touch.aim.control";
        public const string TutorialTouchAimAction = "tutorial.touch.aim.action";
        public const string TutorialTouchDashControl = "tutorial.touch.dash.control";
        public const string TutorialTouchDashAction = "tutorial.touch.dash.action";
        public const string TutorialTouchInteractControl = "tutorial.touch.interact.control";
        public const string TutorialTouchInteractAction = "tutorial.touch.interact.action";
        public const string PickupRageNotice = "pickup.rage.notice";
        public const string PickupDashChargeNotice = "pickup.dash_charge.notice";

        public const string BuffFullHeart = "content.buff.full_heart";
        public const string BuffHalfHeart = "content.buff.half_heart";
        public const string BuffMaxHeart = "content.buff.max_heart";
        public const string ProjectileDefault = "content.projectile.default";
        public const string ProjectileGladiator = "content.projectile.gladiator";
        public const string ProjectileFire = "content.projectile.fire";
        public const string ProjectileFrozen = "content.projectile.frozen";
        public const string ProjectilePiercing = "content.projectile.piercing";
        public const string ProjectilePoisonous = "content.projectile.poisonous";
        public const string ItemArmorAmulet = "content.item.armor_amulet";
        public const string ItemCursedHourglass = "content.item.cursed_hourglass";
        public const string ItemDeathMask = "content.item.death_mask";
        public const string ItemTrackersLens = "content.item.trackers_lens";
        public const string ItemHollowVein = "content.item.hollow_vein";
        public const string ItemLeechFang = "content.item.leech_fang";
        public const string ItemQuickHands = "content.item.quick_hands";
        public const string ItemScrollOfSplitting = "content.item.scroll_of_splitting";
        public const string ItemShardOfRage = "content.item.shard_of_rage";
        public const string ItemSwiftLegs = "content.item.swift_legs";
        public const string ItemVoidCarapace = "content.item.void_carapace";
        public const string ItemVoodoo = "content.item.voodoo";
        public const string TraderAlchemist = "content.trader.alchemist";
        public const string TraderChef = "content.trader.chef";
        public const string TraderMerchant = "content.trader.merchant";
        public const string TraderPriest = "content.trader.priest";

        public static readonly IReadOnlyList<string> ProximityContentKeys = new[]
        {
            BuffFullHeart, BuffHalfHeart, BuffMaxHeart,
            ProjectileDefault, ProjectileGladiator, ProjectileFire, ProjectileFrozen, ProjectilePiercing, ProjectilePoisonous,
            ItemArmorAmulet, ItemCursedHourglass, ItemDeathMask, ItemTrackersLens, ItemHollowVein,
            ItemLeechFang, ItemQuickHands, ItemScrollOfSplitting, ItemShardOfRage, ItemSwiftLegs,
            ItemVoidCarapace, ItemVoodoo,
            TraderAlchemist, TraderChef, TraderMerchant, TraderPriest
        };

        private readonly struct Entry
        {
            public Entry(string english, string russian, string turkish)
            {
                English = english;
                Russian = russian;
                Turkish = turkish;
            }

            public string English { get; }
            public string Russian { get; }
            public string Turkish { get; }
        }

        private static readonly IReadOnlyDictionary<string, Entry> Entries =
            new Dictionary<string, Entry>(StringComparer.Ordinal)
            {
                // Treat the title as player-facing copy rather than an untranslated
                // proper noun.
                [GameTitle] = new("Chaos Arena", "Арена Хаоса", "Kaos Arenası"),
                [NewRun] = new("New Run", "Новый забег", "Yeni Koşu"),
                ["menu.replace_run"] = new("Your save on floor {0} will be lost.", "Сохранение на этаже {0} будет потеряно.", "{0}. kattaki kaydın silinecek."),
                ["menu.start_over"] = new("Start over", "Начать заново", "Baştan başla"),
                [Settings] = new("Settings", "Настройки", "Ayarlar"),
                [Quit] = new("Quit", "Выйти", "Çıkış"),
                [BestFloor] = new("Best floor", "Лучший этаж", "En iyi kat"),
                [Deaths] = new("Runs", "Забеги", "Koşular"),
                [TotalCoins] = new("Total coins", "Всего монет", "Toplam madeni para"),
                [Kills] = new("Kills", "Убийства", "Öldürmeler"),
                [Sounds] = new("Sounds", "Звуки", "Sesler"),
                [Music] = new("Music", "Музыка", "Müzik"),
                [Return] = new("Return", "Назад", "Geri"),
                [Language] = new("Language", "Язык", "Dil"),
                [SettingsTitle] = new("SETTINGS", "НАСТРОЙКИ", "AYARLAR"),
                [Paused] = new("PAUSED", "ПАУЗА", "DURAKLATILDI"),
                [Continue] = new("Continue", "Продолжить", "Devam et"),
                [PauseExit] = new("Main Menu", "В главное меню", "Ana Menü"),
                [Floor] = new("Floor", "Этаж", "Kat"),
                [GameOver] = new("GAME OVER", "ИГРА ОКОНЧЕНА", "OYUN BİTTİ"),
                ["duel.victory"] = new("VICTORY", "ПОБЕДА", "ZAFER"),
                ["duel.defeat"] = new("DEFEAT", "ПОРАЖЕНИЕ", "YENİLGİ"),
                ["duel.choose"] = new("Choose a move.\nThe other goes to your rival.", "Выбери приём.\nВторой достанется сопернику.", "Bir hamle seç.\nDiğeri rakibine gider."),
                ["duel.start"] = new("DUEL", "ДУЭЛЬ", "DÜELLO"),
                ["duel.portal"] = new("Portal to floor {0} is open", "Открыт портал на этаж {0}", "{0}. kata geçit açıldı"),
                ["inventory.power"] = new("Power {0}/10", "Сила {0}/10", "Güç {0}/10"),
                ["duel.rival"] = new("Gladiator", "Гладиатор", "Gladyatör"),
                ["duel.use"] = new("Use", "Приём", "Kullan"),
                ["inventory.title"] = new("INVENTORY", "ИНВЕНТАРЬ", "ENVANTER"),
                ["inventory.swap"] = new("SWAP ITEM", "ЗАМЕНА", "DEĞİŞTİR"),
                ["inventory.drop"] = new("Drop", "Выпадет", "Bırakılacak"),
                ["inventory.take"] = new("Take", "Получите", "Alınacak"),
                ["inventory.cancel"] = new("Cancel", "Отмена", "İptal"),
                ["inventory.replace"] = new("Swap", "Заменить", "Değiştir"),
                ["inventory.chooseSlot"] = new("Choose an item to drop", "Выберите предмет для замены", "Bırakılacak eşyayı seç"),
                ["inventory.hero"] = new("Hero", "Герой", "Kahraman"),
                ["inventory.health"] = new("Health", "Здоровье", "Can"),
                ["inventory.damage"] = new("Damage", "Урон", "Hasar"),
                ["inventory.rate"] = new("Fire rate", "Темп огня", "Atış hızı"),
                ["inventory.perSecond"] = new("{0}/s", "{0}/с", "{0}/sn"),
                ["inventory.item"] = new("Item", "Предмет", "Eşya"),
                ["inventory.voodoo"] = new("Max HP 4 · Projectile damage x2", "Макс. HP 4 · Урон снарядов x2", "Azami can 4 · Mermi hasarı x2"),
                ["inventory.rage"] = new("Taking a hit has a 20% chance to trigger Rage for 3s.\nSpeed +50% · Fire rate x2 · Dash cooldown -50%", "При получении урона с шансом 20% включается ярость на 3 с.\nСкорость +50% · Темп огня x2 · Откат рывка -50%", "Hasar alınca %20 ihtimalle 3 sn. öfke kazanırsın.\nHız +%50 · Ateş hızı x2 · Atılma bekleme süresi -%50"),
                ["inventory.shot"] = new("Projectile", "Снаряд", "Mermi"),
                ["inventory.move"] = new("Boss move", "Приём босса", "Boss hamlesi"),
                ["inventory.select"] = new("Select", "Выбор", "Seç"),
                ["inventory.close"] = new("Close", "Закрыть", "Kapat"),
                ["inventory.tap"] = new("Tap an item to inspect it", "Коснись предмета для просмотра", "Eşyayı incelemek için dokun"),
                [EnemiesSlain] = new("Enemies slain", "Врагов повержено", "Yenilen düşmanlar"),
                [CoinsCollected] = new("Coins collected", "Монет собрано", "Toplanan madeni para"),
                [RunTime] = new("Run time", "Время забега", "Koşu süresi"),
                [FloorReached] = new("Floor reached", "Достигнутый этаж", "Ulaşılan kat"),
                [MainMenu] = new("Main Menu", "Главное меню", "Ana Menü"),
                [FloorFormat] = new("FLOOR {0}", "ЭТАЖ {0}", "KAT {0}"),
                [Item] = new("Item", "Предмет", "Eşya"),
                [ChooseItem] = new("Pick one item.\nThe gladiator gets the other.", "Выберите предмет.\nВторой достанется гладиатору.", "Bir eşya seç.\nDiğeri gladyatöre gider."),
                ["boss.move.SunPillar"] = new("Pillar of Light\n\nA beam strikes the marked spot after a short delay.", "Столп света\n\nПосле короткой задержки луч бьёт по отмеченной точке.", "Işık Sütunu\n\nKısa bir süre sonra işaretli noktaya bir ışın düşer."),
                ["boss.move.Snare"] = new("Light Trap\n\nA rune slows the first enemy who steps on it.", "Световой капкан\n\nРуна замедляет первого врага, который на неё наступит.", "Işık Tuzağı\n\nRün, üzerine basan ilk düşmanı yavaşlatır."),
                ["boss.move.SummonImp"] = new("Summon Imp\n\nAn imp chases your opponent and attacks up close.", "Призыв беса\n\nБес преследует противника и атакует вблизи.", "İblis Çağrısı\n\nKüçük bir iblis rakibin peşine düşer ve yakından saldırır."),
                ["boss.move.FireRing"] = new("Ring of Fire\n\nA ring of fire spreads out from you and burns enemies.", "Кольцо огня\n\nОгненная волна расходится во все стороны и обжигает врагов.", "Ateş Halkası\n\nEtrafına yayılan bir ateş halkası düşmanları yakar."),
                ["boss.move.LightDash"] = new("Blazing Dash\n\nYour dash leaves a burning trail.", "Огненный след\n\nПосле рывка на земле остаётся полоса огня.", "Alevli Atılım\n\nAtıldığında arkanda yanan bir iz bırakırsın."),
                ["boss.move.HealingSeal"] = new("Healing Seal\n\nStay inside the seal until it flashes to recover one heart.", "Печать исцеления\n\nОстанься в круге до вспышки, чтобы вернуть одно сердце.", "Şifa Mührü\n\nBir kalp kazanmak için mühür parlayana kadar içinde kal."),
                ["boss.move.TwinSlash"] = new("Double Slash\n\nTwo quick slashes hit enemies in front of you.", "Двойной удар\n\nДва быстрых удара по дуге перед собой.", "Çifte Darbe\n\nÖnündeki düşmanlara art arda iki kez vurursun."),
                ["boss.move.Lunge"] = new("Lunge\n\nLunge at the enemy and knock them back on impact.", "Выпад\n\nБросок к противнику отбрасывает его при попадании.", "Hamle\n\nRakibine doğru atılır ve çarptığında onu geri itersin."),
                ["boss.move.Fault"] = new("Shock Wave\n\nA ground slam sends a shock wave straight ahead.", "Разлом\n\nУдар по земле пускает вперёд ударную волну.", "Şok Dalgası\n\nYere vurduğunda ileriye doğru bir şok dalgası yayılır."),
                ["boss.move.Rift"] = new("Phase Shift\n\nA portal takes you behind your opponent.", "Врата\n\nПортал переносит тебя за спину противника.", "Geçit\n\nBir geçit seni rakibinin arkasına taşır."),
                ["boss.move.Charge"] = new("Ram\n\nCharge straight ahead and stun the first enemy you hit.", "Таран\n\nРазбег по прямой оглушает первого врага на пути.", "Koçbaşı\n\nDüz bir hat boyunca hücum eder ve çarptığın ilk düşmanı sersemletirsin."),
                ["boss.move.Tentacle"] = new("Tentacle\n\nA tentacle lashes out from the ground beneath the target.", "Щупальце\n\nИз земли под противником вырывается щупальце и наносит удар.", "Dokunaç\n\nHedefin altından bir dokunaç çıkar ve ona vurur."),
                [GladiatorGets] = new("Gladiator gets {0}", "Гладиатору — {0}", "Gladyatöre — {0}"),
                [ItemSplit] = new("You — {0}\nGladiator — {1}", "Вам — {0}\nГладиатору — {1}", "Sana — {0}\nGladyatöre — {1}"),
                [MerchantSwap] = new("Refresh stock once · $ {0}", "Обновить товары один раз\nза {0} монет", "Ürünleri bir kez yenile · $ {0}"),
                [NotEnoughCoins] = new("Not enough coins", "Не хватает монет", "Yeterli para yok"),
                [MobileDash] = new("Dash", "Рывок", "Atıl"),
                [MobileInteract] = new("Use", "Взаим.", "Kullan"),
                [MobileHandLeft] = new("LEFT HAND", "ЛЕВАЯ РУКА", "SOL EL"),
                [MobileHandRight] = new("RIGHT HAND", "ПРАВАЯ РУКА", "SAĞ EL"),
                // Legacy aggregate keys remain localized for external callers. The
                // tutorial itself uses the compact single-line row keys below.
                [TutorialDesktopMoveControl] = new("WASD", "WASD", "WASD"),
                [TutorialDesktopMoveAction] = new("MOVE", "ДВИЖЕНИЕ", "HAREKET"),
                [TutorialDesktopAimControl] = new("ARROWS", "СТРЕЛКИ", "OKLAR"),
                [TutorialDesktopAimAction] = new("AIM & FIRE", "ПРИЦЕЛ И ОГОНЬ", "NİŞAN VE ATEŞ"),
                [TutorialDesktopDashControl] = new("SHIFT", "SHIFT", "SHIFT"),
                [TutorialDesktopDashAction] = new("DASH", "РЫВОК", "ATIL"),
                [TutorialDesktopInteractControl] = new("E / F", "E / F", "E / F"),
                [TutorialDesktopInteractAction] = new("INTERACT", "ДЕЙСТВИЕ", "ETKİLEŞİM"),
                [TutorialTouchMoveControl] = new("STICK", "СТИК", "ÇUBUK"),
                [TutorialTouchMoveAction] = new("MOVE", "ДВИЖЕНИЕ", "HAREKET"),
                [TutorialTouchAimControl] = new("AUTO-AIM", "АВТОПРИЦЕЛ", "OTOMATİK NİŞAN"),
                [TutorialTouchAimAction] = new("FIRE", "ОГОНЬ", "ATEŞ"),
                [TutorialTouchDashControl] = new("DASH", "РЫВОК", "ATIL"),
                [TutorialTouchDashAction] = new("QUICK MOVE", "БЫСТРЫЙ ХОД", "HIZLI HAREKET"),
                [TutorialTouchInteractControl] = new("INTERACT", "ВЗАИМ.", "ETKİLEŞİM"),
                [TutorialTouchInteractAction] = new("PICK UP / OPEN", "ПОДНЯТЬ / ОТКРЫТЬ", "AL / AÇ"),
                [PickupRageNotice] = new("RAGE!\nMove speed +50%  |  Fire rate x2\nDash cooldown halved", "ЯРОСТЬ!\nСкорость +50%  |  Темп огня x2\nОткат рывка вдвое меньше", "ÖFKE!\nHız +%50  |  Ateş hızı x2\nAtıl bekleme süresi yarıya iner"),
                [PickupDashChargeNotice] = new("DASH CHARGE RESTORED", "ЗАРЯД РЫВКА ВОССТАНОВЛЕН", "ATIL YÜKÜ YENİLENDİ"),

                [BuffFullHeart] = new("A Full Heart\n\nSomeone left this behind.\nTheir loss, your gain.\n\nRestores one full heart", "Полное сердце\n\nКто-то оставил его здесь.\nЕго потеря — твоя находка.\n\nВосстанавливает 1 сердце", "Tam Kalp\n\nBiri bunu burada bıraktı.\nOnun kaybı, senin kazancın.\n\nBir tam kalbi yeniler"),
                [BuffHalfHeart] = new("Half a Heart\n\nStill beats.\nJust not as loud.\n\nRestores half a heart", "Половина сердца\n\nВсё ещё бьётся.\nПросто тише.\n\nВосстанавливает полсердца", "Yarım Kalp\n\nHâlâ atıyor.\nSadece daha sessiz.\n\nYarım kalbi yeniler"),
                [BuffMaxHeart] = new("Room for More\n\nThe body adapts.\nSo does the will to survive.\n\n+1 max heart (up to 5)", "Место для большего\n\nТело приспосабливается.\nКак и воля выжить.\n\n+1 к максимуму сердец (до 5)", "Daha Fazlasına Yer\n\nBeden uyum sağlar.\nHayatta kalma isteği de.\n\nAzami kalp +1 (en çok 5)"),
                [ProjectileDefault] = new("Iron Will\n\nNo element. No trick.\nJust the shot, and whoever is in the way.\n\nStandard projectiles", "Железная воля\n\nБез стихии. Без трюков.\nТолько выстрел и тот, кто встал на пути.\n\nОбычные снаряды", "Demir İrade\n\nElement yok. Hile yok.\nSadece atış ve yolundaki kişi.\n\nStandart mermiler"),
                [ProjectileGladiator] = new("Gladiator's Bolt\n\nStandard ally projectile", "Выстрел гладиатора\n\nОбычный снаряд союзника", "Gladyatörün Atışı\n\nMüttefikin standart mermisi"),
                [ProjectileFire] = new("Ember Flask\n\nThe fire does not ask permission.\nIt simply continues.\n\nShots burn enemies over time", "Колба углей\n\nОгонь не спрашивает разрешения.\nОн просто не останавливается.\n\nСнаряды поджигают врагов", "Kor Şişesi\n\nAteş izin istemez.\nSadece sürer.\n\nMermiler düşmanları yakar"),
                [ProjectileFrozen] = new("Shard of Stillness\n\nTime does not freeze.\nOnly the things caught inside it do.\n\nShots slow enemies", "Осколок покоя\n\nВремя не замирает.\nЗамирает лишь то, что в нём поймано.\n\nСнаряды замедляют врагов", "Durgunluk Parçası\n\nZaman donmaz.\nYalnızca içinde yakalananlar donar.\n\nMermiler yavaşlatır"),
                [ProjectilePiercing] = new("Phase Round\n\nThe wall did not stop it.\nNeither did the man behind it.\n\nShots pierce enemies", "Фазовый заряд\n\nСтена его не остановила.\nКак и человек за ней.\n\nСнаряды пробивают врагов", "Faz Mermisi\n\nDuvar onu durdurmadı.\nArkasındaki adam da.\n\nMermiler düşmanları deler"),
                [ProjectilePoisonous] = new("Widow's Extract\n\nIt does not kill quickly.\nThat is the point.\n\nShots poison enemies", "Экстракт вдовы\n\nОн убивает не быстро.\nВ этом весь смысл.\n\nСнаряды отравляют врагов", "Dul Özütü\n\nHızlı öldürmez.\nZaten amaç bu.\n\nMermiler düşmanları zehirler"),
                [ItemArmorAmulet] = new("Amulet of the Last Breath\n\nAfter the first wound - silence. The next blow finds only air.\nBut wounds have memory.\n\n5s shield after taking damage", "Амулет последнего вздоха\n\nПосле первой раны — тишина. Следующий удар находит лишь воздух.\nНо раны помнят.\n\nЩит на 5 с после удара", "Son Nefes Muskası\n\nİlk yaradan sonra sessizlik. Sonraki darbe yalnızca havayı bulur.\nAma yaraların hafızası vardır.\n\nHasar alınca 5 sn. kalkan"),
                [ItemCursedHourglass] = new("Cursed Hourglass\n\nTime doesn't stop. It just forgets about them for a moment.\nPain has its own gravity — and they all feel it.\n\nTaking damage slows nearby\nenemies by 70% for 1.5s", "Проклятые песочные часы\n\nВремя не останавливается. Оно просто ненадолго забывает о них.\nУ боли своя гравитация — и все её чувствуют.\n\nПри уроне враги рядом\nтеряют 70% скорости на 1,5 с", "Lanetli Kum Saati\n\nZaman durmaz. Onları bir anlığına unutur.\nAcının kendi çekimi vardır; hepsi hisseder.\n\nHasar alınca yakın düşmanlar\n1,5 sn. %70 yavaşlar"),
                [ItemDeathMask] = new("Death Mask\n\nThey feared what hid beneath.\nNow something wears your face.\n\n20% chance of 3s Rage\nwhen you take damage\nSpeed +50% · Fire rate x2\nDash cooldown -50%", "Маска смерти\n\nОни боялись того, что скрывалось под ней.\nТеперь что-то носит твоё лицо.\n\nУрон может вызвать ярость\nШанс 20% · Длительность 3 с\nСкорость +50% · Темп огня x2\nОткат рывка -50%", "Ölüm Maskesi\n\nAltında saklanandan korktular.\nŞimdi bir şey senin yüzünü takıyor.\n\nHasar alınca %20 ihtimalle\n3 sn. öfke\nHız +%50 · Ateş hızı x2\nAtılma bekleme süresi -%50"),
                [ItemTrackersLens] = new("Tracker's Lens\n\nThey say he never missed.\nHe just wore the right glasses.\n\nShots seek the nearest enemy", "Линза следопыта\n\nГоворят, он не промахивался.\nПросто носил правильные очки.\n\nСнаряды ищут ближайшего врага", "İz Sürücünün Merceği\n\nHiç ıskalamadığını söylerler.\nSadece doğru gözlüğü takardı.\n\nMermiler en yakın düşmana\nyönelir"),
                [ItemHollowVein] = new("Hollow Vein\n\nLess to lose. More to run with.\nThe body learns to carry nothing.\n\nMax HP 4 · Move speed +20%", "Пустая жила\n\nМеньше терять. Больше бежать.\nТело учится не нести ничего.\n\nМакс. HP 4 · Скорость +20%", "Boş Damar\n\nKaybedecek daha az şey, kaçacak daha çok yer.\nBeden hiçbir şey taşımamayı öğrenir.\n\nAzami can 4 · Hız +%20"),
                [ItemLeechFang] = new("Leech Fang\n\nIt doesn't take much. Just enough to keep going.\nSomething small, stolen from the dying.\n\n1% chance to heal 1 HP\nper kill", "Клык пиявки\n\nМного не нужно. Лишь столько, чтобы идти дальше.\nМалость, украденная у умирающих.\n\nШанс 1% вернуть 1 HP\nза убийство", "Sülük Dişi\n\nFazlasını almaz. Devam etmeye yetecek kadarını alır.\nÖlmekte olandan çalınmış küçük bir şey.\n\nÖldürünce %1 ihtimalle\n1 can yenilenir"),
                [ItemQuickHands] = new("Quick Hands\n\nThe shot was already gone before the thought.\nSome things don't wait to be decided.\n\n+10% attack speed", "Быстрые руки\n\nВыстрел ушёл раньше мысли.\nНекоторые вещи не ждут решения.\n\nСкорость атаки +10%", "Hızlı Eller\n\nDüşünceden önce atış çoktan gitti.\nBazı şeyler kararı beklemez.\n\nSaldırı hızı +%10"),
                [ItemScrollOfSplitting] = new("Scroll of Splitting\n\nOne thought, three arrows.\nThe scroll does not care which one hits.\n\n+2 projectiles per shot\nFire rate -50%", "Свиток расщепления\n\nОдна мысль, три стрелы.\nСвитку всё равно, какая попадёт.\n\n+2 снаряда за выстрел\nТемп огня -50%", "Bölünme Parşömeni\n\nBir düşünce, üç ok.\nParşömen hangisinin vurduğunu umursamaz.\n\nAtış başına +2 mermi\nAteş hızı -%50"),
                [ItemShardOfRage] = new("Shard of Rage\n\nEach kill sharpens the hand.\nOne wound — and the shard goes cold.\n\n+5% attack speed per kill\nStacks up to 5 times\nResets on taking damage", "Осколок ярости\n\nКаждое убийство точит руку.\nОдна рана — и осколок стынет.\n\n+5% к темпу огня за убийство\nДо 5 зарядов\nПри уроне заряды сгорают", "Öfke Parçası\n\nHer öldürme eli keskinleştirir.\nTek yara ve parça soğur.\n\nÖldürünce +%5 saldırı hızı\nEn çok 5 yük\nHasar alınca sıfırlanır"),
                [ItemSwiftLegs] = new("Swift Legs\n\nNot faster than fear. Just faster than what follows it.\n\n+10% movement speed", "Быстрые ноги\n\nНе быстрее страха. Лишь быстрее того, что следует за ним.\n\nСкорость движения +10%", "Çevik Bacaklar\n\nKorkudan hızlı değil. Sadece onu takip edenden hızlı.\n\nHareket hızı +%10"),
                [ItemVoidCarapace] = new("Void Carapace\n\nThe attack finds nothing.\nYou were never there\n\n+15% Evasion", "Панцирь пустоты\n\nАтака ничего не находит.\nТебя там и не было.\n\nУклонение +15%", "Boşluk Kabuğu\n\nSaldırı hiçbir şey bulamaz.\nSen hiç orada değildin.\n\nKaçınma +%15"),
                [ItemVoodoo] = new("Voodoo\n\nA blessing carved from a curse.\n\nMax HP is capped at 4\nProjectile damage is doubled", "Вуду\n\nБлагословение, вырезанное из проклятия.\n\nМакс. здоровье ограничено 4\nУрон снарядов удвоен", "Vudu\n\nLanetin içinden oyulmuş bir lütuf.\n\nAzami can 4 ile sınırlı\nMermi hasarı iki katına çıkar"),
                [TraderAlchemist] = new("Alchemist\n\nThe flask-juggler with burned gloves.\n\nBrews danger,\nsells miracles.", "Алхимик\n\nЖонглёр колбами в обгоревших перчатках.\n\nВарит опасность,\nпродаёт чудеса.", "Simyacı\n\nYanmış eldivenli şişe cambazı.\n\nTehlike demler,\nmucize satar."),
                [TraderChef] = new("Chef\n\nThe blade-smiling cook of the road.\n\nFeeds your guts and your\ncourage.", "Повар\n\nДорожный повар, улыбающийся клинку.\n\nКормит твой желудок\nи отвагу.", "Aşçı\n\nYola gülümseyen bıçaklı aşçı.\n\nKarnını ve\ncesaretini besler."),
                [TraderMerchant] = new("Merchant\n\nThe coin-counting king of bad deals.\n\nIf it shines, he\nalready priced it.", "Торговец\n\nКороль дурных сделок, считающий монеты.\n\nЕсли что-то блестит,\nон уже назначил цену.", "Tüccar\n\nKötü anlaşmaların para sayan kralı.\n\nParlıyorsa,\nfiyatını çoktan koymuştur."),
                [TraderPriest] = new("Priest\n\nThe soft-voiced sinner in holy cloth.\n\nBlessings cost less\nthan absolution.", "Священник\n\nТихоголосый грешник в святом одеянии.\n\nБлагословения стоят дешевле\nотпущения грехов.", "Rahip\n\nKutsal kumaş içindeki yumuşak sesli günahkâr.\n\nLütuflar, bağışlanmadan\ndaha ucuza gelir."),
            };

        public static IEnumerable<string> Keys => Entries.Keys;

        public static bool HasKey(string key) => Entries.ContainsKey(key);

        public static string Get(string key, string? languageCode)
        {
            if (!Entries.TryGetValue(key, out var entry))
                return key;

            return LocalizationLanguagePolicy.NormalizeSupportedLanguage(languageCode) switch
            {
                LocalizationLanguagePolicy.Russian => entry.Russian,
                LocalizationLanguagePolicy.Turkish => entry.Turkish,
                _ => entry.English
            };
        }

        public static string Format(string key, string? languageCode, params object[] arguments) =>
            string.Format(CultureInfo.InvariantCulture, Get(key, languageCode), arguments);
    }
}
