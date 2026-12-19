# Chapter 6, Problem 1: Retail Price Calculator

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 6 Programming Problems, starts on page 386. Read the full problem in the book; this is a short summary.

## What it should do

The user enters an item's wholesale cost and its markup percentage. Clicking Calculate shows the retail price. Example: $5.00 at 100% markup is $10.00; at 50% it's $7.50.

## Methods the book asks for

You write these yourself. The names come from the book.

- `CalculateRetail`: receives the wholesale cost and markup percentage, returns the retail price

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtWholesale` | TextBox | Wholesale cost |
| `txtMarkup` | TextBox | Markup percentage, for example 50 |
| `lblRetail` | Label (output) | Shows the retail price |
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
