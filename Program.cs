// ///////////////////////////////////////////////////////////////////////////////////////////////////////
//
//
// All rights reserved by OneBanc
//
//
// (c) Copyright 2025 OneBanc Technologies Pvt. Ltd.
//
//
// ////////////////////////////////////////////////////////////////////////////////////////////////////////

using System.Drawing;
using System.Drawing.Imaging;
using System.Text.Json;

namespace RapiddAssignment
{
	public class Program
	{
		private static readonly string _apiUrl = "https://rc-vault-fap-live-1.azurewebsites.net/api/gettimeentries?code=vO17RnE8vuzXzPJo5eaLLjXjmRW07law99QTD90zat9FfOQJKKUcgQ==";
		private static List<KeyValuePair<string, long>> _orderedEmployeeMap = new List<KeyValuePair<string, long>>();
		private static double _totalWorkTime = 0.0;
		public static void Main()
		{
			GetEmployeesWorkTime();
			string html = GenerateHtml();
			string filePath = $"../../../output/rapidd-{DateTime.Now:ddMMyyyyhhmmss}.html";
			try
			{
				File.WriteAllText(filePath, html);
				Console.WriteLine("Successfully created HTML file: " + filePath);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error occurred while creating file: " + ex.Message);
			}

			string imageFilePath = $"../../../output/rapidd-{DateTime.Now:ddMMyyyyhhmmss}.png";
			try
			{
				GeneratePieChart(imageFilePath);
				Console.WriteLine("Successfully created Pie chart: " + imageFilePath);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error occurred while creating file: " + ex.Message);
			}
		}

		private static void GetEmployeesWorkTime()
		{
			IList<EmployeeData> employees;
			Dictionary<string, long> employeeWorkTimeMap = new Dictionary<string, long>();
			HttpClient client = new HttpClient();
			HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, _apiUrl);
			HttpResponseMessage response = client.Send(request);
			string responseJson = response.Content.ReadAsStringAsync().Result;
			if (response.IsSuccessStatusCode)
			{
				employees = JsonSerializer.Deserialize<IList<EmployeeData>>(responseJson);

				foreach (EmployeeData employee in employees)
				{
					if (string.IsNullOrEmpty(employee.EmployeeName))
						continue;
					long workTime = (long)(employee.EndTimeUtc - employee.StarTimeUtc).TotalSeconds;
					_totalWorkTime += workTime;
					employeeWorkTimeMap[employee.EmployeeName] = employeeWorkTimeMap.TryGetValue(employee.EmployeeName, out long seconds) ? seconds + workTime : workTime;
				}
				_orderedEmployeeMap = employeeWorkTimeMap.OrderBy(e => e.Value).ToList();
			}
			else
				Console.WriteLine("Failed to get employees data from server: " + responseJson);
		}

		private static string GenerateHtml()
		{
			string html = "<html><head><title>Employee Hours</title>" +
					  "<style>" +
					  "table { border-collapse: collapse; width: 60%; margin: 30px auto; font-family: Arial; }" +
					  "th, td { border: 1px solid #ccc; padding: 10px; text-align: center; }" +
					  "th { background-color: #f2f2f2; }" +
					  ".low-hours { background-color: #ffcccc; }" +
					  "</style></head><body>" +
					  "<h2 style='text-align:center;'>Employee Total Hours Worked</h2>" +
					  "<table><tr><th>Name</th><th>Total Hours Worked</th></tr>";

			foreach (KeyValuePair<string, long> emp in _orderedEmployeeMap)
			{
				double workHours = emp.Value / 3600.0;
				string rowClass = workHours < 100 ? " class='low-hours'" : "";
				html += "<tr" + rowClass + "><td>" + emp.Key + "</td><td>" + workHours.ToString("F2") + "</td></tr>";
			}

			html += "</table></body></html>";
			return html;
		}

		private static void GeneratePieChart(string outputPath)
		{
			int width = 800;
			int height = 600;
			Bitmap bitmap = new Bitmap(width, height);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.Clear(Color.White);

			float startAngle = 0f;
			Random random = new Random();
			Font font = new Font("Arial", 10);
			int legendY = 20;

			foreach (KeyValuePair<string, long> emp in _orderedEmployeeMap)
			{
				double percentage = emp.Value / _totalWorkTime;
				float sweepAngle = (float)(percentage * 360.0);

				Color color = Color.FromArgb(
					random.Next(70, 255),
					random.Next(70, 255),
					random.Next(70, 255));

				graphics.FillPie(new SolidBrush(color), 100, 100, 400, 400, startAngle, sweepAngle);
				graphics.DrawPie(Pens.Black, 100, 100, 400, 400, startAngle, sweepAngle);

				// Draw legend
				graphics.FillRectangle(new SolidBrush(color), 530, legendY, 20, 20);
				string label = emp.Key + " (" + (percentage * 100).ToString("F1") + "%)";
				graphics.DrawString(label, font, Brushes.Black, 560, legendY);
				legendY += 25;

				startAngle += sweepAngle;
			}

			bitmap.Save(outputPath, ImageFormat.Png);
			graphics.Dispose();
			bitmap.Dispose();
		}
	}

	public class EmployeeData
	{
		public string Id { get; set; }
		public string EmployeeName { get; set; }
		public DateTime StarTimeUtc { get; set; }
		public DateTime EndTimeUtc { get; set; }
		public string EntryNotes { get; set; }
		public string DeletedOn { get; set; }

	}
}
