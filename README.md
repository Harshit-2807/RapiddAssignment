# RapiddAssignment

This project fetches employee time entry data from a remote API, calculates the total work time for each employee, and generates both a **HTML report** and a **pie chart visualization** representing the total hours worked by employees.

---

## 📋 Features

* Fetches employee time data from a remote API (JSON format).
* Calculates total work duration for each employee.
* Highlights employees who worked **less than 100 hours** in red.
* Generates:

  * **HTML Report** with a formatted table.
  * **Pie Chart** (PNG) showing work time distribution.
* Saves both reports in the `output` directory.

---

## 🧠 How It Works

1. **Fetch Data:**
   Uses `HttpClient` to make a GET request to the API endpoint defined in `_apiUrl`.

2. **Compute Work Time:**

   * For each employee, calculates total seconds worked as:

     ```
     (EndTimeUtc - StartTimeUtc).TotalSeconds
     ```
   * Aggregates total work time per employee in a dictionary.

3. **Sort Data:**
   The employees are sorted by their total work time (ascending order).

4. **Generate Reports:**

   * **HTML Report:** Displays name and total hours worked in a table.
   * **Pie Chart:** Visualizes each employee’s share of total work time.

---

## 📁 Output Files

All generated files are saved inside the `/output` directory.

| File Type | Description             | Example Filename             |
| --------- | ----------------------- | ---------------------------- |
| `.html`   | Employee work report    | `rapidd-16102025123045.html` |
| `.png`    | Pie chart visualization | `rapidd-16102025123045.png`  |

---

## 🧩 Project Structure

```
RapiddAssignment/
│
├── Program.cs          # Main C# logic
├── EmployeeData.cs     # Model for employee data
└── output/             # Folder for generated HTML and PNG files
```

---

## ⚙️ Requirements

* **.NET 8.0 SDK or higher**
* **System.Drawing.Common** (for chart generation)

To install System.Drawing.Common:

```bash
dotnet add package System.Drawing.Common
```

---

## 🚀 How to Run

1. **Clone or Copy** the project folder.
2. **Build the project:**

   ```bash
   dotnet build
   ```
3. **Run the executable:**

   ```bash
   dotnet run
   ```
4. Check the `output` folder for generated HTML and PNG files.

---

## 🧾 Example Output

**HTML Report:**

| Name       | Total Hours Worked     |
| ---------- | ---------------------- |
| John Doe   | 120.5                  |
| Jane Smith | 95.3 (Highlighted Red) |

**Pie Chart:**
Displays a color-coded distribution of employees' total work hours.

---

## 🧑‍💻 Code Overview

| Method                   | Description                                                |
| ------------------------ | ---------------------------------------------------------- |
| `Main()`                 | Entry point; calls all other methods.                      |
| `GetEmployeesWorkTime()` | Fetches data from API, computes and sorts total work time. |
| `GenerateHtml()`         | Builds an HTML string for the employee report.             |
| `GeneratePieChart()`     | Creates and saves a pie chart image.                       |

---

## 🧰 Technologies Used

* **C# (.NET 9.0)**
* **System.Net.Http** for API requests
* **System.Text.Json** for JSON deserialization
* **System.Drawing** for chart rendering

---
