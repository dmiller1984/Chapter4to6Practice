# Chapter 5, Problem 11: Factorial

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 338. Read the full problem in the book; this is a short summary.

## What it should do

The user enters a whole number 0 or higher. Clicking Calculate uses a loop to work out its factorial (n! = 1 × 2 × … × n) and shows it.

## Numbers you'll need

- 4! = 24
- 7! = 5,040
- 0! = 1

## Notes

Factorials get big fast; an `int` overflows after 12!. Try `long` or `double`.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtNumber` | TextBox | The number |
| `lblFactorial` | Label (output) | Shows the factorial |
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
- 4.7 TryParse
- 4.8 Input Validation

## Where this comes back

for loops are how you step through arrays in chapter 7, the first part of ITEC 145's arrays unit.
