# Narration voice settings (placeholder voice-over)

**Owner:** Group 4 (Sound) · Use these settings for **every** scene, so all 16 scenes sound like the same narrator.

These are **placeholder** voices. The real narrator is recorded later (see the development plan). Until then, everyone uses the same ElevenLabs voice and settings below.

## 1. The settings

| Setting | Use exactly |
|---|---|
| Website | elevenlabs.io → **Text to Speech** |
| Model | **Eleven v4** |
| Voice | **William Gomes Pro** (search "William Gomes"). Voice ID: `ruBC11gvnFsfA2dpiBh1` |
| Stability, Similarity, Style, Speed | **Leave at the defaults.** Don't move the sliders. |
| Language | English |
| Download format | **WAV** if your plan offers it (48 kHz), otherwise MP3 |

## 2. How to write the text

Generate **one whole scene at a time**, not line by line. The voice then keeps the same mood through the scene.

- Put **`[long pause]`** between lines. This also makes it easy to cut the take into one file per line.
- Put a short **emotion direction** in square brackets before a line when the mood changes. Keep them calm: the experience is quiet and respectful.
- Write years as words: `eighteen fifty-nine`, not `1859`.
- Use the **phonetic spellings** from section 3 for names (only in the voice text, never in scene cards or captions).

Example (Chapter II, scene 7, first lines):

```text
[solemn, quiet] A simple altar, and a few candles. [long pause] [reverent] On the twenty-third of July, eighteen fifty-nine, Sharbel is ordained a priest. [long pause] It happens at Bkerkeh. [long pause] [calm] Then he returns to the monastery at Annaaya.
```

Emotion directions we use: `[softly]`, `[calm]`, `[warmly]`, `[reverent]`, `[solemn, quiet]`, `[gently]`, `[reflective]`, `[tender]`, `[with quiet wonder]`, `[warmly, inviting]` (for "touch the page", "raise the lamp"), `[gently, like sharing an old story]` (for traditions). Avoid loud or dramatic ones (`[excited]`, `[shouting]`).

## 3. How to say the names (phonetic spellings for the voice)

| Written (cards, captions) | Type this for the voice | Sounds like | Tested |
|---|---|---|---|
| Charbel | Sharbel | SHAR-bel | ✅ |
| Annaya | Annaaya | an-NAA-ya | ✅ |
| Bkerke | Bkerkeh | BKER-keh | ✅ |
| Youssef Antoun Makhlouf | Yoosef Antoon Makhloof | YOO-sef an-TOON makh-LOOF | not yet |
| Mayfouq | Mayfook | may-FOOQ | not yet |
| Saint Maron | Saint Maroon | ma-ROON | not yet |
| Nimatullah Al-Hardini | Nehmatullah al-Hardeeni | ni-MAT-ul-lah al-har-DEE-nee | not yet |
| Bqaa Kafra | Bka'a Kafra | BKAA-a KAF-ra | not yet |
| Qadisha | Kadeesha | ka-DEE-sha | not yet |

"Not yet" = listen to the first line with that name before generating a whole scene. If a name still sounds wrong, change the spelling, add it here, and tell Group 4.

## 4. After generating

1. Download the take you like best.
2. Cut it into **one file per line** at the long pauses (Audacity, or ask Claude Code).
3. Name the files **`VO_C<chapter>_S<scene>_<line>.wav`**, for example `VO_C2_S08_03.wav`, and put them in your scene's VO folder.
4. Keep the voice **clean**: no music or ambience in the voice files. Ambience and music play on their own `[Audio] Ambience` and `[Audio] Music` objects, and `MainMixer` makes them quieter under the voice automatically.
5. Add a row to `Assets/Docs/credits-and-licences.md`.

## 5. Credits and licence

- One take of a ~1-minute scene costs about **800 to 900 credits**. The account has **10,000 credits a month** for the whole team, which is about 11 scene takes. Generate **one take** at a time, and test names on a single line first.
- On a **free** ElevenLabs plan, the audio needs attribution and can't be used commercially. Ask the instructor which plan the account uses before the voices go into the installation.

## 6. Example

Chapter II (Group 4): `Sandbox/Charbel/Audio/VO/`. The `_Preview` folder has each scene mixed with ambience, so you can hear the target sound. `ElevenLabs_prompts.md` has the full prompts for scenes 5, 6 and 8.
