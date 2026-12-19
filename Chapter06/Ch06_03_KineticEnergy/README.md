# Chapter 6, Problem 3: Kinetic Energy

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 6 Programming Problems, starts on page 387. Read the full problem in the book; this is a short summary.

## What it should do

The user enters an object's mass (kilograms) and velocity (metres per second). Clicking Calculate shows its kinetic energy.

## Numbers you'll need

KE = ½ × m × v²

## Methods the book asks for

You write these yourself. The names come from the book.

- `KineticEnergy`: receives the mass and velocity, returns the kinetic energy

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtMass` | TextBox | Mass in kilograms |
| `txtVelocity` | TextBox | Velocity in metres per second |
| `lblEnergy` | Label (output) | Shows the kinetic energy |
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
