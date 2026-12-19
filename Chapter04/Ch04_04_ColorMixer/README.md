# Chapter 4, Problem 4: Color Mixer

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 266. Read the full problem in the book; this is a short summary.

## What it should do

The user picks one primary color (red, blue or yellow) in each of two groups of radio buttons, then clicks Mix. The form's background changes to the color you get by mixing them. If both picks are the same color, use that color.

## Numbers you'll need

- Red + blue = purple
- Red + yellow = orange
- Blue + yellow = green

## Notes

The book's example form is Figure 4-34. One radio button in each group starts checked so there's always a choice; you can change that in the Properties window.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `radFirstRed` | RadioButton | First color: red |
| `radFirstBlue` | RadioButton | First color: blue |
| `radFirstYellow` | RadioButton | First color: yellow |
| `radSecondRed` | RadioButton | Second color: red |
| `radSecondBlue` | RadioButton | Second color: blue |
| `radSecondYellow` | RadioButton | Second color: yellow |
| `btnMix` | Button | Mixes the two colors |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnMix_Click`
- `btnExit_Click`

## Book sections this practises

- 4.4 Logical Operators
- 4.9 Radio Buttons and Check Boxes

## Where this comes back

Radio buttons and the `Checked` property come back in chapter 6 problem 4 (check boxes) and on most forms in ITEC 145.
