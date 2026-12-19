# Chapter 5, Problem 2: Distance File

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 336. Read the full problem in the book; this is a short summary.

## What it should do

Same as problem 1, but write the hour-by-hour distances to a text file instead of a ListBox. Then open the file in Notepad to check it.

## Notes

This form has no ListBox. `lblStatus` can tell the user the file was saved.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtSpeed` | TextBox | Speed in miles per hour |
| `txtHours` | TextBox | Number of hours |
| `lblStatus` | Label (output) | Says when the file is written |
| `btnWriteFile` | Button | Writes the distances to a file |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnWriteFile_Click`
- `btnExit_Click`

## Book sections this practises

- 5.1 The while Loop, 5.3 The for Loop
- 5.5 Using Files for Data Storage

## Where this comes back

Files come back in ITEC 145 (the files unit after arrays and lists), where you'll read and write lists of data.
