# Chapter 4, Problem 6: Book Club Points

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 267. Read the full problem in the book; this is a short summary.

## What it should do

A bookstore gives points for the number of books bought in a month. The user enters how many books they bought, and clicking Calculate shows the points earned.

## Numbers you'll need

| Books bought | Points |
|---|---|
| 0 | 0 |
| 1 | 5 |
| 2 | 15 |
| 3 | 30 |
| 4 or more | 60 |

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtBooks` | TextBox | Number of books |
| `lblPoints` | Label (output) | Shows the points |
| `btnCalculate` | Button | Runs the calculation |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCalculate_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 4.2 The if-else Statement (if-else-if)
- 4.7 TryParse
- 4.8 Input Validation
- 4.10 The switch Statement

## Where this comes back

TryParse and input validation come back in every chapter after this and in ITEC 145; every program that reads a TextBox needs them.
