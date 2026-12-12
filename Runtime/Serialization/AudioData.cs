using System;
using UnityEngine;
using UnityEngine.Audio;

namespace ActionCode.AudioSystem
{
    /// <summary>
    /// Data class for Audio.
    /// </summary>
    [Serializable]
    public sealed class AudioData
    {
        [Range(MIN_VOLUME, MAX_VOLUME)] public uint BackgroundVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public uint SoundEffectsVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public uint AmbientEffectsVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public uint VoiceEffectsVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public uint FootstepVolume;
        [Range(MIN_VOLUME, MAX_VOLUME)] public uint GamepadVolume;

        public const uint MIN_VOLUME = (uint)AudioMixerExtension.MIN_LINEAR_VALUE;
        public const uint MAX_VOLUME = (uint)AudioMixerExtension.MAX_LINEAR_VALUE;

        public AudioData(uint volume = MAX_VOLUME) :
            this(volume, volume, volume, volume, volume, volume)
        { }

        public AudioData(
            uint backgroundVolume,
            uint soundEffectsVolume,
            uint ambientEffectsVolume,
            uint voiceEffectsVolume,
            uint footstepVolume,
            uint gamepadVolume
        )
        {
            BackgroundVolume = backgroundVolume;
            SoundEffectsVolume = soundEffectsVolume;
            AmbientEffectsVolume = ambientEffectsVolume;
            VoiceEffectsVolume = voiceEffectsVolume;
            FootstepVolume = footstepVolume;
            GamepadVolume = gamepadVolume;
        }

        public void Validate()
        {
            BackgroundVolume = Math.Clamp(BackgroundVolume, MIN_VOLUME, MAX_VOLUME);
            SoundEffectsVolume = Math.Clamp(SoundEffectsVolume, MIN_VOLUME, MAX_VOLUME);
            AmbientEffectsVolume = Math.Clamp(AmbientEffectsVolume, MIN_VOLUME, MAX_VOLUME);
            VoiceEffectsVolume = Math.Clamp(VoiceEffectsVolume, MIN_VOLUME, MAX_VOLUME);
            FootstepVolume = Math.Clamp(FootstepVolume, MIN_VOLUME, MAX_VOLUME);
            GamepadVolume = Math.Clamp(GamepadVolume, MIN_VOLUME, MAX_VOLUME);
        }

        public void Load(ref AudioMixer mixer)
        {
            mixer.SetVolume(nameof(BackgroundVolume), BackgroundVolume);
            mixer.SetVolume(nameof(SoundEffectsVolume), SoundEffectsVolume);
            mixer.SetVolume(nameof(AmbientEffectsVolume), AmbientEffectsVolume);
            mixer.SetVolume(nameof(VoiceEffectsVolume), VoiceEffectsVolume);
            mixer.SetVolume(nameof(FootstepVolume), FootstepVolume);
            mixer.SetVolume(nameof(GamepadVolume), GamepadVolume);
        }
    }
}