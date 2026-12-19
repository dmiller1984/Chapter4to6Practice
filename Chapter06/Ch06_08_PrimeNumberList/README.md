# Chapter 6, Problem 8: Prime Number List

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 6 Programming Problems, starts on page 389. Read the full problem in the book; this is a short summary.

## What it should do

Clicking Display uses a loop that calls `IsPrime` to list every prime number from 1 to 100.

## Methods the book asks for

You write these yourself. The names come from the book.

- `IsPrime` (bool): the same method as problem 7

## Notes

Copy your `IsPrime` method over from problem 7.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `lstPrimes` | ListBox | Shows the primes |
| `btnDisplay` | Button | Fills the list |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnDisplay_Click`
- `btnExit_Click`

## Book sections this practises

- 6.3 Passing Arguments to Methods, 6.5 Value-Returning Methods
- 5.1 The while Loop, 5.3 The for Loop

## Where this comes back

Methods are the first topic of ITEC 145. Every program there is built from methods like this one.
