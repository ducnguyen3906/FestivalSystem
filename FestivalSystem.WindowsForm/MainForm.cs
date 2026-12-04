using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FestivalSystem.BusinessLogic.Services;
using FestivalSystem.Data.Entities;

namespace FestivalSystem.WindowsForm
{
    /// <summary>
    /// Main window: shows the table of people and the buttons
    /// Add / Edit / Delete / Search / Filter by role / Export CSV.
    /// The controls are placed with the Visual Studio designer (see MainForm.Designer.cs);
    /// this file only contains the code that runs when the user clicks something.
    /// </summary>
    public partial class MainForm : Form
    {
        // The business layer. The form never talks to the database directly.
        private PersonService _service;

        // Used by the Visual Studio designer only
        public MainForm()
        {
            InitializeComponent();
        }

        // Used by the program: receives the service, then loads the data
        public MainForm(PersonService service) : this()
        {
            _service = service;

            // Choosing "All" raises the SelectedIndexChanged event,
            // and the event method (RoleChanged) loads the data.
            cmbRole.SelectedIndex = 0;
        }

        // Runs when the user picks another role in the drop-down list
        private void RoleChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        // Runs when the Search button is clicked
        private void SearchClicked(object sender, EventArgs e)
        {
            LoadData();
        }

        // Runs when the Reload button is clicked: clears the filters and shows everything
        private void ReloadClicked(object sender, EventArgs e)
        {
            // Set a property (appearance or behaviour) of this control.
            txtSearch.Text = "";
            // Check this condition; the block below runs only when it is true.
            if (cmbRole.SelectedIndex != 0)
            {
                cmbRole.SelectedIndex = 0; // this raises RoleChanged, which loads the data
            }
            // Otherwise (all conditions above were false) do this.
            else
            {
                LoadData();
            }
        }

        // Reads the filter + search text, asks the service, and fills the table
        private void LoadData()
        {
            // Check this condition; the block below runs only when it is true.
            if (_service == null)
            {
                // Leave this method now.
                return; // happens only inside the designer
            }

            // Try to run this code; if an error happens, jump to the catch block.
            try
            {
                // Declare a variable (and give it a first value).
                string role = cmbRole.SelectedItem.ToString();
                string search = txtSearch.Text.Trim();
                List<Person> people;

                // Check this condition; the block below runs only when it is true.
                if (search != "")
                {
                    // Ask the business layer (service) to do the work.
                    people = _service.Search(search);
                }
                // Otherwise, check another condition.
                else if (role == "All")
                {
                    // Ask the business layer (service) to do the work.
                    people = _service.GetAll();
                }
                // Otherwise (all conditions above were false) do this.
                else
                {
                    // Ask the business layer (service) to do the work.
                    people = _service.GetByRole(role);
                }

                // If both a search text and a role are chosen, keep only that role
                if (search != "" && role != "All")
                {
                    // LINQ: filter or transform a list in one short statement.
                    people = people.Where(p => p.Role == role).ToList();
                }

                // Show the people in the table (one column per property)
                grid.DataSource = people.Select(p => new
                {
                    ID = p.PersonID,
                    p.Name,
                    p.Telephone,
                    p.Email,
                    p.Role,
                    Details = p.GetDetails()
                }).ToList();

                // Set a property (appearance or behaviour) of this control.
                lblStatus.Text = people.Count + " record(s)";
            }
            // Handle the error so the program does not crash.
            catch (Exception ex)
            {
                // Show a message box to the user.
                MessageBox.Show("Cannot load data from the database.\n\n" + ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Returns the PersonID of the selected row, or -1 if no row is selected
        private int GetSelectedId()
        {
            // Check this condition; the block below runs only when it is true.
            if (grid.CurrentRow == null)
            {
                // Send the result back to the code that called this method.
                return -1;
            }
            // Send the result back to the code that called this method.
            return (int)grid.CurrentRow.Cells["ID"].Value;
        }

        // Runs when the Add button is clicked
        private void AddClicked(object sender, EventArgs e)
        {
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (PersonForm form = new PersonForm(_service, null))
            {
                // Check this condition; the block below runs only when it is true.
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        // Runs when the Edit button is clicked
        private void EditClicked(object sender, EventArgs e)
        {
            // Declare a variable (and give it a first value).
            int id = GetSelectedId();
            // Check this condition; the block below runs only when it is true.
            if (id < 0)
            {
                // Show a message box to the user.
                MessageBox.Show("Please select a row first.");
                // Leave this method now.
                return;
            }

            // Try to run this code; if an error happens, jump to the catch block.
            try
            {
                // Ask the business layer (service) to do the work.
                Person person = _service.GetById(id);
                // Check this condition; the block below runs only when it is true.
                if (person == null)
                {
                    // Show a message box to the user.
                    MessageBox.Show("No record found with ID " + id + ".");
                    LoadData();
                    // Leave this method now.
                    return;
                }

                // 'using' closes the resource (connection / command / reader) automatically when the block ends.
                using (PersonForm form = new PersonForm(_service, person))
                {
                    // Check this condition; the block below runs only when it is true.
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
            // Handle the error so the program does not crash.
            catch (Exception ex)
            {
                // Show a message box to the user.
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Runs when the Delete button is clicked
        private void DeleteClicked(object sender, EventArgs e)
        {
            // Declare a variable (and give it a first value).
            int id = GetSelectedId();
            // Check this condition; the block below runs only when it is true.
            if (id < 0)
            {
                // Show a message box to the user.
                MessageBox.Show("Please select a row first.");
                // Leave this method now.
                return;
            }

            // Confirmation is required by the coursework
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete the record with ID " + id + "?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            // Check this condition; the block below runs only when it is true.
            if (answer != DialogResult.Yes)
            {
                // Leave this method now.
                return;
            }

            // Declare a variable (and give it a first value).
            string message;
            // Ask the business layer (service) to do the work.
            bool ok = _service.Delete(id, out message);
            // Show a message box to the user.
            MessageBox.Show(message, ok ? "Deleted" : "Error");
            LoadData();
        }

        // Runs when the Export CSV button is clicked
        private void ExportClicked(object sender, EventArgs e)
        {
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                // Set a property (appearance or behaviour) of this control.
                dialog.Filter = "CSV file (*.csv)|*.csv";
                dialog.FileName = "festival_export.csv";
                // Check this condition; the block below runs only when it is true.
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    // Leave this method now.
                    return;
                }

                // Try to run this code; if an error happens, jump to the catch block.
                try
                {
                    // Declare a variable (and give it a first value).
                    string message;
                    // Ask the business layer (service) to do the work.
                    _service.ExportToCsv(_service.GetAll(), dialog.FileName, out message);
                    // Show a message box to the user.
                    MessageBox.Show(message);
                }
                // Handle the error so the program does not crash.
                catch (Exception ex)
                {
                    // Show a message box to the user.
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
