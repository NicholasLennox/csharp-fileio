## Receipt Writer 🧾🧪 (Streams + File IO)

### Your task

Create a class `ReceiptWriter` with **one method**:

```csharp
public static void WriteReceipt(string folderPath, List<string> items, DateTime? date = null)
```

This method writes (appends) a receipt to a text file using **FileStream + StreamWriter**.

### You are given

A `List<string>` of **already formatted** item lines, for example:

* `"Milk: 25.00"`
* `"Bread: 30.00"`
* `"Eggs: 45.50"`

You do not change the formatting of these lines.
You **must** calculate the total by extracting the number after `:`.

### Where to write

1. Ensure the folder exists:

* Example folder: `"receipts"`

2. Pick the date:

* If `date` is `null`, use `DateTime.Today`
* Otherwise use the provided `date`

3. File name:

* One file per day, named:

`YYYY-MM-DD.txt`

Hint: `someDate.ToString("yyyy-MM-dd")`

So the full path becomes something like:

`receipts/2026-02-24.txt`

### What to write (append)

Append this block to the file:

* `RECEIPT (YYYY-MM-DD)`
* each item on its own line
* `TOTAL: <sum>`

Important:

* Running multiple times on the **same day** should append to the same file (do not overwrite).
* A **different day** should create/append to a different file (because the filename changes).

Hint: use `FileMode.Append`.

### Example receipt block

```
RECEIPT (2026-02-24)
Milk: 25.00
Bread: 30.00
TOTAL: 55.00
```
