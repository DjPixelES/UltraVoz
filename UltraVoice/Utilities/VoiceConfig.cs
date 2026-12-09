using System;
using System.Collections.Generic;
using PluginConfig.API;
using PluginConfig.API.Fields;
using UltraVoice.Characters;
using UnityEngine;

namespace UltraVoice.Utilities
{
    public class VoiceConfig
    {
        public PluginConfigurator Config { get; }

        ConfigPanel Root => Config.rootPanel;

        public VoiceConfig()
        {
            Config = PluginConfigurator.Create(UltraVoicePlugin.PluginName, UltraVoicePlugin.PluginGuid);
            Config.icon = UpdateChecker.LoadIcon("UltraVoice.Images.notiffy_icon.png");

            UltraVoicePlugin.TogglesPanel = CreatePanel(Root, "toggles", "Activar/desactivar líneas de enemigos");
            UltraVoicePlugin.ActorPanel = CreatePanel(Root, "actors", "Actores de voz");
            UltraVoicePlugin.VolumePanel = CreatePanel(Root, "volumes", "Volumen");
            UltraVoicePlugin.SubtitleColorsPanel = CreatePanel(Root, "subtitlecolors", "Colores de subtítulos");

            UltraVoicePlugin.VoiceCooldown = CreateSlider(Root, "cooldown", "Tiempo entre línea y línea", 0.25f, 0f, 0.5f, 2);

            UltraVoicePlugin.SubtitleLimit = new IntField(Root, "Subtítulos máximos", "subtitlelimit", 5, 1, 10);

            BuildToggles();
            BuildSubtitleColors();
            BuildVoiceActors();
            BuildVolumes();

            UltraVoicePlugin.MasterVoiceEnabled.postValueChangeEvent += _ => RefreshInteractable();
            UltraVoicePlugin.SubtitleColorsEnabled.postValueChangeEvent += _ => RefreshInteractable();
            UltraVoicePlugin.V1VoiceEnabled.postValueChangeEvent += _ => RefreshInteractable();
            UltraVoicePlugin.PowerVoiceActorField.postValueChangeEvent += _ => RefreshInteractable();

            RefreshInteractable();
        }

        static void RefreshInteractable()
        {
            bool master = UltraVoicePlugin.MasterVoiceEnabled.value;

            UltraVoicePlugin.VoiceCooldown.interactable = master;
            UltraVoicePlugin.SubtitleLimit.interactable = master;

            UltraVoicePlugin.EnemyTogglesPanel.interactable = master;
            UltraVoicePlugin.ActorPanel.interactable = master;
            UltraVoicePlugin.MasterVolumeField.interactable = master;
            UltraVoicePlugin.EnemyVolumePanel.interactable = master;

            UltraVoicePlugin.SubtitleColorsEnabled.interactable = master;
            UltraVoicePlugin.CharacterSubtitleColorsPanel.interactable = master && UltraVoicePlugin.SubtitleColorsEnabled.value;

            UltraVoicePlugin.V1LinesPanel.interactable = master && UltraVoicePlugin.V1VoiceEnabled.value;

            UltraVoicePlugin.PowerVoicePoolPanel.interactable = master
                && UltraVoicePlugin.PowerVoiceActorField.value == UltraVoicePlugin.PowerVoiceActor.Random;
        }

        void BuildToggles()
        {
            ConfigPanel toggles = UltraVoicePlugin.TogglesPanel;

            UltraVoicePlugin.MasterVoiceEnabled = CreateSetting("mastervoice", "Activar líneas de voz", true, toggles);

            ConfigPanel enemies = CreatePanel(toggles, "enemytoggles", "Lista de enemigos con voz");
            UltraVoicePlugin.EnemyTogglesPanel = enemies;

            /*UltraVoicePlugin.CerberusVoiceEnabled = CreateEnemyToggle("cerberusvoice", "Cerbero", true, enemies);
            UltraVoicePlugin.DeathcatcherVoiceEnabled = CreateEnemyToggle("deathcatchervoice", "Atrapamuertes", true, enemies);
            UltraVoicePlugin.EarthmoverVoiceEnabled = CreateEnemyToggle("earthmovervoice", "Devastamundos", true, enemies);
            UltraVoicePlugin.FerrymanVoiceEnabled = CreateEnemyToggle("ferrymanvoice", "Barquero", true, enemies);
            UltraVoicePlugin.FilthVoiceEnabled = CreateEnemyToggle("filthvoice", "Inmundo", true, enemies);
            UltraVoicePlugin.GeryonVoiceEnabled = CreateEnemyToggle("geryonvoice", "Gerión", true, enemies);
            UltraVoicePlugin.GuttermanVoiceEnabled = CreateEnemyToggle("guttermanvoice", "Alcantarillero", true, enemies);
            UltraVoicePlugin.GuttertankVoiceEnabled = CreateEnemyToggle("guttertankvoice", "Alcantaritanque", true, enemies);
            UltraVoicePlugin.MassVoiceEnabled = CreateEnemyToggle("massvoice", "Masa Horrenda", true, enemies);
            UltraVoicePlugin.IdolVoiceEnabled = CreateEnemyToggle("idolvoice", "Ídolo", true, enemies);
            UltraVoicePlugin.InsurrectionistVoiceEnabled = CreateEnemyToggle("Insurrectionist", "Insurrecto", true, enemies);
            UltraVoicePlugin.LeviathanVoiceEnabled = CreateEnemyToggle("levivoice", "Leviatán", true, enemies);
            UltraVoicePlugin.MauriceVoiceEnabled = CreateEnemyToggle("mauricevoice", "Cara Maliciosa", true, enemies);
            UltraVoicePlugin.MannequinVoiceEnabled = CreateEnemyToggle("mannequinvoice", "Maniquí", true, enemies);
            UltraVoicePlugin.MindflayerVoiceEnabled = CreateEnemyToggle("mindflayervoice", "Azotamentes", true, enemies);
            UltraVoicePlugin.MirrorReaperVoiceEnabled = CreateEnemyToggle("mirrorreapervoice", "Sesgaespejos", true, enemies);
            UltraVoicePlugin.PowerAltVoiceEnabled = CreateEnemyToggle("poweraltvoice", "Potestad (Voz alternativa)", true, enemies);
            UltraVoicePlugin.ProvidenceVoiceEnabled = CreateEnemyToggle("providencevoice", "Providencia", true, enemies);
            UltraVoicePlugin.SchismVoiceEnabled = CreateEnemyToggle("schismvoice", "Amalgama", true, enemies);
            UltraVoicePlugin.SentryVoiceEnabled = CreateEnemyToggle("sentryvoice", "Centinela", true, enemies);
            UltraVoicePlugin.ShopTerminalVoiceEnabled = CreateEnemyToggle("shopterminalvoice", "Terminal (Tienda)", true, enemies);
            UltraVoicePlugin.SoldierVoiceEnabled = CreateEnemyToggle("soldiervoice", "Soldado", true, enemies);
            UltraVoicePlugin.StalkerVoiceEnabled = CreateEnemyToggle("stalkervoice", "Acechador", true, enemies);
            UltraVoicePlugin.StrayVoiceEnabled = CreateEnemyToggle("strayvoice", "Errante", true, enemies);
            UltraVoicePlugin.StreetcleanerVoiceEnabled = CreateEnemyToggle("streetcleanervoice", "Purificador", true, enemies);*/
            UltraVoicePlugin.SwordsmachineVoiceEnabled = CreateEnemyToggle("swordsmachinevoice", "Espadachín", true, enemies);
            /*UltraVoicePlugin.V1VoiceEnabled = CreateEnemyToggle("v1voice", "V1", true, enemies);

            ConfigPanel v1Lines = CreatePanel(enemies, "v1lines", "Categorías de líneas de V1");
            UltraVoicePlugin.V1LinesPanel = v1Lines;

            (string key, string name)[] v1Categories =
            {
                ("kill", "Tras +MUERTE"),
                ("multikill", "Tras +MATANZA"),
                ("bosskill", "Tras muerte de jefe"),
                ("headshot", "Tras +HEADSHOT"),
                ("airshot", "Tras +MUERTE AÉREA"),
                ("environmental", "Tras muerte por ambiente"),
                ("crushed", "Tras +APLASTADO"),
                ("ricoshot", "Tras +TELE-TIRO"),
                ("levelstart", "Al iniciar nivel"),
                ("maxstyle", "Al alcanzar estilo máximo"),
                ("rank", "Tras un rango en un nivel"),
                ("parry", "Tras +DESVÍO"),
                ("enrage", "Tras +FURIOSO"),
                ("death", "Al morir"),
                ("pickup", "Al conseguir un arma"),
                ("dualwield", "Al conseguir potenciador"),
                ("purchase", "Al comprar"),
                ("skull", "Al agarrar cráneo"),
                ("checkpoint", "Al alcanzar punto de control"),
                ("respawn", "Al reaparecer"),
                ("secret", "Al conseguir orbe de alma")
            };

            foreach (var (key, name) in v1Categories)
                UltraVoicePlugin.V1LineToggles[key] = CreateSetting($"v1line_{key}", name, true, v1Lines);

            UltraVoicePlugin.V2VoiceEnabled = CreateEnemyToggle("v2voice", "V2", true, enemies);
            UltraVoicePlugin.VirtueVoiceEnabled = CreateEnemyToggle("virtuevoice", "Virtud", true, enemies);
            UltraVoicePlugin.WickedVoiceEnabled = CreateEnemyToggle("wickedvoice", "Algo maligno", true, enemies);*/
        }

        void BuildSubtitleColors()
        {
            ConfigPanel colors = UltraVoicePlugin.SubtitleColorsPanel;

            UltraVoicePlugin.SubtitleColorsEnabled = CreateSetting("subtitlecolorsenabled", "Activar subtítulos con colores", true, colors);

            ConfigPanel perCharacter = CreatePanel(colors, "charsubtitlecolors", "Colores de subtítulos de enemigos");
            UltraVoicePlugin.CharacterSubtitleColorsPanel = perCharacter;

            (string key, string label)[] subtitleColorCharacters =
            {
                /*("Cerberus", "Cerbero"),
                ("Deathcatcher", "Atrapamuertes"),
                ("Ferryman", "Barquero"),
                ("Geryon", "Gerión"),
                ("Gutterman", "Alcantarillero"),
                ("Guttertank", "Alcantaritanque"),
                ("HideousMass", "Masa Horrenda"),
                ("Idol", "Ídolo"),
                ("Insurrectionist", "Insurrecto"),
                ("MaliciousFace", "Cara Maliciosa"),
                ("Mannequin", "Maniquí"),
                ("Mindflayer", "Azotamentes"),
                ("MirrorReaper", "Sesgaespejos"),
                ("Power", "Potestad"),
                ("Providence", "Providencia"),
                ("Sentry", "Centinela"),
                ("Stalker", "Acechador"),
                ("ShopTerminal", "Terminal (Tienda)"),
                ("Streetcleaner", "Purificador"),*/
                ("Swordsmachine", "Espadachín"),
                /*("V1", "V1"),
                ("V2", "V2"),
                ("Virtue", "Virtud"),
                ("Wicked", "Algo maligno")*/
            };

            foreach (var (key, label) in subtitleColorCharacters)
                UltraVoicePlugin.SubtitleColorToggles[key] = CreateSetting($"subcolor_{key.ToLowerInvariant()}", label, true, perCharacter);
        }

        void BuildVoiceActors()
        {
            ConfigPanel actors = UltraVoicePlugin.ActorPanel;

            /*UltraVoicePlugin.CerberusVoiceActorField = CreateActorSetting("cerbvoiceactor", "Cerbero", UltraVoicePlugin.CerberusVoiceActor.Mel, actors,
                (UltraVoicePlugin.CerberusVoiceActor.Mel, "Mel"),
                (UltraVoicePlugin.CerberusVoiceActor.Soil, "Buried Soil"),
                (UltraVoicePlugin.CerberusVoiceActor.Rotund, "Rotund"));*/

            /*UltraVoicePlugin.EarthmoverVoiceActorField = CreateActorSetting("earthmovervoiceactor", "Earthmover", UltraVoicePlugin.EarthmoverVoiceActor.Rotund, actors,
                (UltraVoicePlugin.EarthmoverVoiceActor.Rotund, "Rotund"),
                (UltraVoicePlugin.EarthmoverVoiceActor.Tondar, "TondarYZD"),
                (UltraVoicePlugin.EarthmoverVoiceActor.Megaslash, "Megaslash"));

            UltraVoicePlugin.FerrymanVoiceActorField = CreateActorSetting("ferryvoiceactor", "Barquero", UltraVoicePlugin.FerrymanVoiceActor.Mel, actors,
                (UltraVoicePlugin.FerrymanVoiceActor.Mel, "Mel"),
                (UltraVoicePlugin.FerrymanVoiceActor.Soil, "Buried Soil"),
                (UltraVoicePlugin.FerrymanVoiceActor.Nicky, "Nicky"));

            UltraVoicePlugin.GeryonVoiceActorField = CreateActorSetting("geryonvoiceactor", "Gerión", UltraVoicePlugin.GeryonVoiceActor.TheRatmanValinMegaslash, actors,
                (UltraVoicePlugin.GeryonVoiceActor.TheRatmanValinMegaslash, "TheRatman, Valin, Megalash"),
                (UltraVoicePlugin.GeryonVoiceActor.Mel, "Mel"));

            UltraVoicePlugin.GuttermanVoiceActorField = CreateActorSetting("gmvoiceactor", "Alcantarillero", UltraVoicePlugin.GuttermanVoiceActor.Mel, actors,
                (UltraVoicePlugin.GuttermanVoiceActor.Mel, "Mel"),
                (UltraVoicePlugin.GuttermanVoiceActor.Lemen, "Lemen"));

            UltraVoicePlugin.GuttertankVoiceActorField = CreateActorSetting("gtvoiceactor", "Alcantaritanque", UltraVoicePlugin.GuttertankVoiceActor.Mel, actors,
                (UltraVoicePlugin.GuttertankVoiceActor.Mel, "Mel"),
                (UltraVoicePlugin.GuttertankVoiceActor.Virchew, "Virchew"));

            UltraVoicePlugin.IdolVoiceActorField = CreateActorSetting("idolvoiceactor", "Ídolo", UltraVoicePlugin.IdolVoiceActor.Voinvi, actors,
                (UltraVoicePlugin.IdolVoiceActor.Voinvi, "Voinvi"),
                (UltraVoicePlugin.IdolVoiceActor.Virchew, "Virchew"));

            UltraVoicePlugin.MirrorReaperVoiceActorField = CreateActorSetting("mrvoiceactor", "Sesgaespejos", UltraVoicePlugin.MirrorReaperVoiceActor.Noto, actors,
                (UltraVoicePlugin.MirrorReaperVoiceActor.Noto, "Noto"),
                (UltraVoicePlugin.MirrorReaperVoiceActor.Rotund, "Rotund"));

            UltraVoicePlugin.PowerVoiceActorField = CreateActorSetting("powervoiceactor", "Potestad", UltraVoicePlugin.PowerVoiceActor.Random, actors,
                (UltraVoicePlugin.PowerVoiceActor.Random, "Al azar"),
                (UltraVoicePlugin.PowerVoiceActor.Cazsu, "Cazsu (Masc)"),
                (UltraVoicePlugin.PowerVoiceActor.Goober, "Goober (Masc)"),
                (UltraVoicePlugin.PowerVoiceActor.NotoMasc, "Noto (Masc)"),
                (UltraVoicePlugin.PowerVoiceActor.Vanilla, "Kennady (Fem)"),
                (UltraVoicePlugin.PowerVoiceActor.Mel, "Mel (Fem)"),
                (UltraVoicePlugin.PowerVoiceActor.NotoFem, "Noto (Fem)"));

            ConfigPanel powerPool = CreatePanel(actors, "powervoicepool", "Banco de voces de Potestad");
            UltraVoicePlugin.PowerVoicePoolPanel = powerPool;

            foreach (string actor in UltraVoicePlugin.PowerVoiceOrder)
                UltraVoicePlugin.PowerVoiceToggles[actor] = CreateSetting($"powervoice_{actor.ToLowerInvariant()}", UltraVoicePlugin.PowerVoiceNames[actor], true, powerPool);

            UltraVoicePlugin.SentryVoiceActorField = CreateActorSetting("svoiceactor", "Centinela", UltraVoicePlugin.SentryVoiceActor.Goober, actors,
                (UltraVoicePlugin.SentryVoiceActor.Noto, "Noto"),
                (UltraVoicePlugin.SentryVoiceActor.Goober, "Goober"));

            UltraVoicePlugin.ShopTerminalVoiceActorField = CreateActorSetting("shopterminalvoiceactor", "Terminal (Tienda)", UltraVoicePlugin.ShopTerminalVoiceActor.Bouncy, actors,
                (UltraVoicePlugin.ShopTerminalVoiceActor.Bouncy, "Bouncy"),
                (UltraVoicePlugin.ShopTerminalVoiceActor.Goober, "Goober"));

            /*UltraVoicePlugin.SwordsmachineVoiceActorField = CreateActorSetting("smvoiceactor", "Swordsmachine", UltraVoicePlugin.SwordsmachineVoiceActor.Mel, actors,
                (UltraVoicePlugin.SwordsmachineVoiceActor.Mel, "Mel"),
                (UltraVoicePlugin.SwordsmachineVoiceActor.Noto, "Noto"),
                (UltraVoicePlugin.SwordsmachineVoiceActor.Soil, "Buried Soil"));*/

            UltraVoicePlugin.SwordsmachineVoiceActorField = CreateActorSetting("smvoiceactor", "Espadachín", UltraVoicePlugin.SwordsmachineVoiceActor.EnderGear, actors,
                (UltraVoicePlugin.SwordsmachineVoiceActor.EnderGear, "EnderGear"));

            /*UltraVoicePlugin.V1VoiceActorField = CreateActorSetting("v1voiceactor", "V1", UltraVoicePlugin.V1VoiceActor.HashCap, actors,
                (UltraVoicePlugin.V1VoiceActor.Cyberlord, "Cyberlord (Masc)"),
                (UltraVoicePlugin.V1VoiceActor.Noto, "Noto (Fem)"),
                (UltraVoicePlugin.V1VoiceActor.HashCap, "HashCap (Masc)"));

            UltraVoicePlugin.V1VoiceActorField.postValueChangeEvent += _ => V1Character.ApplyVoiceActor();

            UltraVoicePlugin.V2VoiceActorField = CreateActorSetting("v2voiceactor", "V2", UltraVoicePlugin.V2VoiceActor.Ruby, actors,
                (UltraVoicePlugin.V2VoiceActor.Ruby, "Ruby (Fem)"),
                (UltraVoicePlugin.V2VoiceActor.Cazsu, "Cazsu (Masc)"));

            UltraVoicePlugin.VirtueVoiceActorField = CreateActorSetting("virtuevoiceactor", "Virtud", UltraVoicePlugin.VirtueVoiceActor.Noto, actors,
                (UltraVoicePlugin.VirtueVoiceActor.Noto, "Noto"),
                (UltraVoicePlugin.VirtueVoiceActor.Virchew, "Virchew"));*/
        }

        void BuildVolumes()
        {
            ConfigPanel volumes = UltraVoicePlugin.VolumePanel;

            UltraVoicePlugin.MasterVolumeField = CreateSlider(volumes, "mastervolume", "Volumen principal", 100f, 0f, 200f, 0);

            ConfigPanel enemyVolumes = CreatePanel(volumes, "enemyvolumes", "Volúmenes de enemigos");
            UltraVoicePlugin.EnemyVolumePanel = enemyVolumes;

            (string key, string displayName, BoolField toggle)[] volumeEnemies =
            {
                /*("Cerberus", "Cerbero", UltraVoicePlugin.CerberusVoiceEnabled),
                ("Earthmover", "Devastamundos", UltraVoicePlugin.EarthmoverVoiceEnabled),
                ("Ferryman", "Barquero", UltraVoicePlugin.FerrymanVoiceEnabled),
                ("Filth", "Inmundo", UltraVoicePlugin.FilthVoiceEnabled),
                ("Geryon", "Gerión", UltraVoicePlugin.GeryonVoiceEnabled),
                ("Gutterman", "Alcantarillero", UltraVoicePlugin.GuttermanVoiceEnabled),
                ("Guttertank", "Alcantaritanque", UltraVoicePlugin.GuttertankVoiceEnabled),
                ("HideousMass", "Masa Horrenda", UltraVoicePlugin.MassVoiceEnabled),
                ("Idol", "Ídolo", UltraVoicePlugin.IdolVoiceEnabled),
                ("Insurrectionist", "Insurrecto", UltraVoicePlugin.InsurrectionistVoiceEnabled),
                ("Leviathan", "Leviatán", UltraVoicePlugin.LeviathanVoiceEnabled),
                ("MaliciousFace", "Cara Maliciosa", UltraVoicePlugin.MauriceVoiceEnabled),
                ("Mannequin", "Maniquí", UltraVoicePlugin.MannequinVoiceEnabled),
                ("Mindflayer", "Azotamentes", UltraVoicePlugin.MindflayerVoiceEnabled),
                ("MirrorReaper", "Sesgaespejos", UltraVoicePlugin.MirrorReaperVoiceEnabled),
                ("PowerAlt", "Potestad (Voz alternativa)", UltraVoicePlugin.PowerAltVoiceEnabled),
                ("Providence", "Providencia", UltraVoicePlugin.ProvidenceVoiceEnabled),
                ("Schism", "Amalgama", UltraVoicePlugin.SchismVoiceEnabled),
                ("Sentry", "Centinela", UltraVoicePlugin.SentryVoiceEnabled),
                ("ShopTerminal", "Terminal (Tienda)", UltraVoicePlugin.ShopTerminalVoiceEnabled),
                ("Soldier", "Soldado", UltraVoicePlugin.SoldierVoiceEnabled),
                ("Stalker", "Acechador", UltraVoicePlugin.StalkerVoiceEnabled),
                ("Stray", "Errante", UltraVoicePlugin.StrayVoiceEnabled),
                ("Streetcleaner", "Purificador", UltraVoicePlugin.StreetcleanerVoiceEnabled),*/
                ("Swordsmachine", "Espadachín", UltraVoicePlugin.SwordsmachineVoiceEnabled),
                /*("V1", "V1", UltraVoicePlugin.V1VoiceEnabled),
                ("V2", "V2", UltraVoicePlugin.V2VoiceEnabled),
                ("Virtue", "Virtud", UltraVoicePlugin.VirtueVoiceEnabled),
                ("Wicked", "Algo maligno", UltraVoicePlugin.WickedVoiceEnabled)*/
            };

            foreach (var (key, displayName, toggle) in volumeEnemies)
            {
                FloatSliderField slider = CreateSlider(enemyVolumes, $"volume_{key.ToLowerInvariant()}", displayName, 100f, 0f, 200f, 0);

                UltraVoicePlugin.EnemyVolumeFields[key] = slider;

                slider.hidden = !toggle.value;
                toggle.postValueChangeEvent += enabled => slider.hidden = !enabled;
            }

            UltraVoicePlugin.PowerAltVolumeField = UltraVoicePlugin.EnemyVolumeFields["PowerAlt"];
        }

        static ConfigPanel CreatePanel(ConfigPanel parent, string guid, string name)
        {
            return new ConfigPanel(parent, name, guid);
        }

        static BoolField CreateSetting(string guid, string name, bool defaultValue, ConfigPanel panel)
        {
            return new BoolField(panel, name, guid, defaultValue);
        }

        static BoolField CreateEnemyToggle(string guid, string name, bool defaultValue, ConfigPanel panel)
        {
            return new BoolField(panel, name, guid, defaultValue);
        }

        static FloatSliderField CreateSlider(ConfigPanel panel, string guid, string name, float defaultValue, float min, float max, int decimals)
        {
            return new FloatSliderField(panel, name, guid, new Tuple<float, float>(min, max), defaultValue, decimals);
        }

        static EnumField<T> CreateActorSetting<T>(string guid, string name, T defaultValue, ConfigPanel panel, params (T actor, string label)[] options) where T : struct, Enum
        {
            EnumField<T> field = new EnumField<T>(panel, name, guid, defaultValue);

            foreach (var (actor, label) in options)
                field.SetEnumDisplayName(actor, label);

            return field;
        }
    }
}
