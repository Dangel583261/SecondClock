using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using SecondClock.Core.Models;
using System.Reflection;
using System.Diagnostics;

namespace SecondClock.Audio;

public class AudioEngine : IDisposable
{
    private readonly WaveOutEvent _outputDevice;
    private readonly CachedSound _cachedSound;
    private AudioSettings _settings = new();

    public AudioEngine()
    {
        _outputDevice = new WaveOutEvent();
        try
        {
            _cachedSound = new CachedSound("SecondClock.Audio.sound.wav");
        }
        catch
        {
            _cachedSound = new CachedSound("sound.wav");
        }
    }

    public void SetSettings(AudioSettings settings)
    {
        _settings = settings;
    }

    public void PlayCue(double pitchFactor, double volumeOverride = 1.0)
    {
        if (_settings.IsMuted)
            return;

        double effectiveVolume = _settings.MasterVolume * volumeOverride;

        Task.Run(() =>
        {
            try
            {
                using var outputDevice = new WaveOutEvent();
                var sampleProvider = new CachedSoundSampleProvider(_cachedSound);
                
                var pitchedProvider = new PitchShiftingSampleProvider(sampleProvider, (float)pitchFactor);
                
                var volumeProvider = new VolumeSampleProvider(pitchedProvider)
                {
                    Volume = (float)effectiveVolume
                };

                outputDevice.Init(volumeProvider);
                outputDevice.Play();

                while (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    Thread.Sleep(10);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Audio playback failed: {ex}");
                System.Console.WriteLine($"Audio playback failed: {ex}");
            }
        });
    }

    public bool IsAudioLoaded()
    {
        return _cachedSound.AudioData.Length > 0;
    }

    public string GetAudioInfo()
    {
        return $"Audio loaded: {_cachedSound.AudioData.Length} samples, {_cachedSound.WaveFormat.SampleRate}Hz, {_cachedSound.WaveFormat.Channels} channels";
    }

    public void Dispose()
    {
        _outputDevice?.Dispose();
    }

    private class CachedSound
    {
        public float[] AudioData { get; private set; }
        public WaveFormat WaveFormat { get; private set; }

        public CachedSound(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            Stream? stream = assembly.GetManifestResourceStream(resourceName);
            
            // Try alternate resource names if first fails
            if (stream == null)
            {
                var resourceNames = assembly.GetManifestResourceNames();
                var soundResource = resourceNames.FirstOrDefault(r => r.EndsWith("sound.wav"));
                if (soundResource != null)
                {
                    stream = assembly.GetManifestResourceStream(soundResource);
                }
            }

            if (stream == null)
            {
                AudioData = Array.Empty<float>();
                WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(44100, 1);
                return;
            }

            using (stream)
            using (var audioFileReader = new WaveFileReader(stream))
            {
                var sampleProvider = audioFileReader.ToSampleProvider();
                
                // Ensure we have IEEE float format
                WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(
                    sampleProvider.WaveFormat.SampleRate, 
                    sampleProvider.WaveFormat.Channels);

                var samples = new List<float>();
                var buffer = new float[sampleProvider.WaveFormat.SampleRate];
                int samplesRead;
                while ((samplesRead = sampleProvider.Read(buffer, 0, buffer.Length)) > 0)
                {
                    samples.AddRange(buffer.Take(samplesRead));
                }

                AudioData = samples.ToArray();
            }
        }
    }

    private class CachedSoundSampleProvider : ISampleProvider
    {
        private readonly CachedSound _cachedSound;
        private long _position;

        public CachedSoundSampleProvider(CachedSound cachedSound)
        {
            _cachedSound = cachedSound;
        }

        public WaveFormat WaveFormat => _cachedSound.WaveFormat;

        public int Read(float[] buffer, int offset, int count)
        {
            var availableSamples = _cachedSound.AudioData.Length - _position;
            var samplesToCopy = Math.Min(availableSamples, count);

            Array.Copy(_cachedSound.AudioData, _position, buffer, offset, samplesToCopy);
            _position += samplesToCopy;

            return (int)samplesToCopy;
        }
    }

    private class PitchShiftingSampleProvider : ISampleProvider
    {
        private readonly ISampleProvider _source;
        private readonly float _pitchFactor;
        private double _position;

        public PitchShiftingSampleProvider(ISampleProvider source, float pitchFactor)
        {
            _source = source;
            _pitchFactor = pitchFactor;
        }

        public WaveFormat WaveFormat => _source.WaveFormat;

        public int Read(float[] buffer, int offset, int count)
        {
            var sourceBuffer = new float[count];
            int samplesRead = _source.Read(sourceBuffer, 0, count);

            for (int i = 0; i < count; i++)
            {
                int sourceIndex = (int)_position;
                if (sourceIndex < samplesRead)
                {
                    buffer[offset + i] = sourceBuffer[sourceIndex];
                }
                else
                {
                    buffer[offset + i] = 0;
                }
                _position += _pitchFactor;
            }

            return (int)(_position < samplesRead ? count : samplesRead / _pitchFactor);
        }
    }
}
