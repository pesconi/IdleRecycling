"""ITU-R BS.1770-4 integrated loudness (LUFS) and sample peak of a WAV, numpy/scipy only (no outside tool).

Used by music_pack.py and to compare a music clip with the game's effects. Mono or stereo; stereo channels are
summed with equal weights as the standard says.  Usage: py -3.13 -I Tools/audio/loudness.py file.wav [...]
"""
import sys
import numpy as np
from scipy.io import wavfile
from scipy.signal import lfilter


def _to_float(data):
    if data.dtype == np.int16:
        return data.astype(np.float64) / 32768.0
    if data.dtype == np.int32:
        return data.astype(np.float64) / 2147483648.0
    if data.dtype == np.uint8:
        return (data.astype(np.float64) - 128.0) / 128.0
    return data.astype(np.float64)


def read_wav(path):
    rate, data = wavfile.read(path)
    data = _to_float(data)
    if data.ndim == 1:
        data = data[:, None]
    return rate, data


def _k_weight(x, rate):
    # Stage 1 high shelf and stage 2 high pass, coefficients from the standard's formulas for any sample rate.
    f0, q, gain = 1681.974450955533, 0.7071752369554196, 3.999843853973347
    k = np.tan(np.pi * f0 / rate)
    vh = 10 ** (gain / 20)
    vb = vh ** 0.4996667741545416
    a0 = 1 + k / q + k * k
    b1 = [(vh + vb * k / q + k * k) / a0, 2 * (k * k - vh) / a0, (vh - vb * k / q + k * k) / a0]
    a1 = [1, 2 * (k * k - 1) / a0, (1 - k / q + k * k) / a0]
    f0, q = 38.13547087602444, 0.5003270373238773
    k = np.tan(np.pi * f0 / rate)
    a2 = [1, 2 * (k * k - 1) / (1 + k / q + k * k), (1 - k / q + k * k) / (1 + k / q + k * k)]
    return lfilter([1, -2, 1], a2, lfilter(b1, a1, x, axis=0), axis=0)


def integrated_lufs(data, rate):
    y = _k_weight(data, rate)
    block, step = int(0.4 * rate), int(0.1 * rate)
    if len(y) < block:
        return -70.0
    power = np.array([np.sum(np.mean(y[i:i + block] ** 2, axis=0)) for i in range(0, len(y) - block + 1, step)])
    loud = -0.691 + 10 * np.log10(np.maximum(power, 1e-12))
    kept = power[loud > -70.0]
    if len(kept) == 0:
        return -70.0
    rel = -0.691 + 10 * np.log10(np.mean(kept)) - 10.0
    kept = power[loud > rel]
    return float(-0.691 + 10 * np.log10(np.mean(kept))) if len(kept) else -70.0


def peak_db(data):
    return float(20 * np.log10(max(np.max(np.abs(data)), 1e-9)))


if __name__ == "__main__":
    for path in sys.argv[1:]:
        r, d = read_wav(path)
        print(f"{path}: {len(d) / r:.2f} s  {integrated_lufs(d, r):.1f} LUFS  peak {peak_db(d):.1f} dBFS  ch {d.shape[1]}")
