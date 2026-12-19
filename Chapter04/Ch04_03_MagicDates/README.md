# Chapter 4, Problem 3: Magic Dates

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 266. Read the full problem in the book; this is a short summary.

## What it should do

A date is "magic" when the month times the day equals the two-digit year (June 10, 1960 is 6 × 10 = 60). The user enters a month number, a day and a two-digit year. Clicking Check says whether the date is magic or not.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtMonth` | TextBox | Month as a number |
| `txtDay` | TextBox | Day of the month |
| `txtYear` | TextBox | Two-digit year, for example 60 |
| `lblResult` | Label (output) | Says "magic" or "not magic" |
| `btnCheck` | Button | Checks the date |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCheck_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 4.1–4.3 if, if-else, if-else-if
- 4.7 TryParse

## Where this comes back

TryParse and input validation come back in every chapter after this and in ITEC 145; every program that reads a TextBox needs them.
