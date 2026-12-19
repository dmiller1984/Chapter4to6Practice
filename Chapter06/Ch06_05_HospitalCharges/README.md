# Chapter 6, Problem 5: Hospital Charges

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 6 Programming Problems, starts on page 388. Read the full problem in the book; this is a short summary.

## What it should do

Works out the total cost of a hospital stay. The base charge is $350 a day. The user enters the days spent plus the medication, surgical, lab and physical rehab charges. Clicking Calculate shows the total.

## Methods the book asks for

You write these yourself. The names come from the book.

- `CalcStayCharges`: returns $350 × the number of days
- `CalcMiscCharges`: returns medication + surgical + lab + rehab
- `CalcTotalCharges`: returns the total

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtDays` | TextBox | Number of days |
| `txtMedication` | TextBox | Medication |
| `txtSurgical` | TextBox | Surgical |
| `txtLab` | TextBox | Lab fees |
| `txtRehab` | TextBox | Physical rehab |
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

- 6.3 Passing Arguments to Methods, 6.5 Value-Returning Methods
- 4.7 TryParse
- 4.8 Input Validation

## Where this comes back

Methods are the first topic of ITEC 145. Every program there is built from methods like this one.
