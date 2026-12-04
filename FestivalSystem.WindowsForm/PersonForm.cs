using System;
using System.Windows.Forms;
using FestivalSystem.BusinessLogic.Services;
using FestivalSystem.Data.Common;
using FestivalSystem.Data.Entities;

namespace FestivalSystem.WindowsForm
{
    /// <summary>
    /// Small window used for both ADD (existing = null) and EDIT (existing = a Person).
    /// Only the fields of the chosen role are shown.
    /// The controls are placed with the Visual Studio designer (see PersonForm.Designer.cs).
    /// </summary>
    public partial class PersonForm : Form
    {
        // The business layer
        private PersonService _service;

        // The person being edited; null when we are adding a new one
        private Person _existing;

        // Used by the Visual Studio designer only
        public PersonForm()
        {
            InitializeComponent();
        }

        // Used by the program
        public PersonForm(PersonService service, Person existing) : this()
        {
            _service = service;
            _existing = existing;

            Text = (_existing == null) ? "Add a new record" : "Edit record";

            // The rules (2 genres, 3 categories) come from the business layer constants
            lblGenresHint.Text = "Exactly " + PersonService.RequiredGenreCount + " genres, separated by commas (example: Rock, Pop)";
            lblCategoriesHint.Text = "Exactly " + PersonService.RequiredCategoryCount + " categories, separated by commas (example: Food, Drinks, Desserts)";

            // Choose the first item of each drop-down list
            cmbEmployment.SelectedIndex = 0;
            cmbRole.SelectedIndex = 0;

            // Check this condition; the block below runs only when it is true.
            if (_existing != null)
            {
                FillFromPerson(_existing);
            }
            ShowPanelForRole();
        }

        // Runs when the user picks another role
        private void RoleChanged(object sender, EventArgs e)
        {
            ShowPanelForRole();
        }

        // Shows only the panel of the selected role
        private void ShowPanelForRole()
        {
            // Declare a variable (and give it a first value).
            string role = cmbRole.SelectedItem.ToString();
            // Show or hide the control.
            pnlPerformer.Visible = (role == "Performer");
            pnlCrew.Visible = (role == "Crew");
            pnlVendor.Visible = (role == "Vendor");
        }

        // Copies the values of an existing person into the text boxes (edit mode)
        private void FillFromPerson(Person person)
        {
            cmbRole.SelectedItem = person.Role;
            cmbRole.Enabled = false; // the role cannot be changed when editing

            // Set a property (appearance or behaviour) of this control.
            txtName.Text = person.Name;
            txtPhone.Text = person.Telephone;
            txtEmail.Text = person.Email;

            // Check this condition; the block below runs only when it is true.
            if (person is Performer performer)
            {
                // Set a property (appearance or behaviour) of this control.
                txtFee.Text = performer.Fee.ToString("0.00");
                txtGenres.Text = string.Join(", ", performer.Genres);
            }
            // Otherwise, check another condition.
            else if (person is Crew crew)
            {
                // Set a property (appearance or behaviour) of this control.
                txtRate.Text = crew.HourlyRate.ToString("0.00");
                cmbEmployment.SelectedItem = crew.EmploymentType;
                // Set a property (appearance or behaviour) of this control.
                txtHours.Text = crew.WeeklyHours.ToString();
            }
            // Otherwise, check another condition.
            else if (person is Vendor vendor)
            {
                // Set a property (appearance or behaviour) of this control.
                txtStall.Text = vendor.StallName;
                txtCategories.Text = string.Join(", ", vendor.Categories);
            }
        }

        // Runs when the Save button is clicked
        private void SaveClicked(object sender, EventArgs e)
        {
            // Try to run this code; if an error happens, jump to the catch block.
            try
            {
                // 1) Get the person object (new one when adding, existing one when editing)
                Person person = _existing;
                // Check this condition; the block below runs only when it is true.
                if (person == null)
                {
                    // Declare a variable (and give it a first value).
                    string role = cmbRole.SelectedItem.ToString();
                    // Check this condition; the block below runs only when it is true.
                    if (role == "Performer") person = new Performer();
                    // Otherwise, check another condition.
                    else if (role == "Crew") person = new Crew();
                    // Create a new object and keep it in a variable.
                    else person = new Vendor();
                }

                // 2) Copy the text boxes into the object (the setters check the values
                //    and throw ArgumentException when something is wrong)
                person.Name = txtName.Text;
                person.Telephone = txtPhone.Text;
                person.Email = txtEmail.Text;

                // Check this condition; the block below runs only when it is true.
                if (person is Performer performer)
                {
                    performer.Fee = InputHelper.ParseDecimal(txtFee.Text.Trim());
                    performer.SetGenres(InputHelper.ParseList(txtGenres.Text));
                }
                // Otherwise, check another condition.
                else if (person is Crew crew)
                {
                    crew.HourlyRate = InputHelper.ParseDecimal(txtRate.Text.Trim());
                    crew.EmploymentType = cmbEmployment.SelectedItem.ToString();
                    crew.WeeklyHours = InputHelper.ParseInt(txtHours.Text.Trim());
                }
                // Otherwise, check another condition.
                else if (person is Vendor vendor)
                {
                    vendor.StallName = txtStall.Text;
                    vendor.SetCategories(InputHelper.ParseList(txtCategories.Text));
                }

                // 3) Ask the business layer to check the rules and save
                string message;
                bool ok;
                // Check this condition; the block below runs only when it is true.
                if (_existing == null)
                {
                    // Ask the business layer (service) to do the work.
                    ok = _service.Add(person, out message);
                }
                // Otherwise (all conditions above were false) do this.
                else
                {
                    // Ask the business layer (service) to do the work.
                    ok = _service.Update(person, out message);
                }

                // Check this condition; the block below runs only when it is true.
                if (ok)
                {
                    // Show a message box to the user.
                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK; // closes this window
                }
                // Otherwise (all conditions above were false) do this.
                else
                {
                    // Show a message box to the user.
                    MessageBox.Show(message, "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            // Handle the error so the program does not crash.
            catch (ArgumentException ex)
            {
                // Wrong input (empty name, bad number, ...) - show the message, keep the window open
                MessageBox.Show(ex.Message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
