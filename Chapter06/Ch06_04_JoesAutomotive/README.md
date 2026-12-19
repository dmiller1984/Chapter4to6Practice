# Chapter 6, Problem 4: Joe's Automotive

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 6 Programming Problems, starts on page 387. Read the full problem in the book; this is a short summary.

## What it should do

The user checks the routine services done and enters the parts cost and labour hours for other work. Clicking Calculate fills in the Summary: service and labour, parts, tax on parts, and total. Clear empties everything.

## Numbers you'll need

| Service | Price |
|---|---|
| Oil change | $50 |
| Lube job | $40 |
| Radiator flush | $100 |
| Transmission flush | $120 |
| Inspection | $35 |
| Muffler replacement | $150 |
| Tire rotation | $25 |

Labour for nonroutine work: $75 per hour.

## Methods the book asks for

You write these yourself. The names come from the book.

- `OilChangeCharges`, `LubeCharges`, `RadiatorFlushCharges`, `TransmissionFlushCharges`, `InspectionCharges`, `MufflerCharges`, `TireRotationCharges`: each returns that service's charge if its box is checked
- `PartsCharges`, `LaborCharges`, `TaxCharges`, `TotalCharges`: each returns that amount
- `ClearForm` (void): clears the check boxes, the parts and labour boxes, and the Summary labels

## Notes

The book's example form is Figure 6-31. The problem doesn't give a tax rate for parts, so pick one and put it in a named constant so it's easy to change.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `chkOilChange` | CheckBox | Oil change |
| `chkLubeJob` | CheckBox | Lube job |
| `chkRadiatorFlush` | CheckBox | Radiator flush |
| `chkTransmissionFlush` | CheckBox | Transmission flush |
| `chkInspection` | CheckBox | Inspection |
| `chkMuffler` | CheckBox | Muffler replacement |
| `chkTireRotation` | CheckBox | Tire rotation |
| `txtParts` | TextBox | Cost of parts |
| `txtLabor` | TextBox | Labour hours |
| `lblServiceLabor` | Label (output) | Shows services + labour |
| `lblPartsTotal` | Label (output) | Shows parts |
| `lblTax` | Label (output) | Shows tax on parts |
| `lblTotalFees` | Label (output) | Shows the total |
| `btnCalculate` | Button | Runs the calculation |
| `btnClear` | Button | Clears the inputs and results |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnCalculate_Click`
- `btnClear_Click`
- `btnExit_Click`

## Book sections this practises

- 6.2 void Methods
- 6.3 Passing Arguments to Methods, 6.5 Value-Returning Methods
- 4.9 Radio Buttons and Check Boxes
- 4.7 TryParse

## Where this comes back

Methods are the first topic of ITEC 145. Every program there is built from methods like this one.
