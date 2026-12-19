# Chapter 5, Problem 1: Distance Calculator

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 335. Read the full problem in the book; this is a short summary.

## What it should do

The user enters a vehicle's speed (miles per hour) and hours travelled. Clicking Calculate uses a loop to list the distance after each hour, for example "After hour 1 the distance is 40".

## Numbers you'll need

Distance = speed × time

## Notes

The book's example form is Figure 5-49. Problem 2 reuses this program.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtSpeed` | TextBox | Speed in miles per hour |
| `txtHours` | TextBox | Number of hours |
| `lstDistance` | ListBox | Shows one line per hour |
| `btnCalculate` | Button | Runs the calculation |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCalculate_Click`
- `btnExit_Click`

## Book sections this practises

- 5.1 The while Loop, 5.3 The for Loop
- 5.2 The ++ and -- Operators

## Where this comes back

for loops are how you step through arrays in chapter 7, the first part of ITEC 145's arrays unit.
