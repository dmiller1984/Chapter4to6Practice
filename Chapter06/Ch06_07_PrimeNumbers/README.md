# Chapter 6, Problem 7: Prime Numbers

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 6 Programming Problems, starts on page 388. Read the full problem in the book; this is a short summary.

## What it should do

The user enters a number. Clicking Check says whether it's prime (only divisible by 1 and itself).

## Methods the book asks for

You write these yourself. The names come from the book.

- `IsPrime` (bool): receives an integer, returns true if it's prime, false if not

## Notes

The book's tip: `%` gives the remainder, so `num1 % num2` is 0 when num1 divides evenly by num2.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtNumber` | TextBox | The number to check |
| `lblResult` | Label (output) | Says prime or not prime |
| `btnCheck` | Button | Checks the number |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCheck_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 6.3 Passing Arguments to Methods, 6.5 Value-Returning Methods
- 5.1 The while Loop, 5.3 The for Loop

## Where this comes back

Problem 8 reuses `IsPrime`. Methods are the first topic of ITEC 145. Every program there is built from methods like this one.
