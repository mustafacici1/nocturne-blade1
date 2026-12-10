using System.Collections.Generic;
using UnityEngine;

namespace AkaneGame
{
    public enum GameLanguage
    {
        English = 0,
        Turkish = 1,
        German = 2,
        Chinese = 3
    }

    // Complete 4-Language Localization (English, Turkish, German, Simplified Chinese)
    // Set in Rainy Noir Paris 2121 with natural, grounded 1-sentence human dialogues!
    public static class Loc
    {
        public static GameLanguage Current
        {
            get
            {
                int saved = AkaneSave.Data.Settings.Language;
                if (saved < 0 || saved > 3)
                {
                    saved = DetectSystemLanguage();
                    AkaneSave.Data.Settings.Language = saved;
                }
                return (GameLanguage)saved;
            }
        }

        private static int DetectSystemLanguage()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Turkish: return (int)GameLanguage.Turkish;
                case SystemLanguage.German: return (int)GameLanguage.German;
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.ChineseTraditional: return (int)GameLanguage.Chinese;
                default: return (int)GameLanguage.English;
            }
        }

        public static void SetLanguage(GameLanguage lang)
        {
            AkaneSave.Data.Settings.Language = (int)lang;
            AkaneSave.Save();
            AkaneEvents.RaiseLanguageChanged();
        }

        public static void CycleLanguage()
        {
            int next = ((int)Current + 1) % 4;
            SetLanguage((GameLanguage)next);
        }

        public static string LanguageDisplayName(GameLanguage lang) => lang switch
        {
            GameLanguage.English => "ENGLISH",
            GameLanguage.Turkish => "TÜRKÇE",
            GameLanguage.German => "DEUTSCH",
            GameLanguage.Chinese => "简体中文",
            _ => "ENGLISH"
        };

        // Order: { EN, TR, DE, ZH }
        private static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            // Global Hit Brand & Paris Setting (NOCTURNE BLADE — Paris 2121!)
            ["title"]       = new[] { "NOCTURNE BLADE", "NOCTURNE BLADE", "NOCTURNE BLADE", "夜曲之刃" },
            ["city"]        = new[] { "PARIS 2121  //  MONTMARTRE", "PARİS 2121  //  MONTMARTRE", "PARIS 2121  //  MONTMARTRE", "巴黎 2121  //  蒙马特" },
            ["brand_line"]  = new[] { "NOCTURNE BLADE   //   PARIS 2121", "NOCTURNE BLADE   //   PARİS 2121", "NOCTURNE BLADE   //   PARIS 2121", "夜曲之刃   //   巴黎 2121" },
            ["hero_name"]   = new[] { "RENÉ", "RENÉ", "RENÉ", "勒内" },
            ["boss1_name"]  = new[] { "IRON GENDARME", "DEMİR MUHAFIZ", "EISENWACHE", "铁甲卫队长" },
            ["boss2_name"]  = new[] { "SHADOW BARON", "GÖLGE BARON", "SCHATTENBARON", "暗影男爵" },
            ["thug_name"]   = new[] { "PIGALLE THUG", "SOKAK HAYDUDU", "STRASSENPUNK", "街区暴徒" },

            // Main Menu (Cephanelik -> MAGAZA / SHOP!)
            ["play"]        = new[] { "PLAY", "BAŞLA", "SPIELEN", "开始游戏" },
            ["arsenal"]     = new[] { "SHOP", "MAĞAZA", "SHOP", "商店" },
            ["gold_shop"]   = new[] { "GET GOLD", "ALTIN AL", "GOLD-SHOP", "购买金币" },
            ["controls"]    = new[] { "CONTROLS", "KONTROLLER", "STEUERUNG", "操作说明" },
            ["settings"]    = new[] { "SETTINGS", "AYARLAR", "EINSTELLUNGEN", "设置" },
            ["close"]       = new[] { "CLOSE", "KAPAT", "SCHLIESSEN", "关闭" },
            ["gold_unit"]   = new[] { "GOLD", "ALTIN", "GOLD", "金币" },
            ["lang_btn"]    = new[] { "LANG: EN", "DİL: TR", "DEUTSCH", "中文" },

            // Loading & Transitions
            ["load_boot"]   = new[] { "NOCTURNE BLADE  |  PARIS 2121", "NOCTURNE BLADE  |  PARİS 2121", "NOCTURNE BLADE  |  PARIS 2121", "夜曲之刃  |  巴黎 2121" },
            ["load_enter"]  = new[] { "ENTERING PARIS STREETS...", "PARİS SOKAKLARINA GİRİLİYOR...", "BETRETE PARISER STRASSEN...", "正在进入巴黎街头..." },
            ["load_retry"]  = new[] { "RESETTING BOULEVARD...", "CADDE YENİLENİYOR...", "BOULEVARD WIRD ERNEUERT...", "正在重置街道..." },
            ["load_menu"]   = new[] { "RETURNING TO MENU...", "ANA MENÜYE DÖNÜLÜYOR...", "ZURÜCK ZUM MENÜ...", "正在返回主菜单..." },
            ["tap_skip"]    = new[] { "TAP TO SKIP", "GEÇMEK İÇİN DOKUN", "ZUM ÜBERSPRINGEN TIPPEN", "点击跳过" },

            // Loading Tips (100% Mobile-Only — zero PC keyboard key hints!)
            ["tip_0"]       = new[] { "TIP: Tap Shield to deflect enemy fireballs right back at them.", "İPUCU: Kalkan sembolüne basarak alev toplarını düşmana sektirebilirsin.", "TIPP: Tippe auf Schild, um Feuerbälle zurückzuwerfen.", "提示：点击护盾图标格挡并反弹敌人的火球。" },
            ["tip_1"]       = new[] { "TIP: Every 100 kills triggers a dark 1v1 Boss duel in Paris.", "İPUCU: Her 100 öldürmede Paris'te 1v1 Boss düellosu başlar.", "TIPP: Alle 100 Kills startet ein 1v1-Bossduell in Paris.", "提示：每击杀100名敌人都会触发巴黎1v1首领决斗。" },
            ["tip_2"]       = new[] { "TIP: Collect rare dropped gold coins to upgrade all 27 items to Lv.5.", "İPUCU: Düşmanlardan düşen nadir altınlarla 27 eşyayı Lv.5 yap.", "TIPP: Sammle seltene Goldmünzen und werte 27 Items auf Lv.5 auf.", "提示：收集稀有掉落的金币，将27件装备升至5级。" },
            ["tip_3"]       = new[] { "TIP: Walk near the Paris sidewalk crowd to hear them cheer you on!", "İPUCU: Kaldırımdaki seyircilere yaklaşırsan sana tezahürat yaparlar!", "TIPP: Lauf nah an die Zuschauer am Rand — sie feuern dich an!", "提示：靠近街边围观人群，他们会为你欢呼喝彩！" },
            ["tip_4"]       = new[] { "TIP: Wait for the Boss to collapse exhausted before attacking!", "İPUCU: Boss bitkin düşmeden saldırma — yoksa anında parry atar!", "TIPP: Greife den Boss erst an, wenn er erschöpft ist!", "提示：等首领力竭后再攻击，否则会遭到致命弹反！" },

            // HUD & Combat Callouts (Zero PC keyboard keys!)
            ["hud_block"]   = new[] { "BLOCK", "BLOK", "BLOCK", "格挡" },
            ["hud_q"]       = new[] { "PHANTOM", "GÖLGE", "PHANTOM", "影斩" },
            ["hud_r"]       = new[] { "ECLIPSE", "KIYAMET", "FINALE", "终结技" },
            ["boss_guard"]  = new[] { "GUARDED! WAIT FOR LEAP", "PARİ HAZIR! BİTKİN DÜŞSÜN", "GESCHÜTZT! WARTE AUF SPRUNG", "架势警戒！等首领力竭" },
            ["boss_tired"]  = new[] { "EXHAUSTED — STRIKE NOW!", "BİTKİN — ŞİMDİ VUR!", "ERSCHÖPFT — JETZT ANGREIFEN!", "首领力竭 — 趁现在攻击！" },
            ["boss_parry"]  = new[] { "COUNTER PARRY!", "KARŞI PARİ — İNFAZ!", "KONTER-PARADE!", "反击弹反 — 处决！" },
            ["hud_combo"]   = new[] { "COMBO", "KOMBO", "KOMBO", "连击" },
            ["hud_total"]   = new[] { "TOTAL", "TOPLAM", "GESAMT", "总击杀" },
            ["hud_unstop"]  = new[] { "UNSTOPPABLE!", "DURDURULAMAZ!", "UNAUFHALTBAR!", "势不可挡！" },
            ["hud_legend"]  = new[] { "LEGENDARY!", "EFSANE KOMBO!", "LEGENDÄR!", "传说连击！" },
            ["call_block"]  = new[] { "BLOCK!", "BLOK!", "GEBLOCKT!", "格挡！" },
            ["call_deflect"]= new[] { "DEFLECT!", "SEKTİ!", "ABGEWEHRT!", "反弹！" },
            ["call_stam"]   = new[] { "NO STAMINA!", "STAMİNA!", "KEINE AUSDAUER!", "体力不足！" },
            ["call_shield"] = new[] { "SHIELD UP!", "KALKAN DOLDU!", "SCHILD BEREIT!", "护盾充能！" },
            ["call_revive"] = new[] { "SECOND CHANCE!", "İKİNCİ ŞANS!", "ZWEITE CHANCE!", "绝地重生！" },
            ["call_revsub"] = new[] { "BACK ON YOUR FEET!", "YENİDEN AYAKTASIN!", "WIEDER IM KAMPF!", "重返战场！" },
            ["boss_down"]   = new[] { "DEFEATED!", "YENİLDİ!", "BESIEGT!", "已击败！" },
            ["duel_win"]    = new[] { "1v1 DUEL VICTORY!", "1v1 DÜELLO ZAFERİ!", "1v1-DUELL GEWONNEN!", "1v1 决斗胜利！" },

            // Wave / Level Progression
            ["wave_short"]  = new[] { "LVL", "SVY", "LVL", "关" },
            ["wave_title"]  = new[] { "LEVEL {0}", "SEVİYE {0}", "LEVEL {0}", "第 {0} 关" },
            ["wave_sub_1"]  = new[] { "STREET WARMUP", "SOKAK ISINMASI", "AUFWÄRMPHASE", "街头热身战" },
            ["wave_sub_2"]  = new[] { "FLAME CASTERS INCOMING!", "ALEV BÜYÜCÜLERİ GELDİ!", "FEUERMAGIER KOMMEN!", "烈焰法师来袭！" },
            ["wave_sub_3"]  = new[] { "ARMORED ENFORCERS!", "ZIRHLI MUHAFIZLAR!", "GEPANZERTE WACHEN!", "重甲卫士登场！" },
            ["wave_sub_4"]  = new[] { "SHADOW ASSASSINS!", "GÖLGE SUİKASTÇILARI!", "SCHATTEN-ASSASSINEN!", "暗影刺客出没！" },
            ["wave_sub_boss"]= new[] { "1v1 BOSS DUEL!", "1v1 BOSS DÜELLOSU!", "1v1-BOSS-DUELL!", "1v1 首领决斗！" },
            ["wave_sub_hi"] = new[] { "SYNDICATE ASSAULT!", "SENDİKA SALDIRISI!", "SYNDIKATS-ANGRIFF!", "暗影全面突袭！" },
            ["wave_clear"]  = new[] { "LEVEL {0} CLEARED!", "SEVİYE {0} TEMİZLENDİ!", "LEVEL {0} GESCHAFFT!", "第 {0} 关通过！" },

            // Mobile Touch Labels
            ["mb_slash"]    = new[] { "SLASH", "KILIÇ", "HIEB", "斩击" },
            ["mb_fire"]     = new[] { "FIRE", "ALEV", "FEUER", "火球" },
            ["mb_block"]    = new[] { "BLOCK", "BLOK", "BLOCK", "格挡" },
            ["mb_dash"]     = new[] { "DASH", "DASH", "DASH", "闪避" },
            ["mb_pause"]    = new[] { "|| PAUSE", "|| DUR", "|| PAUSE", "|| 暂停" },

            // Pause & Death & Revive
            ["paused"]      = new[] { "PAUSED", "DURAKLATILDI", "PAUSIERT", "已暂停" },
            ["resume"]      = new[] { "RESUME", "DEVAM ET", "FORTSETZEN", "继续游戏" },
            ["restart"]     = new[] { "RESTART", "YENİDEN BAŞLA", "NEUSTART", "重新开始" },
            ["main_menu"]   = new[] { "MAIN MENU", "ANA MENÜ", "HAUPTMENÜ", "主菜单" },
            ["fallen"]      = new[] { "DOWN IN PARIS", "PARİS'TE DÜŞTÜN", "GEFALLEN IN PARIS", "倒在巴黎街头" },
            ["retry_space"] = new[] { "PLAY AGAIN", "BAŞTAN BAŞLA", "NOCHMAL", "重新开始" },
            ["rev_gold"]    = new[] { "CONTINUE ({0} GOLD)", "DEVAM ET ({0} ALTIN)", "WEITER ({0} GOLD)", "继续游戏 ({0} 金币)" },
            ["rev_buy"]     = new[] { "GET GOLD ({0} G)", "ALTIN AL ({0} G)", "GOLD HOLEN ({0} G)", "获取金币 ({0} 金)" },
            ["rev_max"]     = new[] { "NO CONTINUES LEFT", "DEVAM HAKKI DOLDU", "KEINE WEITER-VERSUCHE", "复活次数已用完" },
            ["rev_ad"]      = new[] { "WATCH AD & CONTINUE (FREE)", "REKLAM İZLE & DEVAM ET (ÜCRETSİZ)", "WERBUNG & WEITER (GRATIS)", "看广告免费复活" },
            ["rev_ad_used"] = new[] { "FREE AD REVIVE USED", "REKLAM HAKKI KULLANILDI", "GRATIS-WERBUNG GENUTZT", "广告复活已使用" },

            // Shop
            ["ars_hdr"]     = new[] { "SHOP  —  27 UPGRADES", "MAĞAZA  —  27 EŞYA", "SHOP  —  27 UPGRADES", "商店  —  27件装备" },
            ["tab_0"]       = new[] { "BLADES (9)", "KILIÇLAR (9)", "KLINGEN (9)", "利刃 (9)" },
            ["tab_1"]       = new[] { "FLAMES (9)", "ALEVLER (9)", "FLAMMEN (9)", "火焰法术 (9)" },
            ["tab_2"]       = new[] { "CHARMS (9)", "TILSIMLAR (9)", "TALISMANE (9)", "护符芯片 (9)" },
            ["stat_0"]      = new[] { "POWER", "GÜÇ", "KRAFT", "威力" },
            ["stat_1"]      = new[] { "RANGE", "MENZİL", "REICHW.", "范围" },
            ["stat_2"]      = new[] { "SPEED", "HIZ", "TEMPO", "速度" },
            ["equipped"]    = new[] { "EQUIPPED", "KUŞANILI", "AUSGERÜSTET", "已装备" },
            ["equip"]       = new[] { "EQUIP", "KUŞAN", "AUSRÜSTEN", "装备" },
            ["owned"]       = new[] { "OWNED", "SAHİP", "BESITZT", "已拥有" },
            ["buy_gold"]    = new[] { "BUY ({0} G)", "SATIN AL ({0} G)", "KAUFEN ({0} G)", "购买 ({0} 金)" },
            ["need_gold"]   = new[] { "NEED {0} G -> SHOP", "ALTIN AL ({0} G)", "BRAUCHE {0} G -> SHOP", "金币不足 ({0} 金)" },
            ["upg_btn"]     = new[] { "UPGRADE LV.{0} ({1} G)", "YÜKSELT LV.{0} ({1} G)", "UPGRADE LV.{0} ({1} G)", "升级至 LV.{0} ({1} 金)" },
            ["upg_max"]     = new[] { "MAX LEVEL (LV.5)", "MAKSİMUM SEVİYE (LV.5)", "MAX-LEVEL (LV.5)", "已满级 (LV.5)" },
            ["plus_gold"]   = new[] { "+ GET GOLD", "+ ALTIN AL", "+ GOLD", "+ 获取金币" },
            ["ad_free"]     = new[] { "AD-FREE ACTIVE", "REKLAMSIZ AKTİF", "WERBEFREI AKTIV", "已去强制广告" },
            ["shop_ad_t"]   = new[] { "FREE +{0} GOLD (WATCH AD)", "ÜCRETSİZ +{0} ALTIN (REKLAM İZLE)", "GRATIS +{0} GOLD (WERBUNG)", "免费领取 +{0} 金币 (看广告)" },
            ["shop_ad_d"]   = new[] { "100% optional short video ad for instant gold.", "Tamamen isteğe bağlı kısa reklam, anında altın!", "Freiwillige kurze Werbung für sofortiges Gold.", "完全自愿观看短视频广告，立即获得金币。" },
            ["shop_watch"]  = new[] { "WATCH (+75 G)", "İZLE (+75 G)", "ANSEHEN (+75 G)", "观看 (+75 金)" },
            ["shop_wait"]   = new[] { "WAIT...", "BEKLE...", "WARTEN...", "请稍候..." },
            ["pack_noads"]  = new[] { "Removes forced ads forever!", "Zorunlu reklamları kalıcı kaldırır!", "Entfernt Pflichtwerbung dauerhaft!", "永久移除所有强制插屏广告！" },
            ["iap_restore"] = new[] { "RESTORE PURCHASES", "SATIN ALIMLARI GERİ YÜKLE", "KÄUFE WIEDERHERSTELLEN", "恢复购买记录" },
            ["iap_restore_ok"] = new[] { "Ad-Free status restored!", "Reklamsız kullanım geri yüklendi!", "Werbefrei-Status wiederhergestellt!", "已恢复免广告状态！" },
            ["iap_restore_none"] = new[] { "No previous purchases found.", "Önceki satın alım bulunamadı.", "Keine früheren Käufe gefunden.", "未找到以前的购买记录。" },
            ["iap_restore_fail"] = new[] { "Could not restore. Try again.", "Geri yüklenemedi. Tekrar dene.", "Wiederherstellung fehlgeschlagen.", "恢复失败，请重试。" },
            ["iap_connecting"] = new[] { "Connecting to Store...", "Mağazaya bağlanılıyor...", "Verbinde mit Store...", "正在连接商店..." },
            ["ad_not_ready"] = new[] { "Ad is loading, try again shortly.", "Reklam hazırlanıyor, birazdan tekrar dene.", "Werbung lädt, gleich nochmal versuchen.", "广告正在加载，请稍后再试。" },
            ["privacy_btn"] = new[] { "PRIVACY POLICY", "GİZLİLİK POLİTİKASI", "DATENSCHUTZ", "隐私政策" },
            ["terms_btn"]   = new[] { "TERMS OF USE", "KULLANIM KOŞULLARI", "NUTZUNGSBED.", "使用条款" },

            // Settings (Concise crisp labels — zero horizontal overflow on any screen!)
            ["set_master"]  = new[] { "MASTER VOLUME", "ANA SES", "GESAMTLAUTSTÄRKE", "主音量" },
            ["set_music"]   = new[] { "MUSIC VOLUME", "MÜZİK SESİ", "MUSIK", "背景音乐" },
            ["set_sfx"]     = new[] { "SOUND EFFECTS", "EFEKT SESLERİ", "SOUNDEFFEKTE", "音效音量" },
            ["set_mobile"]  = new[] { "MOBILE TOUCH", "MOBİL KONTROL", "TOUCH-STEUERUNG", "触控按键" },
            ["set_shake"]   = new[] { "SCREEN SHAKE", "EKRAN SARSINTISI", "KAMERAWACKELN", "屏幕震动" },
            ["set_lowq"]    = new[] { "LOW QUALITY", "DÜŞÜK KALİTE", "NIEDRIGE GRAFIK", "低画质模式" },
            ["set_lang"]    = new[] { "LANGUAGE", "OYUN DİLİ", "SPRACHE", "游戏语言" },
            ["set_hud_edit"]= new[] { "CUSTOMIZE HUD & BUTTONS", "HUD & BUTON DÜZENİ", "HUD & TASTEN ANPASSEN", "自定义按键布局" },
            ["hud_ed_hint"] = new[] { "DRAG BUTTONS TO MOVE  •  TAP TO RESIZE", "BUTONLARI SÜRÜKLE  •  SEÇ VE BOYUTLANDIR", "TASTEN ZIEHEN  •  TIPPEN FÜR GRÖSSE", "拖动按键移动  •  点击调整大小" },
            ["hud_ed_sel"]  = new[] { "SELECTED", "SEÇİLİ", "TASTE", "单个" },
            ["hud_ed_all"]  = new[] { "ALL", "TOPLU", "ALLE", "全部" },
            ["hud_ed_reset"]= new[] { "RESET", "SIFIRLA", "RESET", "重置" },
            ["hud_ed_save"] = new[] { "SAVE", "KAYDET", "SPEICHERN", "保存" },

            // Controls Guide (100% Mobile Touch — zero PC key references!)
            ["htp_1_t"]     = new[] { "BLADE BUTTON — 3-HIT COMBO", "KILIÇ SEMBOLÜ — 3'LÜ KOMBO", "KLINGE — 3ER-KOMBO", "利刃图标 — 三段连击" },
            ["htp_1_d"]     = new[] { "3 distinct strikes. The 3rd hit deals heavy finisher damage!", "3 farklı vuruş. 3. darbe ağır bitirici hasar verir!", "3 verschiedene Hiebe. Der 3. Treffer haut richtig rein!", "三段不同挥斩动作，第三击造成高额终结伤害！" },
            ["htp_2_t"]     = new[] { "FLAME BUTTON — FIREBALL SPELL", "ALEV SEMBOLÜ — ALEV BÜYÜSÜ", "FLAMME — FEUERBALL", "火焰图标 — 火焰法术" },
            ["htp_2_d"]     = new[] { "Stand firm and launch piercing flames, 3-way plasma, or 5-way volleys.", "Olduğun yerde durup delici alev, 3'lü veya 5'li alev fırlat.", "Steh fest und feuere durchdringende oder 3er/5er-Feuerbälle.", "原地蓄力发射穿透火球、三发或五发扇形烈焰。" },
            ["htp_3_t"]     = new[] { "SHIELD BUTTON — PARRY & DEFLECT", "KALKAN SEMBOLÜ — SAVUNMA & SEKTİRME", "SCHILD — PARIEREN & ABWEHREN", "护盾图标 — 招架与反弹" },
            ["htp_3_d"]     = new[] { "Blocks melee strikes and bounces enemy fireballs right back!", "Yakın darbeleri bloklar, gelen alev toplarını düşmana sektirir!", "Blockt Nahkampf und lenkt gegnerische Feuerbälle zurück!", "格挡近战攻击并将敌人的火球反弹回去！" },
            ["htp_4_t"]     = new[] { "RARE GOLD & CONTINUE SYSTEM", "NADİR ALTIN & DEVAM ETME", "SELTENES GOLD & WEITERSPIELEN", "稀有金币与复活机制" },
            ["htp_4_d"]     = new[] { "Enemies drop rare gold coins; Bosses rain gold. Revive with Gold or 1 free Ad!", "Düşmanlardan nadir altın düşer, Boss'lar altın yağdırır. Altın veya reklamla devam et!", "Gegner droppen seltenes Gold; Bosse lassen es regnen. Weiter per Gold oder 1 Werbung!", "敌人稀有掉落金币，首领必掉大量金币。阵亡可用金币或1次免费广告复活！" },

            // Natural, Casual, Non-Cringey 1-Sentence Dialogues!
            ["dlg_intro_1"] = new[] { "Wrong street, pal.", "Yanlış sokaktasın dostum.", "Falsche Straße, Kumpel.", "走错街了，伙计。" },
            ["dlg_intro_2"] = new[] { "Not leaving yet.", "Daha işim bitmedi.", "Ich geh noch nicht.", "我还没打算走。" },

            ["dlg_b1_1"]    = new[] { "Step back, guys. I got this.", "Çekilin kenara, ben hallederim.", "Weg da Leute, ich mach das.", "都闪开，这人交给我。" },
            ["dlg_b1_2"]    = new[] { "Finally, someone decent.", "Sonunda adam gibi biri.", "Endlich mal ein richtiger Gegner.", "总算来个像样的了。" },

            ["dlg_b2_1"]    = new[] { "Still standing? Not bad.", "Hâlâ ayakta mısın? İyiymiş.", "Immer noch auf den Beinen? Nicht übel.", "还站着呢？有点本事。" },
            ["dlg_b2_2"]    = new[] { "Your turn.", "Sıra sende.", "Du bist dran.", "轮到你了。" },
        };

        private static readonly string[][] CrowdShoutsByLang =
        {
            new[] { "ALLEZ!", "BRAVO!", "NICE ONE!", "GO RENÉ!", "KEEP GOING!" },
            new[] { "ALLEZ!", "HELAL!", "İYİ VURDUN!", "DEVAM ET!", "BRAVO!" },
            new[] { "ALLEZ!", "STARK!", "WEITER SO!", "BRAVO!", "SAUBER!" },
            new[] { "干得好！", "漂亮！", "继续上！", "太强了！", "好样的！" }
        };

        // 27 Paris-Themed Item Names & Short Tags in 4 Languages (EN, TR, DE, ZH)
        private static readonly string[][][] ItemNames =
        {
            // Cat 0: Blades (9)
            new[]
            {
                new[] { "NOIR SABER",       "KARA KILIÇ",       "SCHWARZ-SÄBEL",    "暗夜军刀" },
                new[] { "SEINE RAPIER",     "SEİNE MEÇİ",       "SEINE-RAPIER",     "塞纳刺剑" },
                new[] { "EMBER CUTLASS",    "ALEVLİ PALA",      "GLUT-SÄBEL",       "余烬弯刀" },
                new[] { "BASTILLE FANG",    "BASTİLLE DİŞİ",    "BASTILLE-KLINGE",  "巴士底之牙" },
                new[] { "MARAIS EDGE",      "MARAİS KILICI",    "MARAIS-KLINGE",    "玛黑弧刃" },
                new[] { "IRON GENDARME",    "DEMİR MUHAFIZ",    "EISENWACHE",       "铁卫重刃" },
                new[] { "LOUVRE VIPER",     "LOUVRE ENGİREĞİ",  "LOUVRE-VIPER",     "卢浮毒蛇" },
                new[] { "CRIMSON ECLIPSE",  "KIZIL TUTULMA",    "BLUT-EKLIPSE",     "绯红蚀刃" },
                new[] { "PARIS RECKONING",  "PARİS KIYAMETİ",   "PARIS-RICHTER",    "巴黎裁决" },
            },
            // Cat 1: Flame Spells (9)
            new[]
            {
                new[] { "STREET FLARE",     "ALEV TOPU",        "STRASSENFLAMME",   "街头火球" },
                new[] { "AZURE VOLLEY",     "MAVİ PLAZMA",      "AZUR-SALVE",       "蔚蓝三连焰" },
                new[] { "VIOLET SPARK",     "MOR KIYAMET",      "VIOLETT-FUNKE",    "紫罗兰连射" },
                new[] { "CINDER RAIN",      "KOR YAĞMURU",      "ASCHENREGEN",      "余烬之雨" },
                new[] { "DRAGON BREATH",    "EJDER NEFESİ",     "DRACHENATEM",      "龙息烈焰" },
                new[] { "FROST PLASMA",     "BUZUL ALEV",       "FROST-PLASMA",     "霜蓝等离子" },
                new[] { "SOLAR BURST",      "GÜNEŞ PATLAMASI",  "SONNENSTOSS",      "烈日爆炎" },
                new[] { "VOID BARRAGE",     "KARANLIK BURÇ",    "LEEREN-SALVE",     "虚空五连弹" },
                new[] { "INFERNO CROWN",    "CEHENNEM TOPU",    "INFERNO-KRONE",    "地狱冠冕" },
            },
            // Cat 2: Charms / Chips (9)
            new[]
            {
                new[] { "LUCKY MEDAL",      "ŞANS MADALYONU",   "GLÜCKSMEDAILLE",   "幸运徽章" },
                new[] { "REFLEX CHARM",     "REFLEKS TILSIMI",  "REFLEX-AMULETT",   "反射护符" },
                new[] { "WOLF SPIRIT",      "KURT ÖFKESİ",      "WOLFSGEIST",       "孤狼意志" },
                new[] { "GOLD MAGNET",      "ALTIN MIKNATISI",  "GOLDMAGNET",       "金币磁石" },
                new[] { "KEVLAR COAT",      "ZIRHLI PALTO",     "KEVLAR-MANTEL",    "凯夫拉风衣" },
                new[] { "SHADOW STEP",      "GÖLGE ADIMI",      "SCHATTENSCHRITT",  "暗影步法" },
                new[] { "PARIS SEAL",       "PARİS MÜHRÜ",      "PARIS-SIEGEL",     "巴黎印记" },
                new[] { "BLOOD PACT",       "KAN BAĞI",         "BLUTPAKT",         "血之契约" },
                new[] { "PHOENIX CREST",    "ANKA TILSIMI",     "PHÖNIX-WAPPEN",    "凤凰纹章" },
            }
        };

        private static readonly string[][][] ItemTags =
        {
            new[]
            {
                new[] { "BALANCED 3-HIT", "DENGELİ 3'LÜ", "SOLIDE 3ER-KOMBO", "均衡三连斩" },
                new[] { "+20% REACH", "+%20 MENZİL", "+20% REICHWEITE", "+20% 攻击距离" },
                new[] { "+1 HEAVY DMG", "+1 AĞIR HASAR", "+1 SCHADEN", "+1 重击伤害" },
                new[] { "+35% SPECIAL", "+%35 ÖZEL GÜÇ", "+35% SPEZIAL", "+35% 充能速度" },
                new[] { "WIDE SWEEP", "GENİŞ TARAMA", "BREITER HIEB", "大范围横扫" },
                new[] { "+2 ARMOR BREAK", "+2 ZIRH KIRAN", "+2 RÜSTUNGSBRUCH", "+2 破甲伤害" },
                new[] { "FAST & LIGHT", "SERİ & AZ STAMİNA", "SCHNELL & LEICHT", "极速低耗" },
                new[] { "HUGE REACH", "DEV MENZİL", "RIESEN-REICHW.", "超长斩距" },
                new[] { "MYTHIC MAX", "EFSANEVİ MAX", "MYTHISCH MAX", "传说满属性" },
            },
            new[]
            {
                new[] { "PIERCING ORB", "DELİCİ ALEV", "DURCHBOHREND", "穿透火球" },
                new[] { "3-WAY PLASMA", "3'LÜ MAVİ ALEV", "3ER-PLASMA", "三发扇形焰" },
                new[] { "5 AMMO RAPID", "5 MERMİ SERİ", "5 SCHUSS SCHNELL", "5发速射" },
                new[] { "4 AMMO +1 DMG", "4 MERMİ +1 HASAR", "4 SCHUSS +1 DMG", "4发高伤" },
                new[] { "HEAVY +2 DMG", "AĞIR +2 HASAR", "SCHWER +2 DMG", "重型+2伤害" },
                new[] { "3-WAY +1 DMG", "3'LÜ +1 HASAR", "3ER +1 SCHADEN", "三发+1伤害" },
                new[] { "3-WAY +2 DMG", "3'LÜ +2 HASAR", "3ER +2 SCHADEN", "三发+2伤害" },
                new[] { "5-WAY VOLLEY", "5'Lİ YELPAZE", "5ER-SALVE", "五发散射" },
                new[] { "MYTHIC 5-WAY", "EFSANEVİ 5'Lİ", "MYTHISCH 5ER", "传说五连焰" },
            },
            new[]
            {
                new[] { "+1 SHIELD / 25 KILLS", "25 KILL +1 KALKAN", "+1 SCHILD / 25 KILLS", "25杀获1护盾" },
                new[] { "WIDE PARRY", "GENİŞ BLOK", "WEITER PARRY", "延长格挡" },
                new[] { "+35% STAMINA", "+%35 STAMİNA", "+35% AUSDAUER", "+35% 体力恢复" },
                new[] { "+35% GOLD & MAGNET", "+%35 ALTIN & ÇEKİM", "+35% GOLDMAGNET", "+35% 金币吸取" },
                new[] { "START +1 SHIELD", "BAŞTA +1 KALKAN", "START +1 SCHILD", "开局+1护盾" },
                new[] { "+45% STAM & PARRY", "SERİ DASH & BLOK", "+45% AUSDAUER", "极速闪避格挡" },
                new[] { "+55% GOLD & SPEC", "+%55 ALTIN & ÖZEL", "+55% GOLD & SPEZ.", "+55% 金币充能" },
                new[] { "+1 SHIELD & +60% STAM", "+1 KALKAN & STAM", "+1 SCHILD & +60%", "护盾与高体力" },
                new[] { "MYTHIC: +1 HP +75% G", "EFSANEVİ: +1 CAN +%75 G", "MYTHISCH: +1 HP +75%", "传说全能护符" },
            }
        };

        public static string Get(string key)
        {
            if (Table.TryGetValue(key, out string[] arr))
            {
                int idx = Mathf.Clamp((int)Current, 0, arr.Length - 1);
                return arr[idx];
            }
            return key;
        }

        public static string Format(string key, params object[] args)
        {
            string fmt = Get(key);
            try { return string.Format(fmt, args); }
            catch { return fmt; }
        }

        public static string RandomCrowdShout()
        {
            int l = Mathf.Clamp((int)Current, 0, CrowdShoutsByLang.Length - 1);
            var arr = CrowdShoutsByLang[l];
            return arr[Random.Range(0, arr.Length)];
        }

        public static string RandomLoadingTip() => Get($"tip_{Random.Range(0, 5)}");

        public static string ItemName(int cat, int idx)
        {
            cat = Mathf.Clamp(cat, 0, 2);
            idx = Mathf.Clamp(idx, 0, 8);
            return ItemNames[cat][idx][Mathf.Clamp((int)Current, 0, 3)];
        }

        // Localized Gold Store Pack Names & Badges in ALL 4 Languages (EN, TR, DE, ZH)
        private static readonly string[][] PackTitles =
        {
            new[] { "STREET POUCH",    "SOKAK KESESİ",        "STRASSENBEUTEL",  "街头钱袋" },
            new[] { "MERCENARY CHEST", "PARALI ASKER SANDIĞI", "SÖLDNERTRUHE",    "佣兵宝箱" },
            new[] { "SYNDICATE VAULT", "SENDİKA KASASI",      "SYNDIKAT-TRESOR", "暗影金库" },
            new[] { "PARIS IMPERIAL",  "PARİS HAZİNESİ",      "PARIS-SCHATZ",    "巴黎皇家宝库" }
        };

        private static readonly string[][] PackBadges =
        {
            new[] { "AD-FREE!",        "REKLAMSIZ!",          "WERBEFREI!",      "免广告！" },
            new[] { "MOST POPULAR",    "EN POPÜLER +%20",     "BELIEBT +20%",    "最受欢迎 +20%" },
            new[] { "+35% BONUS",      "+%35 BONUS",          "+35% BONUS",      "+35% 额外赠送" },
            new[] { "BEST VALUE",      "EN AVANTAJLI",        "BESTER WERT",     "超值特惠" }
        };

        public static string PackTitle(int idx)
        {
            idx = Mathf.Clamp(idx, 0, PackTitles.Length - 1);
            return PackTitles[idx][Mathf.Clamp((int)Current, 0, 3)];
        }

        public static string PackBadge(int idx)
        {
            idx = Mathf.Clamp(idx, 0, PackBadges.Length - 1);
            return PackBadges[idx][Mathf.Clamp((int)Current, 0, 3)];
        }

        public static string ItemTag(int cat, int idx)
        {
            cat = Mathf.Clamp(cat, 0, 2);
            idx = Mathf.Clamp(idx, 0, 8);
            return ItemTags[cat][idx][Mathf.Clamp((int)Current, 0, 3)];
        }
    }
}
