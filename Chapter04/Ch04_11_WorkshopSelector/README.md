# Chapter 4, Problem 11: Workshop Selector

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 268. Read the full problem in the book; this is a short summary.

## What it should do

The user picks a workshop from one ListBox and a location from another, then clicks Calculate. Show the registration fee, the lodging cost (lodging per day × number of days) and the total.

## Numbers you'll need

| Workshop | Days | Registration fee |
|---|---|---|
| Handling Stress | 3 | $1,000 |
| Time Management | 3 | $800 |
| Supervision Skills | 3 | $1,500 |
| Negotiation | 5 | $1,300 |
| How to Interview | 1 | $500 |

| Location | Lodging per day |
|---|---|
| Austin | $150 |
| Chicago | $225 |
| Dallas | $175 |
| Orlando | $300 |
| Phoenix | $175 |
| Raleigh | $150 |

Example: Supervision Skills in Orlando = $1,500 registration + ($300 × 3 days) = $2,400 total.

## Notes

Both ListBoxes already contain the workshop and location names, in the order of the tables.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `lstWorkshops` | ListBox | Workshop choice |
| `lstLocations` | ListBox | Location choice |
| `lblRegistration` | Label (output) | Shows the registration fee |
| `lblLodging` | Label (output) | Shows the lodging cost |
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

- 4.10 The switch Statement
- 4.11 Introduction to List Boxes

## Where this comes back

Picking from a ListBox by `SelectedIndex` comes back in chapter 7 (arrays), the start of ITEC 145's arrays unit.
