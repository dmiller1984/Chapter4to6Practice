# Chapter 4, Problem 10: Restaurant Selector

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 4 Programming Problems, starts on page 268. Read the full problem in the book; this is a short summary.

## What it should do

The user checks which dietary needs their group has (vegetarian, vegan, gluten-free). Clicking Show Restaurants lists only the restaurants that can serve everyone.

## Numbers you'll need

| Restaurant | Vegetarian | Vegan | Gluten-free |
|---|---|---|---|
| Joe's Gourmet Burgers | No | No | No |
| Main Street Pizza Company | Yes | No | Yes |
| Corner Café | Yes | Yes | Yes |
| Mama's Fine Italian | Yes | No | No |
| The Chef's Kitchen | Yes | Yes | Yes |

## Notes

The book's example form is Figure 4-36.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `chkVegetarian` | CheckBox | Someone is vegetarian |
| `chkVegan` | CheckBox | Someone is vegan |
| `chkGlutenFree` | CheckBox | Someone is gluten-free |
| `lstRestaurants` | ListBox | Shows the restaurants that fit |
| `btnShow` | Button | Fills the list |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnShow_Click`
- `btnExit_Click`

## Book sections this practises

- 4.4 Logical Operators
- 4.9 Radio Buttons and Check Boxes
- 4.11 Introduction to List Boxes

## Where this comes back

Adding to a ListBox with `Items.Add` and clearing it with `Items.Clear` is used in almost every chapter 5 problem.
