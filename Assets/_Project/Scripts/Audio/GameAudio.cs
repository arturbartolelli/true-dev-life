using System.Collections;
using System.Collections.Generic;
using TrueDevLife.Core;
using TrueDevLife.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrueDevLife.Audio
{
    public enum SoundCue { Navigate, Confirm, Back, Collect, Error, Portal, Stomp, Damage, Jump, Tick, Dialogue, Complete }

    /// <summary>Música em streaming, efeitos e ambiente, persistentes entre as cenas.</summary>
    public sealed class GameAudio : MonoBehaviour
    {
        static GameAudio instance;
        static readonly string[] Effects = {
            "switch_001", "confirmation_001", "back_001", "select_002", "error_006",
            "open_002", "bong_001", "error_004", "drop_003", "tick_001", "click_002", "confirmation_004"
        };
        readonly Dictionary<SoundCue, AudioClip> clips = new();
        AudioSource musicA, musicB, effects, ambience;
        bool useA = true;
        float blend = 1f;
        float nextDialogueBeep;
        float nextTick;
        string currentTrack;
        Coroutine fade;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => instance = null;

        public static GameAudio Ensure()
        {
            if (instance != null) return instance;
            return new GameObject("Game Audio").AddComponent<GameAudio>();
        }

        void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            DontDestroyOnLoad(gameObject);
            GameSettings.Initialize();
            musicA = Source(true); musicB = Source(true); effects = Source(false); ambience = Source(true);
            musicA.priority = musicB.priority = 64;
            ambience.clip = Resources.Load<AudioClip>("Audio/Ambience/ComputerHum");
            SceneManager.sceneLoaded += OnLoaded;
        }

        AudioSource Source(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false; source.loop = loop; source.spatialBlend = 0f;
            return source;
        }

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnLoaded;
            if (instance == this) instance = null;
        }

        public void RefreshScene() => OnLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);

        void OnLoaded(Scene scene, LoadSceneMode mode)
        {
            nextTick = 0f;
            SetMusic(TrackFor(scene.name));
            bool lab = scene.name == "Level1" || scene.name == "Story_Prologo";
            if (lab && ambience.clip != null) ambience.Play(); else ambience.Stop();
        }

        public static string TrackFor(string scene) => scene switch
        {
            "MainMenu" => "Truth",
            "Credits" => "Truth",
            "Level1" => "SpaceAdventure",
            "Level2" => "MechanicalComplex",
            "Level3" => "TheQuietSpy",
            "Level4" => "LastMission",
            "Level5" => "RushPoint",
            "FinalRun" => "Crisis",
            "EndingBad" => "JesterTheme",
            "EndingGood" => "IAmNotClumsy",
            _ => "UnknownPlanet"
        };

        public void SetMusic(string track)
        {
            if (track == currentTrack) return;
            var clip = Resources.Load<AudioClip>("Audio/Music/" + track);
            if (clip == null) { Debug.LogWarning("Áudio não encontrado: " + track); return; }
            currentTrack = track;
            if (fade != null) StopCoroutine(fade);
            useA = !useA;
            var incoming = useA ? musicA : musicB;
            incoming.Stop(); incoming.clip = clip; incoming.volume = 0f; incoming.Play();
            blend = 0f;
            fade = StartCoroutine(Crossfade());
        }

        IEnumerator Crossfade()
        {
            while (blend < 1f)
            {
                blend = Mathf.Min(1f, blend + Time.unscaledDeltaTime / .45f);
                yield return null;
            }
            var outgoing = useA ? musicB : musicA;
            outgoing.Stop(); outgoing.clip = null;
            fade = null;
        }

        void Update()
        {
            float duck = GameMenus.BlocksGameplay && SceneManager.GetActiveScene().name != "MainMenu" ? .45f : 1f;
            float volume = GameSettings.MusicVolume * duck;
            musicA.volume = volume * (useA ? blend : 1f - blend);
            musicB.volume = volume * (useA ? 1f - blend : blend);
            effects.volume = GameSettings.EffectsVolume;
            ambience.volume = GameSettings.EffectsVolume * .12f * duck;
            var timer = LevelTimer.Current;
            if (timer == null || !timer.IsRunning || Time.timeScale <= 0f || LevelFlow.IsTransitioning) return;
            if (GameSettings.FinalTicks && timer.TimeRemaining > 0f && timer.TimeRemaining <= 10f && Time.unscaledTime >= nextTick)
            {
                Play(SoundCue.Tick, .32f);
                nextTick = Time.unscaledTime + Mathf.Lerp(.18f, .75f, timer.TimeRemaining / 10f);
            }
        }

        public static void Play(SoundCue cue, float gain = 1f, float pitch = 1f)
        {
            if (instance == null) return;
            if (cue == SoundCue.Dialogue && !GameSettings.DialogueBeeps) return;
            if (cue == SoundCue.Tick && !GameSettings.FinalTicks) return;
            if (cue == SoundCue.Dialogue)
            {
                if (Time.unscaledTime < instance.nextDialogueBeep) return;
                instance.nextDialogueBeep = Time.unscaledTime + .065f;
            }
            if (!instance.clips.TryGetValue(cue, out var clip))
            {
                clip = Resources.Load<AudioClip>("Audio/Sfx/" + Effects[(int)cue]);
                instance.clips[cue] = clip;
            }
            if (clip == null) return;
            instance.effects.volume = GameSettings.EffectsVolume;
            instance.effects.pitch = pitch;
            instance.effects.PlayOneShot(clip, gain);
        }
    }
}
