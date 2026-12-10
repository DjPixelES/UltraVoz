using HarmonyLib;
using UnityEngine;
using UltraVoice.Utilities;

namespace UltraVoice.Characters
{
    public class MindflayerCharacter
    {

        public static AudioClip[] SpawnClips;
        public static AudioClip[] ChatterClips;
        public static AudioClip[] MeleeClips;
        public static AudioClip[] EnrageClips;
        public static AudioClip[] DeathClips;

        public static AudioClip[] SpawnClipsFem;
        public static AudioClip[] ChatterClipsFem;
        public static AudioClip[] MeleeClipsFem;
        public static AudioClip[] EnrageClipsFem;
        public static AudioClip[] DeathClipsFem;

        public static AudioClip[] SpawnClipsMasc;
        public static AudioClip[] ChatterClipsMasc;
        public static AudioClip[] MeleeClipsMasc;
        public static AudioClip[] EnrageClipsMasc;
        public static AudioClip[] DeathClipsMasc;

        public static readonly string[] SpawnSubs =
        {
            "Bleed for me.",
            "Witness my perfection!",
            "Behold, true elegance!",
            "Submit to your better!",
            "You're simply inferior!"
        };

        public static readonly string[] ChatterSubs =
        {
            "How unrefined!",
            "How barbaric!",
            "You disgust me.",
            "This is beneath me.",
            "So crude!"
        };

        public static readonly string[] MeleeSubs =
        {
            "Don't touch me!",
            "Do you mind!?",
            "Hands off!",
            "No touching, please!"
        };

        public static readonly string[] EnrageSubs =
        {
            "YOU'VE RUINED ME!",
            "YOU DARE MARE PERFECTION!?",
            "LOOK WHAT YOU'VE DONE TO ME!",
            "I WILL NOT BE VANDALIZED!"
        };

        //VERIFICADOR DE SEXO DEL MINDFLAYER
        public static bool IsMascMindflayer(Mindflayer mf)
        {
            var smr = mf.GetComponentInChildren<SkinnedMeshRenderer>();
            if (smr == null) return false;
            return smr.sharedMesh == mf.maleMesh;
        }

        //ASIGNADOR DE VOZ SEGÚN EL SEXO DEL MINDFLAYER ORIGINAL
        /* public static AudioClip[] UseMindflayerClips(Mindflayer mf, AudioClip[] femClips, AudioClip[] mascClips)
        {
            return IsMascMindflayer(mf) ? mascClips : femClips;
        } */

        //ASIGNADOR DE VOZ SEGÚN EL SEXO DEL MINDFLAYER NUEVO
        public static AudioClip[] UseMindflayerClips(Mindflayer mf, AudioClip[] mindflayerVAClips)
        {
            return mindflayerVAClips;
        }

        public static void LoadVoiceLines(BepInEx.Logging.ManualLogSource logger)
        {
            SpawnClips = UltraVoicePlugin.LoadClips("Mindflayer.MindflayerVA.mf_Spawn{0}.wav", 5);
            ChatterClips = UltraVoicePlugin.LoadClips("Mindflayer.MindflayerVA.mf_Chatter{0}.wav", 5);
            MeleeClips = UltraVoicePlugin.LoadClips("Mindflayer.MindflayerVA.mf_Melee{0}.wav", 4);
            EnrageClips = UltraVoicePlugin.LoadClips("Mindflayer.MindflayerVA.mf_Enrage{0}.wav", 4);
            DeathClips = UltraVoicePlugin.LoadClips("Mindflayer.MindflayerVA.mf_Death{0}.wav", 3);

            /* SpawnClipsFem = UltraVoicePlugin.LoadClips("Mindflayer.Fem.mf_Spawn{0}.wav", 5);
            ChatterClipsFem = UltraVoicePlugin.LoadClips("Mindflayer.Fem.mf_Chatter{0}.wav", 5);
            MeleeClipsFem = UltraVoicePlugin.LoadClips("Mindflayer.Fem.mf_Melee{0}.wav", 4);
            EnrageClipsFem = UltraVoicePlugin.LoadClips("Mindflayer.Fem.mf_Enrage{0}.wav", 4);
            DeathClipsFem = UltraVoicePlugin.LoadClips("Mindflayer.Fem.mf_Death{0}.wav", 3);

            SpawnClipsMasc = UltraVoicePlugin.LoadClips("Mindflayer.Masc.mf_Spawn{0}.wav", 5);
            ChatterClipsMasc = UltraVoicePlugin.LoadClips("Mindflayer.Masc.mf_Chatter{0}.wav", 4);
            MeleeClipsMasc = UltraVoicePlugin.LoadClips("Mindflayer.Masc.mf_Melee{0}.wav", 3);
            EnrageClipsMasc = UltraVoicePlugin.LoadClips("Mindflayer.Masc.mf_Enrage{0}.wav", 4);
            DeathClipsMasc = UltraVoicePlugin.LoadClips("Mindflayer.Masc.mf_Death{0}.wav", 3); */

            logger.LogInfo("Mindflayer voice lines loaded successfully!");
        }
    }

#region PROCEDIMIENTOS SI ES QUE HAY SOLO UN ACTOR (DEJAR COMENTADO SI NO ES EL CASO)
    [HarmonyPatch(typeof(Mindflayer), "Start")]
    class MindflayerSpawnPatch
    {
        static void Postfix(Mindflayer __instance)
        {
            if (!UltraVoicePlugin.MindflayerVoiceEnabled.value) return;

            if (__instance.dying) return;

            VoiceManager.enemySpawnTimes[__instance] = Time.time;

            VoiceManager.PlayRandomVoice(__instance, "Mindflayer",
                MindflayerCharacter.UseMindflayerClips(__instance, MindflayerCharacter.SpawnClips),
                MindflayerCharacter.SpawnSubs,
                false,
                randomPitch: true
            );
        }
    }

    [HarmonyPatch(typeof(Mindflayer), "Update")]
    class MindflayerChatterPatch
    {
        static void Postfix(Mindflayer __instance)
        {
            if (!UltraVoicePlugin.MindflayerVoiceEnabled.value) return;

            if (ULTRAKILL.Cheats.BlindEnemies.Blind)
                return;

            if (__instance == null || __instance.dying)
                return;

            if (!VoiceManager.CheckCooldown(__instance, 8f))
                return;

            if (VoiceManager.TooSoonAfterSpawn(__instance, 3f))
                return;

            if (Random.Range(0f, 1f) >= 0.75f)
                return;

            VoiceManager.PlayRandomVoice(__instance, "Mindflayer",
                MindflayerCharacter.UseMindflayerClips(__instance, MindflayerCharacter.ChatterClips),
                MindflayerCharacter.ChatterSubs,
                randomPitch: true
            );
        }
    }

    [HarmonyPatch(typeof(Mindflayer), "MeleeAttack")]
    class MindflayerMeleePatch
    {
        static void Postfix(Mindflayer __instance)
        {
            if (!UltraVoicePlugin.MindflayerVoiceEnabled.value) return;

            if (__instance.dying) return;

            if (!VoiceManager.CheckCooldown(__instance, 2f))
                return;

            VoiceManager.PlayRandomVoiceDelayed(0.5f, __instance, "Mindflayer",
                MindflayerCharacter.UseMindflayerClips(__instance, MindflayerCharacter.MeleeClips),
                MindflayerCharacter.MeleeSubs,
                randomPitch: true
            );
        }
    }

    [HarmonyPatch(typeof(Mindflayer), "Enrage")]
    class MindflayerEnragePatch
    {
        static void Postfix(Mindflayer __instance)
        {
            if (!UltraVoicePlugin.MindflayerVoiceEnabled.value) return;

            if (__instance.dying) return;

            VoiceManager.PlayRandomVoice(__instance, "Mindflayer",
                MindflayerCharacter.UseMindflayerClips(__instance, MindflayerCharacter.EnrageClips),
                MindflayerCharacter.EnrageSubs,
                interrupt: true,
                randomPitch: true
            );
        }
    }

    [HarmonyPatch(typeof(Mindflayer), "Death")]
    class MindflayerDeathPatch
    {
        static void Postfix(Mindflayer __instance)
        {
            VoiceManager.PlayRandomVoice(__instance, "Mindflayer",
                MindflayerCharacter.UseMindflayerClips(__instance, MindflayerCharacter.DeathClips),
                null,
                interrupt: true,
                randomPitch: true
            );
        }
    }
#endregion

#region PROCEDIMIENTOS SI ES QUE HAY UN ACTOR FEMENINO Y UNO MASCULINO (DEJAR COMENTADO SI NO ES EL CASO)
/*
    [HarmonyPatch(typeof(Mindflayer), "Start")]
    class MindflayerSpawnPatch
    {
        static void Postfix(Mindflayer __instance)
        {
            if (!UltraVoicePlugin.MindflayerVoiceEnabled.value) return;

            if (__instance.dying) return;

            VoiceManager.enemySpawnTimes[__instance] = Time.time;

            VoiceManager.PlayRandomVoice(__instance, "Mindflayer",
                MindflayerCharacter.UseMindflayerClips(__instance, MindflayerCharacter.SpawnClipsFem, MindflayerCharacter.SpawnClipsMasc),
                MindflayerCharacter.SpawnSubs,
                false,
                randomPitch: true
            );
        }
    }

    [HarmonyPatch(typeof(Mindflayer), "Update")]
    class MindflayerChatterPatch
    {
        static void Postfix(Mindflayer __instance)
        {
            if (!UltraVoicePlugin.MindflayerVoiceEnabled.value) return;

            if (ULTRAKILL.Cheats.BlindEnemies.Blind)
                return;

            if (__instance == null || __instance.dying)
                return;

            if (!VoiceManager.CheckCooldown(__instance, 8f))
                return;

            if (VoiceManager.TooSoonAfterSpawn(__instance, 3f))
                return;

            if (Random.Range(0f, 1f) >= 0.75f)
                return;

            VoiceManager.PlayRandomVoice(__instance, "Mindflayer",
                MindflayerCharacter.UseMindflayerClips(__instance, MindflayerCharacter.ChatterClipsFem, MindflayerCharacter.ChatterClipsMasc),
                MindflayerCharacter.ChatterSubs,
                randomPitch: true
            );
        }
    }

    [HarmonyPatch(typeof(Mindflayer), "MeleeAttack")]
    class MindflayerMeleePatch
    {
        static void Postfix(Mindflayer __instance)
        {
            if (!UltraVoicePlugin.MindflayerVoiceEnabled.value) return;

            if (__instance.dying) return;

            if (!VoiceManager.CheckCooldown(__instance, 2f))
                return;

            VoiceManager.PlayRandomVoiceDelayed(0.5f, __instance, "Mindflayer",
                MindflayerCharacter.UseMindflayerClips(__instance, MindflayerCharacter.MeleeClipsFem, MindflayerCharacter.MeleeClipsMasc),
                MindflayerCharacter.MeleeSubs,
                randomPitch: true
            );
        }
    }

    [HarmonyPatch(typeof(Mindflayer), "Enrage")]
    class MindflayerEnragePatch
    {
        static void Postfix(Mindflayer __instance)
        {
            if (!UltraVoicePlugin.MindflayerVoiceEnabled.value) return;

            if (__instance.dying) return;

            VoiceManager.PlayRandomVoice(__instance, "Mindflayer",
                MindflayerCharacter.UseMindflayerClips(__instance, MindflayerCharacter.EnrageClipsFem, MindflayerCharacter.EnrageClipsMasc),
                MindflayerCharacter.EnrageSubs,
                interrupt: true,
                randomPitch: true
            );
        }
    }

    [HarmonyPatch(typeof(Mindflayer), "Death")]
    class MindflayerDeathPatch
    {
        static void Postfix(Mindflayer __instance)
        {
            VoiceManager.PlayRandomVoice(__instance, "Mindflayer",
                MindflayerCharacter.UseMindflayerClips(__instance, MindflayerCharacter.DeathClipsFem, MindflayerCharacter.DeathClipsMasc),
                null,
                interrupt: true,
                randomPitch: true
            );
        }
    }
*/
#endregion
}
