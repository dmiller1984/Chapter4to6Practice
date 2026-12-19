# Chapter 5, Problem 3: Celsius to Fahrenheit Table

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 336. Read the full problem in the book; this is a short summary.

## What it should do

Clicking Display uses a loop to list the Celsius temperatures 0 through 20 and the Fahrenheit temperature for each.

## Numbers you'll need

F = 9/5 × C + 32 (watch out: in C#, `9 / 5` with whole numbers is 1, not 1.8)

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `lstTable` | ListBox | Shows the table |
| `btnDisplay` | Button | Fills the table |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnDisplay_Click`
- `btnExit_Click`

## Book sections this practises

- 5.1 The while Loop, 5.3 The for Loop

## Where this comes back

for loops are how you step through arrays in chapter 7, the first part of ITEC 145's arrays unit.
