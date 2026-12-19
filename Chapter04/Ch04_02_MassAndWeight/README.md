# Chapter 4, Problem 2: Mass and Weight

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 266. Read the full problem in the book; this is a short summary.

## What it should do

The user enters an object's mass in kilograms. Clicking Calculate shows its weight in Newtons (weight = mass × 9.8). If the weight is over 1,000 Newtons, also show a message that it's too heavy. If it's under 10 Newtons, show a message that it's too light.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtMass` | TextBox | Where the user types the mass |
| `lblWeight` | Label (output) | Shows the weight |
| `lblMessage` | Label (output) | Shows "too heavy" or "too light" when needed |
| `btnCalculate` | Button | Runs the calculation |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCalculate_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 4.1–4.3 if, if-else, if-else-if
- 4.7 TryParse
- 4.8 Input Validation

## Where this comes back

TryParse and input validation come back in every chapter after this and in ITEC 145; every program that reads a TextBox needs them.
