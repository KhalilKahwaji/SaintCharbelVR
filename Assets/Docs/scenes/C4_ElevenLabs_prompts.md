# Chapter IV: ElevenLabs prompts (placeholder narration)

Follows [Narration-Voice-Settings.md](../../../Narration-Voice-Settings.md). **This is voice text only**: names are spelled phonetically here, never in the scene cards or captions.

## Settings (same for every scene)

| Setting | Use |
|---|---|
| Website | elevenlabs.io → **Text to Speech** |
| Model | **Eleven v4** |
| Voice | **William Gomes Pro** (`ruBC11gvnFsfA2dpiBh1`) |
| Stability, Similarity, Style, Speed | defaults, don't move the sliders |
| Language | English |
| Download | **WAV** if offered, otherwise MP3 |

## Before you spend credits

1. **Test the names that are marked "not yet" in the guide**, on a single line each (a few credits):
   - `[calm] He was laid to rest in the cemetery of the monastery of Saint Maroon, in Annaaya.`
   - `[calm] The Maronite Patriarch allowed him to be moved.`
2. If a name sounds wrong, change its spelling in the guide (section 3) and tell Group 4.
3. Generate **one whole scene per take**. All 4 scenes cost about **4,500 to 5,000 credits**, roughly half of the team's 10,000 a month. Ask Group 4 and the instructor before generating, and which plan the account uses.

Changes from the scene cards: years are words, `Charbel` → `Sharbel`, `Annaya` → `Annaaya`, `Saint Maron` → `Saint Maroon`. The line numbers match the cards, so the files can be named `VO_C4_S<scene>_<line>.wav`.

---

## Scene 13: Burial, and the light (13 lines, `VO_C4_S13_01` to `_13`)

```text
[solemn, quiet] Sharbel died on the twenty-fourth of December, eighteen ninety-eight. [long pause] He was seventy years old. [long pause] [calm] He was buried the next day, on Christmas Day. [long pause] It was a very cold and snowy day. [long pause] Only a few monks were able to come. [long pause] [reverent] He was laid to rest in the cemetery of the monastery of Saint Maroon, in Annaaya. [long pause] [softly] It was a simple grave, for a man who had lived a simple life. [long pause] [gently, like sharing an old story] Then, tradition says, something unusual happened. [long pause] People began to see a bright light around his grave. [long pause] Tradition says the light shone for many nights. [long pause] Many people reported it, including people who were not Christian. [long pause] The news reached the leaders of the Church. [long pause] [softly] Look at the grave, and the quiet light above it.
```

## Scene 14: The exhumation (10 lines, `VO_C4_S14_01` to `_10`)

```text
[calm] In eighteen ninety-nine, a few months after his burial, his grave was opened. [long pause] [gently, like sharing an old story] It was reported that his body had not decayed. [long pause] [calm] The Maronite Patriarch allowed him to be moved. [long pause] This was on the fifteenth of April, eighteen ninety-nine. [long pause] [reverent] Sharbel was placed in a coffin. [long pause] The coffin was laid in a new tomb, inside the monastery. [long pause] [softly] This is the tomb in front of you. [long pause] [tender] It is simple and quiet, like the man who rests here. [long pause] [reflective] Years later, many people would come here to pray. [long pause] [warmly] People of all faiths still come to his tomb at Annaaya today.
```

## Scene 15: Crowds, then sainthood (12 lines, `VO_C4_S15_01` to `_12`)

```text
[reflective] Many years passed. [long pause] [calm] Pilgrims kept coming to his tomb to pray. [long pause] [gently, like sharing an old story] Many of them reported healings and blessings after they prayed. [long pause] [calm] In nineteen fifty, and again in nineteen fifty-two, his tomb was opened. [long pause] [with quiet wonder] Thousands of letters reached the monastery, from ninety-five countries. [long pause] [gently, like sharing an old story] They told of healings and favours that people believed they had received. [long pause] [calm] The Church looked closely at his life. [long pause] [reverent] On the fifth of December, nineteen sixty-five, Pope Paul the Sixth declared him Blessed. [long pause] [calm] This is the step before becoming a saint. [long pause] [reverent] On the ninth of October, nineteen seventy-seven, the same Pope declared him a saint. [long pause] [warmly] Every year in July, his feast is celebrated. [long pause] [tender] The quiet hermit of Annaaya had become Saint Sharbel.
```

## Scene 16: Annaya today (12 lines, `VO_C4_S16_01` to `_12`)

The Wait signal goes after line 09, so cut the take into one file per line.

```text
[warmly] Today, Annaaya is a place of pilgrimage. [long pause] People come here from many countries. [long pause] Christians, Muslims and Druze come to pray at his tomb. [long pause] [softly] In the church, many candles are burning. [long pause] [calm] On the first of December, twenty twenty-five, Pope Leo the Fourteenth visited his tomb. [long pause] [reflective] In his life, Sharbel was quiet, and spoke very little. [long pause] Yet, more than a hundred years later, people still come to him. [long pause] [warmly, inviting] There is a candle in front of you. [long pause] Reach out, and touch it to light it. [long pause] [tender] Your small light joins all the others. [long pause] [reflective] This is the end of our journey with Saint Sharbel. [long pause] [warmly] Thank you for walking with him.
```

---

## After generating (for each scene)

1. Download the take you like best.
2. Give it to Claude Code to cut at the long pauses into one file per line.
3. Files: `VO_C4_S13_01.wav` and so on, in `Assets/_Project/Audio/VO/<scene>/`. No music or ambience in the voice files.
4. Add a row to `Assets/Docs/credits-and-licences.md`.
