# Pseudocode

Exercises from German IHK final exams (Abschlussprüfung) for IT professionals, where the solution has to be written as **pseudocode**. The task sheets are kept as PDFs in [tasks/](tasks/). Each task is additionally translated into runnable C# so the logic can be tested.

## Repository Structure

```
Pseudocode/
├── Program.cs        # Entry point – calls the Run() method of the selected task
├── Pseudocode.csproj # .NET 10 console project (nullable + implicit usings enabled)
├── A1.cs             # Task 1 – Check digit (wine trade)
├── A2.cs             # Task 2 – Public transport delays
├── A3.cs             # Task 3 – Equipment availability
├── A4.cs             # Task 4 – Log file error report
├── A5.cs             # Task 5 – Time tracking list
├── A6.cs             # Task 6 – Park visitors
├── A7.cs             # Task 7 – Truck load list
├── A8.cs             # Task 8 – Quote creation
└── tasks/            # Original task sheets (PDF, German), A1–A8
```

## Tasks

| # | Task sheet | Topic | Core idea | C# |
|---|-----------|-------|-----------|----|
| A1 | `A1_Pruefziffer_Weinhandel.pdf` | Check digit | Weighted sum of 9 digits (weights alternate 1 and 3), result modulo 10 | [A1.cs](A1.cs) |
| A2 | `A2_Nahverkehr_Verspaetungen.pdf` | Delays in public transport | Compare consecutive departures on the same day and count stops where the delay grows by more than 2 | [A2.cs](A2.cs) |
| A3 | `A3_Geraeteverfuegbarkeit.pdf` | Equipment availability | Find the first device of a type with no booking overlapping the requested rental period | [A3.cs](A3.cs) |
| A4 | `A4_Logdatei_Fehlerreport.pdf` | Log file error report | Count out-of-tolerance measurements per measurement type and print one report per day | [A4.cs](A4.cs) |
| A5 | `A5_Zeiterfassungsliste.pdf` | Time tracking list | Monthly attendance list per employee | [A5.cs](A5.cs) |
| A6 | `A6_Parkbesucher.pdf` | Park visitors | Visitors present per day and opening hour | [A6.cs](A6.cs) |
| A7 | `A7_Ladungsliste_LKW.pdf` | Truck load list | Assign pallets to up to 10 trucks | [A7.cs](A7.cs) |
| A8 | `A8_Angebotserstellung.pdf` | Quote creation | Cheapest route with the better of two discounts | [A8.cs](A8.cs) |

### Task details

**A1 – Check digit (wine trade).** Computes a check digit from 9 digits. Digits at even positions are weighted 1, digits at odd positions are weighted 3, and the weighted sum modulo 10 is the result.

**A2 – Public transport delays.** Departure records hold date, stop number, planned departure and actual departure. For two consecutive records on the same date, the difference between the actual interval and the planned interval is the delay gained. If it exceeds 2, the count for that stop is incremented.

**A3 – Equipment availability.** For a device type, a rental start and a rental duration, the method returns the ID of the first free device, or 0 if none is free. A booking collides when `vonDat <= entleihEnde && bisDat >= entleihBeginn`.

**A4 – Log file error report.** Measurements are sorted by date. The deviation is `|istWert - sollWert| * 100 / sollWert`. If it exceeds `maxToleranz`, the error counter of that measurement type is increased. A new day is detected when the date differs from the previous entry, and the finished day is printed. The last day has no following entry, so it is printed after the loop.

**A5 – Time tracking list** (IHK Winter 2019/20). The method `erzeugeListe` builds a monthly attendance list for one employee from the table `zeiten` (columns: day, hour, minute, sorted by day and time).
- Two bookings on a day: print arrival, departure and the attendance time.
- One booking: print it as arrival, attendance 00:00 and the note "Buchung fehlt".
- No booking: attendance 00:00 and the note "nicht anwesend".
- The footer shows the sum of all attendance times.

The outer loop runs over every day of the month (not over the table), because days without bookings also get a row. Times are easiest to compare and subtract in minutes. Given helpers: `tageImMonat`, `schreibeKopf`, `schreibeZeile` (missing times as `-1`, attendance in minutes), `schreibeFuss`.

**A6 – Park visitors** (IHK Sommer 2023). The function `countVisitors(entry : ComeLeave[]) : Integer[][]` returns, for every day of a month and every opening hour (9:00 to 18:59), the number of people in the park. Rows are days, columns are hours.
- Entry (`comeInOut = 0`): a group ticket with `noPeople` persons is counted from the hour of entry onward.
- Exit (`comeInOut = 1`): each person leaves individually, and the count is corrected only for the following hours.
- Class `ComeLeave` has `date`, `comeInOut` and `noPeople`. `Date` offers `getDay()`, `getHour()` and `getDaysOfMonth()`.

**A7 – Truck load list** (IHK Sommer 2015, 2nd step). The method `erstelleLadungsliste(ladungsliste, nutzlast_kg, maxAnzahl_Palette)` assigns each pallet to a truck and writes the truck number (1 to 10) into the second column of `ladungsliste`. Columns are weight in kg, truck number (0 = unassigned) and pallet number.
- A truck is loaded until either its payload or its maximum pallet count would be exceeded.
- When a truck is full, the next truck is used, up to 10 trucks. Remaining pallets are not loaded.

**A8 – Quote creation** (IHK Sommer 2015, 3rd step). The method `ErstelleAngebot` returns a new `Angebot` object.
- For the start, destination and shipping date, `GetRouten` returns zero, one or several routes. Each route consists of one or more legs (`Strecke`) with a price.
- The route with the lowest total price (sum of leg prices) is offered.
- Two discounts exist: by weight and by customer. Only the one that is better for the customer is granted.
- Available helpers: `ErzeugeAngebotsnummer`, `GetRouten`, `GetPreisOhneRabatt`, `GetGewichtsRabattInProzent`, `GetKundenRabattInProzent`.

## Requirements

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) or newer (only for the C# solutions)

## Running

Select the task to execute in [Program.cs](Program.cs):

```csharp
class Program
{
    static void Main()
    {
        A4.Run();   // change to A1.Run(), A2.Run(), ... A8.Run()
    }
}
```

Then build and run from the project folder:

```bash
dotnet run
```

## Adding a New Task

1. Create `A<n>.cs` with a `public static class A<n>` containing the solution and a `Run()` method with sample data.
2. Call `A<n>.Run()` from `Program.cs`.
3. Keep identifiers from the original pseudocode (German names such as `istWert`, `sollWert`, `tagesProtokoll`) so the code stays easy to compare with the task sheet.