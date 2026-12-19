# Chapter 5, Problem 12: Random Number File Writer

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 338. Read the full problem in the book; this is a short summary.

## What it should do

The user enters how many random numbers to make. Clicking Save opens a Save dialog to pick a file name and location, then writes that many random numbers (1 to 100) to the file, one per line.

## Notes

`saveFile` is a SaveFileDialog. It doesn't show on the form; it's in the tray under the form in the Designer. Problem 13 reads the file this one writes.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtCount` | TextBox | How many numbers to write |
| `lblStatus` | Label (output) | Says when the file is saved |
| `saveFile` | SaveFileDialog | Lets the user pick the file name and folder |
| `btnSave` | Button | Picks a file and writes the numbers |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnSave_Click`
- `btnExit_Click`

## Book sections this practises

- 5.1 The while Loop, 5.3 The for Loop
- 5.5 Using Files for Data Storage
- 5.6 The OpenFileDialog and SaveFileDialog Controls
- 5.7 Random Numbers

## Where this comes back

Files come back in ITEC 145 (the files unit after arrays and lists), where you'll read and write lists of data.
