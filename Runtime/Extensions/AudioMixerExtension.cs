using UnityEngine;
using UnityEngine.Audio;

namespace ActionCode.AudioSystem
{
    public static class AudioMixerExtension
    {
        private const float MAX_DB_VOLUME = 20F;
        private const float MIN_DB_VOLUME = -80F;
        private const float MIN_LINEAR_VALUE = 0F;
        private const float MAX_LINEAR_VALUE = 1F;

        /// <summary>
        /// Sets the volume of the given audio mixer parameter converting the linear value (0F -> 1F) to decibels.
        /// </summary>
        /// <param name="mixer">The audio mixer.</param>
        /// <param name="name">The name of the exposed audio mixer parameter.</param>
        /// <param name="linearValue">The volume in linear scale (0F -> 1F).</param>
        public static void SetVolume(this AudioMixer mixer, string name, float linearValue)
        {
            linearValue = Mathf.Clamp(linearValue, MIN_LINEAR_VALUE, MAX_LINEAR_VALUE);
            mixer.SetFloat(name, LinearToDecibel(linearValue));
        }

        /// <summary>
        /// Gets the mixer parameter volume in linear scale (0F -> 1F).
        /// </summary>
        /// <param name="mixer">The audio mixer.</param>
        /// <param name="name">The name of the exposed audio mixer parameter..</param>
        /// <returns>The linear volume in 0F -> 1F range.</returns>
        public static float GetVolume(this AudioMixer mixer, string name) => mixer.GetFloat(name, out float volume) ?
            DecibelToLinear(volume) :
            MIN_LINEAR_VALUE;

        private static float DecibelToLinear(float decibel)
        {
            if (decibel <= MIN_DB_VOLUME) return MIN_LINEAR_VALUE;
            var linearValue = Mathf.Pow(10F, decibel / MAX_DB_VOLUME);
            return Mathf.Clamp(linearValue, MIN_LINEAR_VALUE, MAX_LINEAR_VALUE);
        }

        private static float LinearToDecibel(float linearValue)
        {
            var hasNoVolume = linearValue <= MIN_LINEAR_VALUE;
            if (hasNoVolume) return MIN_DB_VOLUME;

            var decibels = Mathf.Log10(linearValue) * MAX_DB_VOLUME;
            return Mathf.Clamp(decibels, MIN_DB_VOLUME, MAX_DB_VOLUME);
        }
    }
}