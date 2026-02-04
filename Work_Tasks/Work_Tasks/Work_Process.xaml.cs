using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Popups;
using static System.Net.WebRequestMethods;


namespace Work_Tasks
{
 
    public sealed partial class Work_Process : Page
    {
        private readonly HttpClient _http = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7203/")
        };

        public Work_Process()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadBuildingsAsync();
        }

        private async Task LoadBuildingsAsync()
        {
            var buildings = await _http.GetFromJsonAsync<List<BuildingDto>>("api/WorkTasks/items_building");
            
            building_location_1.ItemsSource = buildings;
            building_location_1.SelectedIndex = buildings?.Count > 0 ? 0 : -1;

            var locations = await _http.GetFromJsonAsync<List<LocationDto>>("api/Location/items_locations");

            building_location_2.ItemsSource = locations;
            building_location_2.SelectedIndex = locations?.Count > 0 ? 0 : -1;

            var locations2 = await _http.GetFromJsonAsync<List<Location2Dto>>("api/controller/items_location2");

            machine_name.ItemsSource = locations2;
            machine_name.SelectedIndex = locations2?.Count > 0 ? 0 : -1;

            var stateofworks = await _http.GetFromJsonAsync<List<StateofWorkDto>>("/api/controller/items_stateofwork");

            work_state.ItemsSource = stateofworks;
            work_state.SelectedIndex = stateofworks?.Count > 0 ? 0 : -1;

            var typeofproblems = await _http.GetFromJsonAsync<List<TypeofProblemDto>>("/api/TypeofProblem/items_typeofproblem");

            type_of_problem.ItemsSource = typeofproblems;
            type_of_problem.SelectedIndex = typeofproblems?.Count > 0 ? 0 : -1;

            var typeofworks = await _http.GetFromJsonAsync<List<TypeofWorkDto>>("/api/TypeofWork/items_typeofwork");

            type_of_work.ItemsSource = typeofworks;
            type_of_work.SelectedIndex = typeofworks?.Count > 0 ? 0 : -1;

            var workdates = await _http.GetFromJsonAsync<List<WorkDateDto>>("/api/WorkDate/items_workdate");

            user_state_dayofwork.ItemsSource = workdates;
            user_state_dayofwork.SelectedIndex = workdates?.Count > 0 ? 0 : -1;
        }

        public class BuildingDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }
        public class LocationDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }
        public class Location2Dto
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }
        public class StateofWorkDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }
        public class TypeofProblemDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }
        public class TypeofWorkDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }
        public class WorkDateDto
        {
            public int Id { get; set; }
            public string NameDate { get; set; } = "";
        }

        private void user_datetime1_DateChanged(CalendarDatePicker sender, CalendarDatePickerDateChangedEventArgs args)
        {
            if (sender.Date is null)
            {
                user_numberofweek.Text = "";
                return;
            }

            // CalendarDatePicker.Date is DateTimeOffset?
            DateTime date = sender.Date.Value.DateTime.Date;

            // ISO week number (Monday-based, week 1 is the week with the first Thursday)
            int week = ISOWeek.GetWeekOfYear(date);

            user_numberofweek.Text = week.ToString();
        }

        private void btn_save_work_click(object sender, RoutedEventArgs e)
        {
            btn_save_work.IsEnabled = false;
            SavingRing.Visibility = Visibility.Visible;
            SavingRing.IsActive = true;
            StatusText.Text = "កំពុងរក្សាទុក ............!";

            try
            {
                //var user_name = user_name 

            }
            catch (OperationCanceledException ex)
            {
                StatusText.Text = ex.Message;
            }catch(HttpRequestException ex)
            {
                StatusText.Text = ex.Message;
            }finally
            {
                SavingRing.IsActive = false;
                SavingRing.Visibility = Visibility.Collapsed;
                btn_save_work.IsEnabled = true;
            }

        }
    }
}
