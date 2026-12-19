# Chapter 4, Problem 1: Roman Numeral Converter

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 265. Read the full problem in the book; this is a short summary.

## What it should do

The user types a whole number from 1 to 10. Clicking Convert shows that number as a Roman numeral. Any number outside 1 to 10 should show an error message instead.

## Numbers you'll need

| Number | Roman numeral |
|---|---|
| 1 | I |
| 2 | II |
| 3 | III |
| 4 | IV |
| 5 | V |
| 6 | VI |
| 7 | VII |
| 8 | VIII |
| 9 | IX |
| 10 | X |

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtNumber` | TextBox | Where the user types the number |
| `lblRoman` | Label (output) | Shows the Roman numeral |
| `btnConvert` | Button | Converts the number |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnConvert_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 4.1–4.3 if, if-else, if-else-if
- 4.7 TryParse
- 4.8 Input Validation
- 4.10 The switch Statement

## Where this comes back

The switch statement comes back in chapter 6 problem 9 (Rock, Paper, Scissors). TryParse and input validation come back in every chapter after this and in ITEC 145; every program that reads a TextBox needs them.
