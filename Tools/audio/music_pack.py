"""Cuts, levels and writes the game's music (IR.16c). Deterministic: the same sources and tracks file give the same bytes.

Reads Tools/audio/music_tracks.json (the loop points are data), takes each 90 s original (stereo, from the Stable Audio
Free plan, licence in docs/licencas.md) outside the repository, mixes it to mono (the kit imports music as mono Vorbis),
cuts the loop, fuses the seam, sets the loudness and writes a 16-bit mono WAV that Unity encodes to Vorbis on import.
The original's C2PA block is not read or copied: only the audio samples are, and the new file is a new WAV (editing and
converting are not a removal of the credential, per Stability's support reply of 2026-12-15; nothing here looks for it).

Usage: py -3.13 -I Tools/audio/music_pack.py Assets/IdleRecycling/Audio
"""
import json
import os
import sys

import numpy as np
from scipy.io import wavfile

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import loudness  # noqa: E402


def cut_loop(mono, rate, start_s, end_s, fuse_ms):
    """The loop [start, end) with its first fuse samples replaced by the original's continuation past the end blended
    into the start, so the wrap from the last sample to the first is the original's own continuity."""
    a, b = int(round(start_s * rate)), int(round(end_s * rate))
    fuse = int(round(fuse_ms / 1000 * rate))
    loop = mono[a:b].copy()
    t = np.linspace(0.0, np.pi / 2, fuse, endpoint=False)
    loop[:fuse] = mono[a:a + fuse] * np.sin(t) + mono[b:b + fuse] * np.cos(t)
    return loop


def main(out_dir):
    with open(os.path.join(HERE, "music_tracks.json"), encoding="utf-8") as f:
        spec = json.load(f)
    os.makedirs(out_dir, exist_ok=True)
    for track in spec["tracks"]:
        rate, data = loudness.read_wav(os.path.join(spec["source_dir"], track["source"]))
        mono = data.mean(axis=1)
        loop = cut_loop(mono, rate, track["start"], track["end"], spec["fuse_ms"])
        lufs = loudness.integrated_lufs(loop[:, None], rate)
        gain_db = min(spec["target_lufs"] - lufs, spec["peak_ceiling_db"] - loudness.peak_db(loop))
        out = loop * 10 ** (gain_db / 20)
        pcm = np.clip(np.round(out * 32767), -32768, 32767).astype(np.int16)
        wavfile.write(os.path.join(out_dir, track["name"] + ".wav"), rate, pcm)
        print(f"{track['name']}: {len(pcm) / rate:.3f} s, {lufs:.1f} -> {loudness.integrated_lufs(out[:, None], rate):.1f} LUFS "
              f"(gain {gain_db:+.1f} dB), peak {loudness.peak_db(out):.1f} dBFS")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "Assets/IdleRecycling/Audio")
