"""Cuts, levels and writes the ten Kenney effects the game uses (IR.16d, D32/D33). Deterministic: the same sources and
effects file give the same bytes.

Reads Tools/audio/effects_kenney.json (what plays what, and each effect's level, are data), takes each CC0 .ogg from Kenney's
Impact Sounds, Interface Sounds or Casino Audio (outside the repository; licences in docs/licencas.md), mixes it to mono, cuts the
silence at the start and the tail below the end threshold (and at most max_ms), fades the end by a few ms (no click), sets the level
so its RMS matches the effect it replaces (target_rms_db: the old synthesized effect after Unity's peak normalization, which was
how it played) and writes a 16-bit mono 44.1 kHz WAV that Unity encodes to Vorbis on import. A short soft limiter lets the level
reach up to soft_limit_extra_db over the ceiling; what is still short of the target is printed.

Needs soundfile (Ogg Vorbis reader): the build-time venv at C:/temp/idlerecycling/ir16d/venv has soundfile 0.13.1 (pip install
soundfile==0.13.1 numpy scipy). Usage: <venv>/Scripts/python Tools/audio/effects_pack.py Assets/IdleRecycling/Audio
"""
import json
import os
import sys

import numpy as np
import soundfile as sf
from scipy.io import wavfile

HERE = os.path.dirname(os.path.abspath(__file__))
RATE = 44100


def db(x):
    return 20 * np.log10(max(x, 1e-9))


def rms_db(x):
    return db(float(np.sqrt(np.mean(x ** 2))))


def cut(mono, spec, rate):
    peak = np.abs(mono).max()
    active = np.where(np.abs(mono) > peak * 10 ** (spec["start_threshold_db"] / 20))[0]
    start = max(int(active[0]) - int(spec["preroll_ms"] / 1000 * rate), 0)
    tail = np.where(np.abs(mono) > peak * 10 ** (spec["end_threshold_db"] / 20))[0]
    end = int(tail[-1]) + 1
    return start, end


def soft_limit(x, knee):
    """Above the knee the peaks bend toward 1.0 (tanh); below it the signal is untouched."""
    a = np.abs(x)
    over = a > knee
    y = x.copy()
    y[over] = np.sign(x[over]) * (knee + (1 - knee) * np.tanh((a[over] - knee) / (1 - knee)))
    return y


def main(out_dir):
    with open(os.path.join(HERE, "effects_kenney.json"), encoding="utf-8") as f:
        spec = json.load(f)
    os.makedirs(out_dir, exist_ok=True)
    ceiling = 10 ** (spec["peak_ceiling_db"] / 20)
    for fx in spec["effects"]:
        data, rate = sf.read(os.path.join(spec["source_dir"], fx["pack"], "Audio", fx["file"] + ".ogg"))
        if rate != RATE:
            raise SystemExit(f"{fx['file']}: {rate} Hz, expected {RATE}")
        mono = data.mean(axis=1) if data.ndim > 1 else data
        start, end = cut(mono, spec, rate)
        if "max_ms" in fx:
            end = min(end, start + int(fx["max_ms"] / 1000 * rate))
        clip = mono[start:end].copy()
        fade = int(spec["fade_ms"] / 1000 * rate)
        clip[-fade:] *= np.linspace(1.0, 0.0, fade)
        # Gain for the target RMS, at most so the peak reaches ceiling + soft_limit_extra_db before the limiter.
        want = fx["target_rms_db"] - rms_db(clip)
        room = db(ceiling) + spec["soft_limit_extra_db"] - db(np.abs(clip).max())
        gain = min(want, room)
        out = clip * 10 ** (gain / 20)
        if np.abs(out).max() > ceiling:
            out = soft_limit(out, ceiling * 0.7)
        out = np.clip(out, -ceiling, ceiling)
        pcm = np.round(out * 32767).astype(np.int16)
        wavfile.write(os.path.join(out_dir, fx["name"] + ".wav"), RATE, pcm)
        short = fx["target_rms_db"] - rms_db(out)
        volume = min(1.0, fx["old_volume"] * 10 ** (max(short, 0.0) / 20))
        print(f"{fx['name']}: {len(pcm) / rate:.3f} s (source {fx['file']}, cut {start / rate * 1000:.1f}-{end / rate * 1000:.1f} ms), "
              f"gain {gain:+.1f} dB (wanted {want:+.1f}), RMS {rms_db(out):.1f} dBFS vs target {fx['target_rms_db']:.1f}, peak {db(np.abs(out).max()):.1f} dBFS, "
              f"volume {fx['old_volume']} -> {volume:.2f}")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "Assets/IdleRecycling/Audio")
