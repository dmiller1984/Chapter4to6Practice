# Chapter 4, Problem 8: Change for a Dollar Game

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 267. Read the full problem in the book; this is a short summary.

## What it should do

A game: the user enters how many pennies, nickels, dimes and quarters they think make exactly one dollar. Clicking Check congratulates them if it's exactly $1.00. Otherwise it says whether the amount was more or less than a dollar.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtPennies` | TextBox | Number of pennies |
| `txtNickels` | TextBox | Number of nickels |
| `txtDimes` | TextBox | Number of dimes |
| `txtQuarters` | TextBox | Number of quarters |
| `lblResult` | Label (output) | Shows win, too much, or too little |
| `btnCheck` | Button | Checks the coins |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCheck_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 4.2 if-else-if
- 4.7 TryParse

## Where this comes back

TryParse and input validation come back in every chapter after this and in ITEC 145; every program that reads a TextBox needs them.
