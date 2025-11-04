using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using WeatherChecker;

namespace WeatherChecker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string city = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(city))
            {
                MessageBox.Show("Please enter a location.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var currentWeather = await WeatherChecker.GetCurrentWeather(city);
                var forecast = await WeatherChecker.Get5DayForecast(city);

                // Parse current weather
                string locationName = currentWeather["name"]?.ToString();
                string weatherDescription = currentWeather["weather"]?[0]?["description"]?.ToString();
                string temperature = currentWeather["main"]?["temp"]?.ToString();
                string dateTime = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm");

                // Show current weather
                textBox1.Text = $"{locationName}";
                textBox2.Text = $"{weatherDescription}";
                textBox3.Text = $"{temperature} °C";
                textBox4.Text = $"{dateTime}";

                // Get one forecast per day (choose 12:00 PM entries)
                var dailyForecasts = forecast["list"]
                    .Where(item => item["dt_txt"].ToString().Contains("12:00:00"))
                    .Take(5)
                    .Select(item => item["weather"]?[0]?["description"]?.ToString())
                    .ToList();

                // Assign forecasts to textboxes
                if (dailyForecasts.Count >= 5)
                {
                    textBox5.Text = dailyForecasts[0];
                    textBox6.Text = dailyForecasts[1];
                    textBox7.Text = dailyForecasts[2];
                    textBox8.Text = dailyForecasts[3];
                    textBox9.Text = dailyForecasts[4];
                }
                else
                {
                    MessageBox.Show("Not enough forecast data available.", "Forecast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to get weather data.\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
