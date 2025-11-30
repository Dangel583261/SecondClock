import math
import wave
import struct

# Parameters for the "ding"
sample_rate = 44100        # Hz
duration = 0.4             # seconds
base_freq = 1500.0         # main tone frequency in Hz
harmonic_freq = 3000.0     # subtle higher harmonic
volume = 0.35              # 0.0 - 1.0
output_file = "sound.wav"

num_samples = int(sample_rate * duration)

with wave.open(output_file, "w") as wf:
    wf.setnchannels(1)          # mono
    wf.setsampwidth(2)          # 16-bit
    wf.setframerate(sample_rate)

    for n in range(num_samples):
        t = n / sample_rate
        frac = n / num_samples

        # Exponential decay envelope so it sounds like a chime
        envelope = math.exp(-3.0 * frac)

        # Base sine + a softer harmonic
        s1 = math.sin(2.0 * math.pi * base_freq * t)
        s2 = 0.4 * math.sin(2.0 * math.pi * harmonic_freq * t)

        sample_val = volume * envelope * (s1 + s2)

        # Clamp and convert to 16-bit PCM
        sample_val = max(-1.0, min(1.0, sample_val))
        sample_int = int(sample_val * 32767)
        wf.writeframes(struct.pack("<h", sample_int))

print("Wrote", output_file)
