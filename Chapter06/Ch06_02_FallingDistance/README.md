# Chapter 6, Problem 2: Falling Distance

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 6 Programming Problems, starts on page 386. Read the full problem in the book; this is a short summary.

## What it should do

The user enters how many seconds an object has been falling. Clicking Calculate shows how far it fell, in metres.

## Numbers you'll need

d = ½ × g × t², where g = 9.8 and t is the time in seconds

## Methods the book asks for

You write these yourself. The names come from the book.

- `FallingDistance`: receives the falling time in seconds, returns the distance in metres

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtTime` | TextBox | Time in seconds |
| `lblDistance` | Label (output) | Shows the distance |
| `btnCalculate` | Button | Runs the calculation |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCalculate_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 6.3 Passing Arguments to Methods, 6.5 Value-Returning Methods
- 4.7 TryParse

## Where this comes back

`Math.Pow` (or t × t) for squaring is used again in problem 3. Methods are the first topic of ITEC 145. Every program there is built from methods like this one.
