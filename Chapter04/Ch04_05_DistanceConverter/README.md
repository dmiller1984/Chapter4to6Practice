# Chapter 4, Problem 5: Distance Converter

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 267. Read the full problem in the book; this is a short summary.

## What it should do

Converts a distance between inches, feet and yards. The user types a distance, picks the unit it's in from one ListBox and the unit to convert to from another, then clicks Convert. If both units are the same, the answer is the number that was entered.

## Numbers you'll need

- 1 yard = 3 feet
- 1 foot = 12 inches

## Notes

The book's example form is Figure 4-35. Both ListBoxes already contain Inches, Feet and Yards.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtDistance` | TextBox | The distance to convert |
| `lstFrom` | ListBox | Unit converting from |
| `lstTo` | ListBox | Unit converting to |
| `lblResult` | Label (output) | Shows the converted distance |
| `btnConvert` | Button | Does the conversion |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnConvert_Click`
- `btnExit_Click`

## Book sections this practises

- 4.3 Nested Decision Structures
- 4.7 TryParse
- 4.11 Introduction to List Boxes

## Where this comes back

ListBox `SelectedIndex` and `SelectedItem` come back all through chapter 5 and in ITEC 145.
