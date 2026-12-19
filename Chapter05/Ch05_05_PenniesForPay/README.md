# Chapter 5, Problem 5: Pennies for Pay

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 337. Read the full problem in the book; this is a short summary.

## What it should do

Susan earns 1 penny on day 1, 2 pennies on day 2, 4 on day 3, doubling every day. The user enters the number of days worked. Clicking Calculate shows her total pay.

## Notes

The ListBox is there if you want to show each day's pay too; the problem only asks for the total.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtDays` | TextBox | Number of days |
| `lstDailyPay` | ListBox | Optional: each day's pay |
| `lblTotalPay` | Label (output) | Shows the total pay |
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
