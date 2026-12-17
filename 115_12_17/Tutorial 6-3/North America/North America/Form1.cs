using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace North_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // The GetFileName method gets a filename from the
        // user and assigns it to the variable passed as
        // an argument.

        // The GetCountries method accpets a filename as an
        // argument. It opens the specified file and displays
        // its contents in the countriesListBox control.
        

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            string filename; // To hold the file name

            getfilename(out filename);

            getCountriestries(filename);
        }

        private void getfilename(out string filename)
        {
            // Show the OpenFileDialog.
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                // Get the selected file name.
                filename = openFile.FileName;
            }
            else
            {
                // If no file was selected, set filename to an empty string.
                filename = string.Empty;
            }
        }

        private void getCountriestries(string filename)
        {
            try
            {
                string countryname;// To hold a country name
                StreamReader inputFile = File.OpenText(filename);
               countriesListBox.Items.Clear(); // Clear the ListBox before adding new items.


                while (!inputFile.EndOfStream)
                {
                    countryname = inputFile.ReadLine();

                    countriesListBox.Items.Add(countryname);
                }
                // Close the file.
                inputFile.Close();
            }
            catch (Exception ex)
            {
                // Display an error message if an exception occurs.
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

    }
}
