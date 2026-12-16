using System;
using UnityEngine;
using UnityEngine.Audio;

namespace ActionCode.AudioSystem
{
    /// <summary>
    /// Data class for Audio. The volumes are in percentage (0 -> 100) and are converted to linear values (0F -> 1F) when applied to the AudioMixer.
    /// </summary>
    [Serializable]
    public sealed class AudioData
    {
        [Range(MIN_VOLUME, MAX_VOLUME)] public ushort MasterVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public ushort BackgroundVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public ushort SoundEffectsVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public ushort AmbientEffectsVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public ushort VoiceEffectsVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public ushort FootstepVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public ushort GamepadVolume;

        private const ushort MIN_VOLUME = 0;
        private const ushort MAX_VOLUME = 100;

        public AudioData(ushort volume = MAX_VOLUME) :
            this(volume, volume, volume, volume, volume, volume, volume)
        { }

        public AudioData(
            ushort masterVolume,
            ushort backgroundVolume,
            ushort soundEffectsVolume,
            ushort ambientEffectsVolume,
            ushort voiceEffectsVolume,
            ushort footstepVolume,
            ushort gamepadVolume
        )
        {
            MasterVolume = masterVolume;
            BackgroundVolume = backgroundVolume;
            SoundEffectsVolume = soundEffectsVolume;
            AmbientEffectsVolume = ambientEffectsVolume;
            VoiceEffectsVolume = voiceEffectsVolume;
            FootstepVolume = footstepVolume;
            GamepadVolume = gamepadVolume;
        }

        public void Validate()
        {
            Validate(ref MasterVolume);
            Validate(ref BackgroundVolume);
            Validate(ref SoundEffectsVolume);
            Validate(ref AmbientEffectsVolume);
            Validate(ref VoiceEffectsVolume);
            Validate(ref FootstepVolume);
            Validate(ref GamepadVolume);
        }

        public void UpdateMixer(ref AudioMixer mixer)
        {
            mixer.SetVolume(nameof(MasterVolume), GetLinearVolume(MasterVolume));
            mixer.SetVolume(nameof(BackgroundVolume), GetLinearVolume(BackgroundVolume));
            mixer.SetVolume(nameof(SoundEffectsVolume), GetLinearVolume(SoundEffectsVolume));
            mixer.SetVolume(nameof(AmbientEffectsVolume), GetLinearVolume(AmbientEffectsVolume));
            mixer.SetVolume(nameof(VoiceEffectsVolume), GetLinearVolume(VoiceEffectsVolume));
            mixer.SetVolume(nameof(FootstepVolume), GetLinearVolume(FootstepVolume));
            mixer.SetVolume(nameof(GamepadVolume), GetLinearVolume(GamepadVolume));
        }

        public void LoadFromMixer(AudioMixer mixer)
        {
            MasterVolume = GetPercentageVolume(mixer.GetVolume(nameof(MasterVolume)));
            BackgroundVolume = GetPercentageVolume(mixer.GetVolume(nameof(BackgroundVolume)));
            SoundEffectsVolume = GetPercentageVolume(mixer.GetVolume(nameof(SoundEffectsVolume)));
            AmbientEffectsVolume = GetPercentageVolume(mixer.GetVolume(nameof(AmbientEffectsVolume)));
            VoiceEffectsVolume = GetPercentageVolume(mixer.GetVolume(nameof(VoiceEffectsVolume)));
            FootstepVolume = GetPercentageVolume(mixer.GetVolume(nameof(FootstepVolume)));
            GamepadVolume = GetPercentageVolume(mixer.GetVolume(nameof(GamepadVolume)));
        }

        public static float GetLinearVolume(float percentage) => Mathf.Clamp01(percentage * 0.01F);
        private static void Validate(ref ushort volume) => volume = Math.Clamp(volume, MIN_VOLUME, MAX_VOLUME);
        public static ushort GetPercentageVolume(float linear) => Math.Clamp((ushort)(linear * 100F), MIN_VOLUME, MAX_VOLUME);
    }
}