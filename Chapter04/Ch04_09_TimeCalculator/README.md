# Chapter 4, Problem 9: Time Calculator

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 268. Read the full problem in the book; this is a short summary.

## What it should do

The user enters a number of seconds. If it's 60 or more, show how many minutes that is. If it's 3,600 or more, also show the hours. If it's 86,400 or more, also show the days.

## Numbers you'll need

- 60 seconds in a minute
- 3,600 seconds in an hour
- 86,400 seconds in a day

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtSeconds` | TextBox | Number of seconds |
| `lblMinutes` | Label (output) | Shows minutes (60 seconds or more) |
| `lblHours` | Label (output) | Shows hours (3,600 seconds or more) |
| `lblDays` | Label (output) | Shows days (86,400 seconds or more) |
| `btnCalculate` | Button | Runs the calculation |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCalculate_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 4.1 The if Statement
- 4.7 TryParse

## Where this comes back

TryParse and input validation come back in every chapter after this and in ITEC 145; every program that reads a TextBox needs them.
