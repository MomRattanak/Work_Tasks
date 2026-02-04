using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;



namespace Work_Tasks
{
 
    public sealed partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
        }

       

        private async void TestSql_Click(object sender, RoutedEventArgs e)
        {
            ResultText.Text = "Testing connection...";

            // Change this to match your SQL Server:
            //var cs = "Server=localhost;Database=Work_tasks;Trusted_Connection=True;TrustServerCertificate=True;";
            var cs = "Server=.;Database=Work_tasks;User Id=sa;Password=123;TrustServerCertificate=True;";

            try
            {
                await using var conn = new SqlConnection(cs);
                await conn.OpenAsync();

                // Optional: run a tiny query to confirm the DB is usable
                await using var cmd = new SqlCommand("SELECT 1", conn);
                var value = await cmd.ExecuteScalarAsync();

                ResultText.Text = $"✅ Connected! SELECT 1 returned: {value}";
            }
            catch (Exception ex)
            {
                ResultText.Text = $"❌ Connection failed:\n{ex.GetType().Name}: {ex.Message}";
            }
        }
    }
}
