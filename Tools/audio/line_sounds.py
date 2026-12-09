"""The game's sounds (IR.4; the tantrum's three in IR.4c; the beach's in IR.5b; the scrapyard's in IR.5c; the dig-outs and the reward in IR.7), by synthesis on the kit's blocks (studiokit Tools~/audio/synth.py): math only, fixed seeds,
the same bytes every run. Tone of the art sheet (D1): a workshop groove on the dump, lighter in the park, no bells and no
xylophone (13+). Written into Assets/IdleRecycling/Audio (registered in docs/licencas.md).

    py -3.13 -I Tools/audio/line_sounds.py Assets/IdleRecycling/Audio

The studiokit folder sits beside this repository (or STUDIOKIT_AUDIO names its Tools~/audio folder).
"""
import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
KIT_AUDIO = os.environ.get("STUDIOKIT_AUDIO") or os.path.normpath(
    os.path.join(HERE, "..", "..", "..", "studiokit", "com.jungledegree.studiokit", "Tools~", "audio"))
sys.path.insert(0, KIT_AUDIO)
import synth  # noqa: E402
from synth import (SR, TAU, bandpass, clank, driven_kick, env_ad, env_adsr, growl_bass, hiss, lowpass, midi, noise, normalize, place,  # noqa: E402
                   saw, square, stab, swept_lowpass, sweep_phase, t_axis, tick)


def bale_thump(seed=11, seconds=0.16):
    """A bale landing on the pile: a short low thud of packed paper."""
    body = np.sin(synth.sweep_phase(150.0, 62.0, seconds, 2.0)) * env_ad(seconds, 0.001, 30.0)
    dust = lowpass(noise(seconds, seed), 900.0) * env_ad(seconds, 0.001, 45.0)
    return body * 0.9 + dust * 0.6


def sold():
    """A bale sold: the thud and two bright square pings going up a fourth (cash, without a bell)."""
    out = np.zeros(int(0.26 * SR))
    place(out, bale_thump(), 0.0, 0.7)
    for i, note in enumerate((84, 89)):
        ping = lowpass(square(TAU * midi(note) * t_axis(0.08), 5), 5600.0) * env_ad(0.08, 0.001, 40.0)
        place(out, ping, 0.03 + i * 0.06, 0.55)
    place(out, tick(701, 2500.0, 7000.0), 0.03, 0.4)
    return out


def click():
    """A button: a tick and a short falling sine."""
    out = np.zeros(int(0.08 * SR))
    place(out, tick(733, 1700.0, 5600.0), 0.0, 1.0)
    place(out, np.sin(sweep_phase(720.0, 430.0, 0.05, 2.0)) * env_ad(0.05, 0.0008, 66.0), 0.0, 0.7)
    return out


def buy():
    """An upgrade bought: a wrench ratchet of three rising clanks and a short square blip."""
    out = np.zeros(int(0.32 * SR))
    for i, f in enumerate((420.0, 520.0, 650.0)):
        place(out, clank(f, 0.09, 610 + i, 52.0, 0.6), i * 0.055, 0.55)
    blip = lowpass(square(sweep_phase(midi(76), midi(83), 0.09, 1.0), 7), 4800.0) * env_ad(0.09, 0.002, 26.0)
    place(out, blip, 0.17, 0.5)
    return out


def new_model():
    """A machine changes model: a rising charge, a heavy clank and a bright minor stab."""
    out = np.zeros(int(0.9 * SR))
    charge = lowpass(saw(sweep_phase(110.0, 440.0, 0.32, 1.6), 10), 2600.0) * env_ad(0.32, 0.25, 4.0)
    place(out, charge, 0.0, 0.35)
    place(out, hiss(0.3, 620, 3800.0, 0.2, 8.0), 0.0, 0.25)
    place(out, clank(260.0, 0.3, 621, 18.0, 0.8), 0.31, 0.8)
    place(out, driven_kick(0.3, 150.0, 45.0), 0.31, 0.7)
    place(out, stab([midi(n) for n in (62, 65, 69, 74)], 0.42, 3600.0), 0.33, 0.55)
    return out


def new_helper():
    """A Bibopzi arrives: a robot's two-note "bip-bop" with a glide and a soft landing."""
    out = np.zeros(int(0.42 * SR))
    for i, (a, b) in enumerate(((midi(79), midi(86)), (midi(84), midi(79)))):
        note = lowpass(square(sweep_phase(a, b, 0.11, 1.0), 7), 4200.0) * env_ad(0.11, 0.003, 18.0)
        place(out, note, i * 0.12, 0.55)
    place(out, bale_thump(612, 0.12), 0.26, 0.45)
    place(out, tick(613, 3000.0, 8000.0), 0.26, 0.3)
    return out


def grumble():
    """The villain loses heart: a driven growl sliding down, then a grunt."""
    out = np.zeros(int(0.85 * SR))
    growl = growl_bass(midi(38), 0.6, 6.0)
    growl = growl * np.linspace(1.0, 0.55, len(growl))
    bend = np.sin(sweep_phase(midi(43), midi(31), 0.6, 1.4)) * env_ad(0.6, 0.02, 4.0)
    place(out, synth.drive(growl * 0.8 + bend * 0.5, 1.8), 0.0, 0.7)
    place(out, lowpass(noise(0.18, 630), 700.0) * env_ad(0.18, 0.005, 20.0), 0.58, 0.6)
    return out


def tantrum():
    """The villain winds up a tantrum (D4): a rumble and a driven growl rising for the warning, the heap's grunts on top."""
    seconds = 3.2
    out = np.zeros(int(seconds * SR))
    rumble = lowpass(noise(seconds, 731), 180.0) * np.linspace(0.2, 1.0, int(seconds * SR)) ** 1.5
    place(out, rumble, 0.0, 0.9)
    rise = np.sin(sweep_phase(midi(31), midi(43), 2.9, 0.7)) * env_adsr(2.9, 0.3, 0.2, 0.9, 0.25)
    place(out, synth.drive(rise, 2.2), 0.1, 0.45)
    for i, start in enumerate((0.6, 1.4, 2.0, 2.45, 2.8)):
        grunt = growl_bass(midi(36 + (i % 2) * 3), 0.22, 9.0) * env_ad(0.22, 0.01, 12.0)
        place(out, synth.drive(grunt, 1.6), start, 0.35 + 0.08 * i)
    return out


def throw():
    """The throw: three heaves, each a grunt and a whoosh of junk flying off."""
    out = np.zeros(int(1.6 * SR))
    for i in range(3):
        start = i * 0.38
        whoosh = swept_lowpass(noise(0.5, 812 + i), 600.0, 3400.0) * env_adsr(0.5, 0.12, 0.2, 0.5, 0.2)
        place(out, whoosh, start + 0.06, 0.55)
        grunt = growl_bass(midi(34 + i), 0.16, 11.0) * env_ad(0.16, 0.005, 16.0)
        place(out, synth.drive(grunt, 1.8), start, 0.5)
    return out


def bonk():
    """Junk lands on a Bibopzi: a hollow tin clonk over a short thud, and a little falling "ui" squeak."""
    out = np.zeros(int(0.5 * SR))
    place(out, bale_thump(seed=903, seconds=0.14), 0.0, 0.7)
    place(out, clank(780.0, 0.2, seed=905, decay=24.0, noise_gain=0.4), 0.0, 0.55)
    squeak = lowpass(square(sweep_phase(midi(79), midi(71), 0.16, 1.5), 7), 4200.0) * env_ad(0.16, 0.004, 14.0)
    place(out, squeak, 0.1, 0.22)
    return out


def bloom():
    """An area turns to park (IR.4b, D11): a leafy rustle swelling and two soft notes rising a fifth, a sprout (no bell)."""
    out = np.zeros(int(0.55 * SR))
    rustle = lowpass(noise(0.4, 931), 2600.0) * env_ad(0.4, 0.14, 9.0)
    place(out, rustle, 0.0, 0.3)
    for i, note in enumerate((72, 79)):
        soft = lowpass(square(sweep_phase(midi(note) * 0.94, midi(note), 0.16, 1.0), 5), 3000.0) * env_ad(0.16, 0.006, 15.0)
        place(out, soft, 0.1 + i * 0.11, 0.42)
    place(out, tick(933, 2200.0, 6000.0), 0.1, 0.18)
    return out


def refused():
    """A tap the money does not pay: two short low square notes going down, muffled."""
    out = np.zeros(int(0.22 * SR))
    for i, note in enumerate((52, 47)):
        n = lowpass(square(TAU * midi(note) * t_axis(0.08), 5), 1300.0) * env_ad(0.08, 0.002, 22.0)
        place(out, n, i * 0.09, 0.7)
    return out


def fanfare():
    """The park is revealed: an electronic fanfare (stabs i-VI-VII-I up to the major, a kick and a burst of air)."""
    out = np.zeros(int(2.4 * SR))
    beat = 0.2
    chords = [(62, 65, 69), (58, 62, 65), (60, 64, 67), (62, 66, 69, 74)]
    for i, chord in enumerate(chords):
        length = 0.9 if i == len(chords) - 1 else 0.17
        place(out, stab([midi(n) for n in chord], length, 3800.0), i * beat, 0.6 if i < 3 else 0.75)
        place(out, driven_kick(0.3, 160.0, 45.0), i * beat, 0.5 if i < 3 else 0.8)
    place(out, hiss(0.9, 640, 3500.0, 0.02, 3.0), 3 * beat, 0.35)
    lead = lowpass(square(sweep_phase(midi(74), midi(81), 0.6, 0.5), 9), 5200.0) * env_ad(0.6, 0.01, 3.0)
    place(out, lead, 3 * beat, 0.35)
    return out


# ---------------------------------------------------------------- the beach (IR.5b)

def tide():
    """The Marolão winds up its wave (D18): the sea drawing back in a deep swell, bubbles rising and its gurgling growl."""
    seconds = 3.2
    out = np.zeros(int(seconds * SR))
    swell = swept_lowpass(noise(seconds, 1201), 160.0, 900.0) * np.linspace(0.15, 1.0, int(seconds * SR)) ** 1.4
    place(out, swell, 0.0, 0.8)
    rise = np.sin(sweep_phase(midi(29), midi(41), 2.9, 0.8)) * env_adsr(2.9, 0.4, 0.2, 0.9, 0.3)
    place(out, synth.drive(rise, 1.8), 0.1, 0.4)
    for i in range(9):
        bubble = np.sin(sweep_phase(midi(64 + (i * 5) % 12), midi(76 + (i * 7) % 9), 0.07, 0.6)) * env_ad(0.07, 0.004, 30.0)
        place(out, bubble, 0.4 + i * 0.27, 0.12 + 0.02 * (i % 3))
    for i, start in enumerate((0.9, 1.9, 2.6)):
        grunt = growl_bass(midi(35 + (i % 2) * 2), 0.26, 14.0) * env_ad(0.26, 0.01, 10.0)
        place(out, synth.drive(grunt, 1.5), start, 0.32 + 0.06 * i)
    return out


def wave():
    """The wave rolls in and breaks: a rushing build, the crash of the surf, the foam hissing back out."""
    out = np.zeros(int(2.2 * SR))
    rush = swept_lowpass(noise(0.9, 1211), 300.0, 2600.0) * env_adsr(0.9, 0.7, 0.05, 0.9, 0.1)
    place(out, rush, 0.0, 0.55)
    crash = lowpass(noise(0.9, 1212), 3200.0) * env_ad(0.9, 0.006, 5.0)
    place(out, crash, 0.82, 0.9)
    place(out, driven_kick(0.32, 120.0, 40.0), 0.82, 0.55)
    foam = synth.highpass(noise(1.1, 1213), 2400.0) * env_adsr(1.1, 0.15, 0.2, 0.6, 0.6)
    place(out, foam, 1.05, 0.3)
    return out


def gurgle():
    """The Marolão loses heart: a wet growl sliding down, bubbling, then a small splash."""
    out = np.zeros(int(0.95 * SR))
    seconds = 0.65
    growl = growl_bass(midi(36), seconds, 13.0)
    wobble = 0.6 + 0.4 * np.sin(TAU * 15.0 * t_axis(seconds))
    bend = np.sin(sweep_phase(midi(45), midi(33), seconds, 1.3)) * env_ad(seconds, 0.02, 3.5)
    place(out, synth.drive((growl * 0.7 + bend * 0.5) * wobble, 1.6), 0.0, 0.7)
    splash = lowpass(noise(0.22, 1221), 2400.0) * env_ad(0.22, 0.003, 16.0)
    place(out, splash, 0.64, 0.5)
    return out


def beach_bed(seconds=16.0, overlap=1.0):
    """
    The beach's layer over the line's groove (D18): the surf breathing in long swells, the D minor chords of the groove
    held long and soft (no beat, so it sits with the groove at any moment), and now and then a gull. Rendered with a
    second's overlap and crossfaded at the seam, so it loops clean.
    """
    total = seconds + overlap
    out = np.zeros(int(total * SR))
    t = t_axis(total)
    swells = 0.35 + 0.65 * np.sin(np.pi * t / 4.0) ** 2
    surf = lowpass(noise(total, 1231), 900.0) * swells + synth.highpass(noise(total, 1232), 3000.0) * swells ** 3 * 0.3
    place(out, surf, 0.0, 0.5)
    chords = [(50, 53, 57), (46, 50, 53), (53, 57, 60), (48, 52, 55)]  # Dm, Bb, F, C: the groove's D minor
    for i, chord in enumerate(chords + chords[:1]):
        place(out, synth.pad([midi(n) for n in chord], 4.6, 1100.0), i * 4.0, 0.16)
    for start in (5.2, 11.7):
        for k in range(2):
            call = lowpass(square(sweep_phase(midi(88), midi(81), 0.22, 1.6), 5), 3800.0) * env_ad(0.22, 0.01, 9.0)
            place(out, call, start + k * 0.3, 0.07)
    n = int(seconds * SR)
    m = int(overlap * SR)
    loop = out[:n].copy()
    ramp = np.linspace(0.0, 1.0, m)
    loop[:m] = loop[:m] * ramp + out[n:n + m] * (1.0 - ramp)
    return normalize(loop, synth.MUSIC_PEAK_DB - 6.0)


# ---------------------------------------------------------------- the scrapyard

def creak(seconds, seed, f0, f1, rate0, rate1):
    """A rusty hinge: a reedy tone gliding in pitch, chopped by stick-slip pulses (a cartoon squeak, never a ring)."""
    tone = saw(sweep_phase(f0, f1, seconds, 1.0), 14) + lowpass(noise(seconds, seed), 3000.0) * 0.35
    pulses = (0.5 + 0.5 * np.cos(sweep_phase(rate0, rate1, seconds, 1.0))) ** 6
    return synth.bandpass(tone, 500.0, 3200.0) * pulses


def rattle(seed, seconds=0.5, hits=9, freq=1400.0):
    """A chain rattling: small tin links knocking at uneven gaps, fading out."""
    out = np.zeros(int(seconds * SR))
    gaps = np.random.default_rng(seed).uniform(0.6, 1.4, hits)
    times = np.cumsum(gaps) / np.sum(gaps) * seconds * 0.8
    for k, start in enumerate(times):
        link = clank(freq * (0.85 + 0.3 * gaps[k] / 1.4), 0.05, seed + 1 + k, 90.0, 0.8)
        place(out, link, start, 1.0 - 0.7 * k / hits)
    return out


def scrap_grumble():
    """The Ferrugão loses heart: a rusty hinge creaking down over a low growl, then the heap settles with a clunk."""
    out = np.zeros(int(1.05 * SR))
    seconds = 0.7
    growl = growl_bass(midi(33), seconds, 7.0) * np.linspace(1.0, 0.5, int(seconds * SR))
    bend = np.sin(sweep_phase(midi(40), midi(28), seconds, 1.4)) * env_ad(seconds, 0.02, 4.0)
    place(out, synth.drive(growl * 0.75 + bend * 0.5, 1.7), 0.0, 0.65)
    hinge = creak(0.62, 1301, 820.0, 520.0, 34.0, 14.0) * env_adsr(0.62, 0.05, 0.1, 0.8, 0.2)
    place(out, hinge, 0.04, 0.4)
    place(out, clank(230.0, 0.22, 1302, 26.0, 0.5), 0.7, 0.5)
    place(out, bale_thump(1303, 0.16), 0.7, 0.5)
    return out


def scrap_rumble():
    """The Ferrugão winds up its tantrum: a deep metallic rumble rising, piles of scrap shifting, chains rattling."""
    seconds = 3.2
    out = np.zeros(int(seconds * SR))
    rumble = lowpass(noise(seconds, 1311), 200.0) * np.linspace(0.2, 1.0, int(seconds * SR)) ** 1.5
    place(out, rumble, 0.0, 0.85)
    rise = np.sin(sweep_phase(midi(30), midi(42), 2.9, 0.7)) * env_adsr(2.9, 0.3, 0.2, 0.9, 0.25)
    place(out, synth.drive(rise, 2.2), 0.1, 0.42)
    for i, start in enumerate((0.35, 0.8, 1.3, 1.7, 2.05, 2.35, 2.6, 2.85)):
        place(out, lowpass(clank(150.0 + 37.0 * (i % 3), 0.25, 1320 + i, 20.0, 0.7), 2200.0), start, 0.2 + 0.025 * i)
    for i, start in enumerate((0.55, 1.5, 2.2, 2.7)):
        place(out, rattle(1340 + 20 * i, 0.45, 8), start, 0.14 + 0.03 * i)
    place(out, creak(0.9, 1331, 600.0, 900.0, 12.0, 30.0) * env_adsr(0.9, 0.2, 0.1, 0.8, 0.3), 1.9, 0.18)
    for i, start in enumerate((1.0, 2.5)):
        grunt = growl_bass(midi(33 + i * 3), 0.24, 9.0) * env_ad(0.24, 0.01, 12.0)
        place(out, synth.drive(grunt, 1.6), start, 0.35 + 0.1 * i)
    return out


def scrap_roll():
    """The debris rolls in and crashes: a heavy rolling rumble thumping faster, clanks building, a crash and a bounce."""
    out = np.zeros(int(2.0 * SR))
    seconds = 1.0
    turns = (0.5 + 0.5 * np.cos(sweep_phase(4.0, 11.0, seconds, 1.0))) ** 2
    roll = lowpass(noise(seconds, 1351), 320.0) * (0.35 + 0.65 * turns) * env_adsr(seconds, 0.5, 0.05, 1.0, 0.02)
    place(out, roll, 0.0, 0.9)
    for i, start in enumerate((0.25, 0.46, 0.62, 0.74, 0.83, 0.9, 0.95)):
        place(out, clank(300.0 + 45.0 * (i % 3), 0.1, 1360 + i, 40.0, 0.6), start, 0.15 + 0.06 * i)
    place(out, driven_kick(0.34, 130.0, 40.0), 1.0, 0.75)
    place(out, lowpass(noise(0.6, 1371), 2600.0) * env_ad(0.6, 0.004, 9.0), 1.0, 0.6)
    for i, f in enumerate((240.0, 410.0, 620.0)):
        place(out, clank(f, 0.3, 1372 + i, 18.0, 0.7), 1.0 + 0.012 * i, 0.5)
    place(out, rattle(1380, 0.5, 10, 1200.0), 1.05, 0.3)
    place(out, clank(280.0, 0.18, 1395, 30.0, 0.5), 1.42, 0.3)
    place(out, bale_thump(1396, 0.14), 1.42, 0.35)
    return out


def scrap_bed(seconds=16.0, overlap=1.0):
    """
    The scrapyard's layer over the line's groove: wind whistling through the scrap in long gusts, a slow low hum on the
    groove's D and A (no beat, tuned to repeat whole every 16 s), and now and then a distant clank or a chain rattling.
    Rendered with a second's overlap and crossfaded at the seam, like the beach's, so it loops clean.
    """
    total = seconds + overlap
    out = np.zeros(int(total * SR))
    t = t_axis(total)
    gusts = 0.3 + 0.7 * np.sin(np.pi * t / 4.0) ** 2 * (0.6 + 0.4 * np.sin(np.pi * t / 8.0) ** 2)
    wind = synth.bandpass(noise(total, 1401), 250.0, 1400.0) * gusts + synth.bandpass(noise(total, 1402), 1800.0, 3200.0) * gusts ** 3 * 0.25
    place(out, wind, 0.0, 0.55)
    swell = 0.7 + 0.3 * np.sin(TAU * t / 8.0)
    hum = lowpass(saw(TAU * (1175.0 / 16.0) * t, 10) * 0.6 + saw(TAU * (1760.0 / 16.0) * t, 8) * 0.3, 420.0) * swell
    place(out, hum, 0.0, 0.16)
    rng = np.random.default_rng(1410)
    for k, start in enumerate((1.6, 3.9, 6.3, 8.2, 10.7, 12.4, 14.6)):
        if k % 2 == 0:
            far = lowpass(clank(rng.uniform(220.0, 520.0), 0.25, 1420 + k, 22.0, 0.6), 1600.0)
            place(out, far, start + rng.uniform(-0.2, 0.2), 0.1)
        else:
            far = lowpass(rattle(1440 + 20 * k, 0.55, 8, rng.uniform(900.0, 1500.0)), 2400.0)
            place(out, far, start + rng.uniform(-0.2, 0.2), 0.08)
    n = int(seconds * SR)
    m = int(overlap * SR)
    loop = out[:n].copy()
    ramp = np.linspace(0.0, 1.0, m)
    loop[:m] = loop[:m] * ramp + out[n:n + m] * (1.0 - ramp)
    return normalize(loop, synth.MUSIC_PEAK_DB - 6.0)


def dig_out():
    """The dump's "desentupir!" (IR.7): two shovel scrapes through junk and a pop as the machine comes free, then a rising blip."""
    out = np.zeros(int(0.5 * SR))
    for i in range(2):
        scrape = bandpass(noise(0.1, 1501 + i), 700.0, 3200.0) * env_ad(0.1, 0.01, 22.0)
        place(out, scrape, i * 0.09, 0.6)
    pop = np.sin(sweep_phase(180.0, 520.0, 0.07, 1.5)) * env_ad(0.07, 0.001, 40.0)
    place(out, pop, 0.2, 0.8)
    place(out, clank(560.0, 0.1, 1505, 50.0, 0.5), 0.2, 0.4)
    blip = lowpass(square(sweep_phase(midi(72), midi(79), 0.1, 1.0), 7), 4600.0) * env_ad(0.1, 0.002, 24.0)
    place(out, blip, 0.27, 0.45)
    return out


def shake_dry():
    """The beach's "secar!" (IR.7): a machine shaking off the water, a spray of drops and a light rising blip."""
    out = np.zeros(int(0.55 * SR))
    seconds = 0.3
    shake = 0.5 + 0.5 * np.sign(np.sin(TAU * 22.0 * t_axis(seconds)))
    spray = bandpass(noise(seconds, 1601), 1500.0, 7000.0) * env_ad(seconds, 0.01, 7.0) * shake
    place(out, spray, 0.0, 0.55)
    rng = np.random.default_rng(1602)
    for k in range(7):
        drop = np.sin(sweep_phase(rng.uniform(900.0, 1500.0), rng.uniform(1800.0, 2600.0), 0.03, 1.0)) * env_ad(0.03, 0.001, 90.0)
        place(out, drop, 0.05 + k * 0.035 + rng.uniform(0.0, 0.015), 0.25)
    blip = lowpass(square(sweep_phase(midi(74), midi(81), 0.1, 1.0), 7), 4600.0) * env_ad(0.1, 0.002, 24.0)
    place(out, blip, 0.32, 0.45)
    return out


def hammer_out():
    """The scrapyard's "desamassar!" (IR.7): three hammer knocks on sheet metal, each higher, and the panel popping back."""
    out = np.zeros(int(0.55 * SR))
    for i, f in enumerate((330.0, 390.0, 470.0)):
        place(out, clank(f, 0.11, 1701 + i, 44.0, 0.8), i * 0.08, 0.6)
        place(out, lowpass(noise(0.03, 1711 + i), 1200.0) * env_ad(0.03, 0.001, 90.0), i * 0.08, 0.5)
    pop = np.sin(sweep_phase(260.0, 640.0, 0.08, 1.6)) * env_ad(0.08, 0.001, 36.0)
    place(out, pop, 0.27, 0.7)
    blip = lowpass(square(sweep_phase(midi(71), midi(78), 0.1, 1.0), 7), 4600.0) * env_ad(0.1, 0.002, 24.0)
    place(out, blip, 0.33, 0.45)
    return out


def reward():
    """A reward lands (an ad watched, a find picked up; IR.7): a sparkle of square notes up a major arpeggio over a soft swell."""
    out = np.zeros(int(0.6 * SR))
    swell = lowpass(noise(0.4, 1801), 3200.0) * env_ad(0.4, 0.12, 8.0)
    place(out, swell, 0.0, 0.18)
    for i, note in enumerate((79, 83, 86, 91)):
        ping = lowpass(square(TAU * midi(note) * t_axis(0.12), 5), 6200.0) * env_ad(0.12, 0.001, 26.0)
        place(out, ping, 0.02 + i * 0.065, 0.42)
    place(out, stab([midi(67), midi(71), midi(74)], 0.22, 3600.0), 0.28, 0.35)
    place(out, tick(1802, 2600.0, 7600.0), 0.02, 0.3)
    return out


# The dump: a workshop groove in D minor at 96 bpm, metal clanks for hats, a fat square bass and a stab answer.
DUMP = dict(
    tonic=38, bpm=96, prog=[0, 0, 8, 10, 0, 0, 5, 7],
    kick=["x.....x...x.....", "x.....x...x...x."], clap=["....x.......x..."],
    clank=["..x...x...x.X.x.", "..x...x...x...X."], hat=["x.x.x.x.x.x.x.x."], clank_pitch=470.0,
    bass=["0--.0-.30--.0-7-"], bass_kind="square", bass_cutoff=620.0, bass_gain=0.55,
    stab=["..........x.....", "................"], stab_gain=0.22,
    pad_gain=0.0, duck=0.45, duck_tau=0.12, room=0.14, drive=1.4)

# The park: lighter and open, G major at 108 bpm (I-V-vi-IV, written on its relative E minor), soft pad, a square
# arpeggio, no clank.
PARK = dict(
    tonic=40, bpm=108, prog=[3, 10, 0, 8],
    kick=["x.......x.......", "x.......x...x..."], hat=["..x...x...x...x."],
    bass=["0-.....0-..7....", "0-....0-..5-...."], bass_kind="saw", bass_cutoff=480.0, bass_gain=0.42,
    arp=["0.1.2.1.0.1.2.4.", "0.2.1.2.4.2.1.2."], arp_sound=synth.square_lead, arp_base=24, arp_gain=0.08,
    pad_gain=0.34, pad_cutoff=1400.0, duck=0.3, duck_tau=0.16, room=0.24, drive=1.15)

EFFECTS = {"Sold": sold, "Click": click, "Buy": buy, "NewModel": new_model, "NewHelper": new_helper,
           "Grumble": grumble, "Refused": refused, "Fanfare": fanfare, "Tantrum": tantrum, "Throw": throw, "Bonk": bonk,
           "Bloom": bloom, "Tide": tide, "Wave": wave, "Gurgle": gurgle,
           "ScrapGrumble": scrap_grumble, "ScrapRumble": scrap_rumble, "ScrapRoll": scrap_roll,
           "DigOut": dig_out, "ShakeDry": shake_dry, "HammerOut": hammer_out, "Reward": reward}
MUSIC = {"DumpGroove": lambda: synth.pattern_loop(DUMP), "ParkLoop": lambda: synth.pattern_loop(PARK), "BeachBed": beach_bed,
         "ScrapBed": scrap_bed}

if __name__ == "__main__":
    if len(sys.argv) != 2:
        raise SystemExit(__doc__)
    synth.write_set(sys.argv[1], EFFECTS, MUSIC)
