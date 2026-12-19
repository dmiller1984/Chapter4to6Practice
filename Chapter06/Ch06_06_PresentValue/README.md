# Chapter 6, Problem 6: Present Value

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 6 Programming Problems, starts on page 388. Read the full problem in the book; this is a short summary.

## What it should do

Works out how much to deposit today to reach a future amount. The user enters the future value, the annual interest rate and the number of years, and can try different values. Clicking Calculate shows the present value.

## Numbers you'll need

P = F ÷ (1 + r)ⁿ, where F is the future value, r the annual rate (as a decimal) and n the number of years

## Methods the book asks for

You write these yourself. The names come from the book.

- `PresentValue`: receives the future value, annual interest rate and number of years, returns the present value

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtFutureValue` | TextBox | Future value, for example 10000 |
| `txtRate` | TextBox | Interest rate as a percentage |
| `txtYears` | TextBox | Years |
| `lblPresentValue` | Label (output) | Shows the present value |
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

Methods are the first topic of ITEC 145. Every program there is built from methods like this one.
