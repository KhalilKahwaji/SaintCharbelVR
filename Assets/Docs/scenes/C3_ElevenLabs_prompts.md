# Chapter III: ElevenLabs prompts (placeholder narration)

Follows Group 4's [Narration-Voice-Settings.md](../../_Project/Systems/Audio/Narration-Voice-Settings.md). **This is voice text only**: names are spelled phonetically here, never in the scene cards or captions.

The text comes from Krista's scene cards `C3_S09.md` to `C3_S12.md`. **Don't generate until the instructor has read the cards**: each card still has open questions (see "Before you spend credits").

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

1. **The instructor reads the cards** and answers their open questions:
   - Scene 9: 16 or 19 years at Saint Maron? Is "forty-six" right?
   - Scene 10: is the image of the Virgin OK without a source?
   - Scene 11: is one source (the Pilgrim Center PDF) enough?
   - Scene 12: stroke on 16 December? Who keeps "died on the twenty-fourth of December", scene 12 or Group 3's scene 13?

   If a line changes on a card, change it here too.
2. **Test the names that are "not yet" tested**, on a single line each (a few credits):
   - `[calm] For sixteen years, Sharbel lived and worked at the monastery of Saint Maroon, in Annaaya.` (Saint Maroon)
   - `[calm] This story was told by a monk, Father Simon of Ehmej.` (Ehmej isn't in the guide yet. If it sounds wrong, try another spelling, add it to the guide, and tell Group 4.)
3. Generate **one whole scene per take**. All 4 scenes cost about **4,500 to 5,000 credits**, about half of the team's 10,000 a month, and Group 3's Chapter IV needs the other half. **Ask Group 4 and the instructor before generating**, and which plan the account uses.

Changes from the scene cards: years are words, `Charbel` → `Sharbel`, `Annaya` → `Annaaya`, `Saint Maron` → `Saint Maroon`. The line numbers match the cards, so the files can be named `VO_C3_S<scene>_<line>.wav`.

---

## Scene 9: To the hermitage (12 lines, `VO_C3_S09_01` to `_12`)

```text
[calm] For sixteen years, Sharbel lived and worked at the monastery of Saint Maroon, in Annaaya. [long pause] [reflective] But he never forgot his two uncles, the hermits he used to visit as a boy. [long pause] [softly] He asked to live as a hermit too. [long pause] [calm] In eighteen seventy-five, the abbot of the monastery said yes. [long pause] Sharbel was forty-six years old. [long pause] He moved to the Hermitage of Saints Peter and Paul. [long pause] It is a small chapel, a short walk from the monastery. [long pause] A few other hermits lived there with him. [long pause] [reverent] There, he lived almost completely alone, in prayer and silence. [long pause] His days were made of prayer, work and sacrifice. [long pause] [reflective] He would stay there for the rest of his life: twenty-three years. [long pause] [warmly, inviting] Look along the path, toward the hermitage, his home from now on.
```

## Scene 10: The cell (13 lines, `VO_C3_S10_01` to `_13`)

```text
[softly] This is a hermit's cell, small and simple. [long pause] A bed, a desk for prayer, and the tools he used for his work. [long pause] [reverent] Every day, Sharbel celebrated Mass in the hermitage chapel. [long pause] He prayed for hours, before Mass and after it. [long pause] He sang the prayers of the monks, called the Divine Office. [long pause] [calm] He also worked in the monastery's vineyards and olive groves. [long pause] He ate only one meal a day, sent to him from the monastery. [long pause] He never ate meat, and never drank wine. [long pause] He slept five hours a night, or less. [long pause] [softly] He kept silence, and when he had to speak, he spoke briefly and softly. [long pause] [gently] People who knew him said he always kept his eyes lowered, looking at the ground. [long pause] [reverent] He lifted his eyes only to heaven. [long pause] [warmly, inviting] Look at the image of the Virgin Mary, beside his altar.
```

## Scene 11: The locusts (13 lines, `VO_C3_S11_01` to `_13`)

The whole scene is a witness account: the "Devotional tradition" label is on.

```text
[gently, like sharing an old story] This story was told by a monk, Father Simon of Ehmej, and many people witnessed it. [long pause] [calm] It was the year eighteen eighty-five. [long pause] A huge cloud of locusts flew over Annaaya and the villages around it. [long pause] There were so many that they hid the sun. [long pause] They were about to land on the fields and eat the crops. [long pause] The Superior of the monastery asked Sharbel to bless some water. [long pause] Sharbel took the water into the fields, and sprinkled it on the ground. [long pause] [gently, like sharing an old story] Tradition says that every field he reached was saved. [long pause] The people of Annaaya saw this, and ran to the monastery to ask for some of the water. [long pause] They did the same in their own fields, and the witness said their fields were saved too. [long pause] [warmly] When the harvest came, one hundred villagers came to the monastery. [long pause] To say thank you, they gathered the monastery's harvest, for free. [long pause] [with quiet wonder] Look at the sky over Annaaya, as the cloud passes.
```

## Scene 12: The last Mass (12 lines, `VO_C3_S12_01` to `_12`)

A chapter ending: keep it quiet and slow.

```text
[calm] Sharbel had lived at the hermitage for twenty-three years. [long pause] He was now an old man, seventy years old. [long pause] [reverent] On the sixteenth of December, eighteen ninety-eight, he was celebrating Mass, as he did every day. [long pause] [solemn, quiet] During the Mass, he suffered a stroke, a sudden and serious illness. [long pause] He could not finish the prayer he was saying. [long pause] [tender] For eight days he was in pain, and he bore it calmly. [long pause] Again and again, he repeated the prayer he had not finished: [long pause] [reverent] "Father of truth, behold your Son, the sacrifice in whom you are well pleased." [long pause] [softly] He also repeated the names of Jesus, Mary and Joseph, and of Saints Peter and Paul. [long pause] Peter and Paul were the patron saints of his hermitage. [long pause] [solemn, quiet] Sharbel died on the twenty-fourth of December, eighteen ninety-eight, on Christmas Eve. [long pause] [reflective] His long life of silence and prayer had come to an end.
```

---

## After generating (for each scene)

1. Download the take you like best.
2. Give it to Claude Code to cut at the long pauses into one file per line.
3. Files: `VO_C3_S09_01.wav` and so on, in `Assets/_Project/Audio/VO/<scene>/`. No music or ambience in the voice files.
4. Add a row to `Assets/Docs/credits-and-licences.md` (Group 4's file: ask them).
