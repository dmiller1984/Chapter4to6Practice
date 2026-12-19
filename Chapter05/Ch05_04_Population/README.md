# Chapter 5, Problem 4: Population

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 336. Read the full problem in the book; this is a short summary.

## What it should do

Predicts the size of a population of organisms. The user enters the starting number, the average daily increase as a percentage, and the number of days. Clicking Calculate lists the day number and approximate population for each day.

## Numbers you'll need

Example: start 2, increase 30%, 10 days gives day 1 = 2, day 2 = 2.6, day 3 = 3.38, … day 10 ≈ 21.209.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtStart` | TextBox | Starting number |
| `txtIncrease` | TextBox | Daily increase as a percentage |
| `txtDays` | TextBox | Number of days |
| `lstPopulation` | ListBox | Shows day and population |
| `btnCalculate` | Button | Runs the calculation |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCalculate_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 5.1 The while Loop, 5.3 The for Loop

## Where this comes back

for loops are how you step through arrays in chapter 7, the first part of ITEC 145's arrays unit.
