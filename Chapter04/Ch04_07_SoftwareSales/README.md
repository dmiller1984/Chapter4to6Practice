# Chapter 4, Problem 7: Software Sales

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 267. Read the full problem in the book; this is a short summary.

## What it should do

A software package sells for $99, with a discount for buying in quantity. The user enters the number of packages. Clicking Calculate shows the discount amount (if any) and the total after the discount.

## Numbers you'll need

| Quantity | Discount |
|---|---|
| 10–19 | 20% |
| 20–49 | 30% |
| 50–99 | 40% |
| 100 or more | 50% |

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtPackages` | TextBox | Number of packages |
| `lblDiscount` | Label (output) | Shows the discount amount |
| `lblTotal` | Label (output) | Shows the total |
| `btnCalculate` | Button | Runs the calculation |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCalculate_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 4.2 if-else-if
- 4.4 Logical Operators
- 4.7 TryParse
- 4.8 Input Validation

## Where this comes back

Showing money with `ToString("c")` is used again in chapter 6 problems 1, 4 and 5.
