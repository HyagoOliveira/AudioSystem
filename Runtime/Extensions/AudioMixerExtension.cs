using UnityEngine;
using UnityEngine.Audio;

namespace ActionCode.AudioSystem
{
    public static class AudioMixerExtension
    {
        public const float MAX_VOLUME_DB = 20F;
        public const float MIN_VOLUME_DB = -80F;
        public const float MIN_LINEAR_VALUE = 0F;
        public const float MAX_LINEAR_VALUE = 100F;
        public const float LINEAR_SCALE_FACTOR = 100F;

        /// <summary>
        /// Sets the volume of the given audio mixer parameter.
        /// </summary>
        /// <param name="mixer">The audio mixer.</param>
        /// <param name="name">The name of the exposed audio mixer parameter.</param>
        /// <param name="value">The volume level in linear scale (0F -> 100F).</param>
        public static void SetVolume(this AudioMixer mixer, string name, float value)
        {
            var clampedValue = Mathf.Clamp(value, MIN_LINEAR_VALUE, MAX_LINEAR_VALUE);
            mixer.SetFloat(name, LinearToDecibel(clampedValue));
        }

        /// <summary>
        /// Gets the mixer parameter volume in linear scale (0F -> 100F).
        /// </summary>
        /// <param name="mixer">The audio mixer.</param>
        /// <param name="name">The name of the exposed audio mixer parameter..</param>
        /// <returns>The linear volume in 0F -> 100F range.</returns>
        public static float GetVolume(this AudioMixer mixer, string name) => mixer.GetFloat(name, out float volume) ?
            DecibelToLinear(volume) :
            MIN_LINEAR_VALUE;

        private static float DecibelToLinear(float decibel) =>
            Mathf.Pow(10F, decibel / MAX_VOLUME_DB) * LINEAR_SCALE_FACTOR;

        private static float LinearToDecibel(float linear)
        {
            var normalized = linear / LINEAR_SCALE_FACTOR;
            var hasVolume = normalized > 0F;
            return hasVolume ?
                Mathf.Clamp(Mathf.Log10(normalized) * MAX_VOLUME_DB, MIN_VOLUME_DB, MAX_VOLUME_DB) :
                MIN_VOLUME_DB;
        }
    }
}