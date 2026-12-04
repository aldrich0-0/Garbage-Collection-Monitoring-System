#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace GarbageCollectionMonitoringSystem
{
    /// <summary>Municipal Official view: Schedule, + Add Schedule, History (with Edit / Delete of batches).</summary>
    public partial class OfficialDashboardForm : DashboardBaseForm
    {
        // null = the form is in "Create" mode; otherwise the Batch_id currently being edited.
        private string editingBatchId;
        private DateTime editingOriginalDate;

        public OfficialDashboardForm()
        {
            InitializeComponent();
            navAdd.Click += delegate { ShowAdd(); };
            btnPublish.Click += btnPublish_Click;
            btnCancelEdit.Click += btnCancelEdit_Click;

            // Edit / Delete on both grids (Schedule = upcoming, History = completed / missed)
            viewSchedule.ShowRowActions = true;
            viewHistory.ShowRowActions = true;
            viewSchedule.EditRequested += delegate { EditSelected(viewSchedule); };
            viewSchedule.DeleteRequested += delegate { DeleteSelected(viewSchedule); };
            viewHistory.EditRequested += delegate { EditSelected(viewHistory); };
            viewHistory.DeleteRequested += delegate { DeleteSelected(viewHistory); };

            pnlAddView.Resize += delegate { LayoutAdd(); };
            rdoBio.Checked = true;
            dtpDate.Value = DateTime.Today.AddDays(1);
            dtpTime.Value = DateTime.Today.AddHours(7);
            LayoutAdd();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Session.Current == null) return;
            LoadFormLists();
        }

        private void LayoutAdd()
        {
            int left = Math.Max(24, (pnlAddView.Width - cardAdd.Width) / 2);
            lblAddEyebrow.Location = new Point(left, 26);
            lblAddTitle.Location = new Point(left - 2, 42);
            lblAddSub.Location = new Point(left, 82);
            cardAdd.Location = new Point(left, 118);
        }

        private void LoadFormLists()
        {
            try
            {
                cmbBarangay.Items.Clear();
                foreach (string b in ScheduleRepository.GetBarangays()) cmbBarangay.Items.Add(b);
                cmbBarangay.Text = Session.Current.Barangay;

                cmbDriver.Items.Clear();
                foreach (DriverItem d in ScheduleRepository.GetDrivers()) cmbDriver.Items.Add(d);
                if (cmbDriver.Items.Count > 0) cmbDriver.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                SetMessage("Could not load lists: " + ex.Message, false);
            }
        }

        private void ShowAdd()
        {
            if (editingBatchId != null) ExitEditMode();   // "Add Schedule" always opens a blank create form
            ShowView(pnlAddView, navAdd, "Add Schedule");
            RefreshNextBatch();
            SetMessage("", true);
        }

        private void RefreshNextBatch()
        {
            try { lblNextBatch.Text = ScheduleRepository.NextBatchId(); }
            catch { lblNextBatch.Text = "BCH-????"; }
        }

        private void SetMessage(string text, bool ok)
        {
            lblAddMessage.ForeColor = ok ? Theme.Accent : Theme.Danger;
            lblAddMessage.Text = text;
        }

        /// <summary>Create or Save, depending on the mode. Validation is shared by both.</summary>
        private void btnPublish_Click(object sender, EventArgs e)
        {
            bool editing = editingBatchId != null;
            string barangay = cmbBarangay.Text.Trim();
            string area = txtArea.Text.Trim();
            DriverItem driver = cmbDriver.SelectedItem as DriverItem;
            string category = rdoBio.Checked ? "Biodegradable"
                            : rdoNon.Checked ? "Non-Biodegradable"
                            : rdoRec.Checked ? "Recyclable"
                            : rdoHaz.Checked ? "Hazardous" : null;

            if (barangay.Length == 0) { SetMessage("Please enter the barangay.", false); return; }
            if (area.Length == 0) { SetMessage("Please enter the collection area / location.", false); txtArea.Focus(); return; }
            if (driver == null) { SetMessage("Please choose an assigned driver.", false); return; }
            if (category == null) { SetMessage("Please select a waste category.", false); return; }

            // A past date is rejected, except when editing a batch and leaving its date unchanged.
            bool dateUnchanged = editing && dtpDate.Value.Date == editingOriginalDate.Date;
            if (dtpDate.Value.Date < DateTime.Today && !dateUnchanged) { SetMessage("The collection date cannot be in the past.", false); return; }

            if (editing) SaveEdit(barangay, area, driver, category);
            else PublishNew(barangay, area, driver, category);
        }

        private void PublishNew(string barangay, string area, DriverItem driver, string category)
        {
            try
            {
                string batchId = ScheduleRepository.NextBatchId();
                ScheduleRepository.CreateSchedule(batchId, barangay, area, driver, category,
                    dtpDate.Value.Date, dtpTime.Value.TimeOfDay);

                MessageBox.Show("Batch " + batchId + " has been published to the schedule.", "Schedule published",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtArea.Clear();
                ReloadData();
                ShowSchedule();
            }
            catch (Exception ex)
            {
                SetMessage("Could not publish the schedule: " + ex.Message, false);
            }
        }

        // ------------------------------------------------------------------ UPDATE

        private void EditSelected(ScheduleView view)
        {
            ScheduleRow row = view.SelectedRow;
            if (row == null)
            {
                MessageBox.Show("Select a batch in the table first.", "Edit schedule",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!row.CanEdit)
            {
                MessageBox.Show("Batch " + row.BatchId + " is " + row.Status + " and is kept as a history record, so it can't be edited.",
                    "Edit schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                ScheduleDetail d = ScheduleRepository.GetScheduleDetail(row.BatchId);
                if (d == null)
                {
                    MessageBox.Show("Batch " + row.BatchId + " no longer exists. The list has been refreshed.",
                        "Edit schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ReloadData();
                    return;
                }
                BeginEdit(d);
            }
            catch (Exception ex)
            {
                MessageBox.Show(FriendlyError("load this batch for editing", ex), "Edit schedule",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Re-uses the Add Schedule card, pre-filled with the batch being edited.</summary>
        private void BeginEdit(ScheduleDetail d)
        {
            editingBatchId = d.BatchId;
            editingOriginalDate = d.Date;

            cmbBarangay.Text = d.Barangay;
            txtArea.Text = d.Area;
            SelectDriver(d.Driver);
            rdoBio.Checked = d.Category == "Biodegradable";
            rdoNon.Checked = d.Category == "Non-Biodegradable";
            rdoRec.Checked = d.Category == "Recyclable";
            rdoHaz.Checked = d.Category == "Hazardous";
            dtpDate.Value = d.Date.Date;
            dtpTime.Value = DateTime.Today.Add(d.Time);

            ApplyMode();
            SetMessage("", true);
            ShowView(pnlAddView, null, "Edit Schedule");   // null = no sidebar item highlighted while editing
            txtArea.Focus();
        }

        private void SelectDriver(DriverItem wanted)
        {
            foreach (object o in cmbDriver.Items)
            {
                DriverItem it = (DriverItem)o;
                if (SameText(it.First, wanted.First) && SameText(it.Last, wanted.Last) && SameText(it.Middle, wanted.Middle))
                { cmbDriver.SelectedItem = o; return; }
            }
            foreach (object o in cmbDriver.Items)   // fall back to first + last name
            {
                DriverItem it = (DriverItem)o;
                if (SameText(it.First, wanted.First) && SameText(it.Last, wanted.Last))
                { cmbDriver.SelectedItem = o; return; }
            }
            cmbDriver.Items.Add(wanted);            // driver not in the list any more: keep them selectable
            cmbDriver.SelectedItem = wanted;
        }

        private static bool SameText(string a, string b)
        {
            return string.Equals((a ?? "").Trim(), (b ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private void SaveEdit(string barangay, string area, DriverItem driver, string category)
        {
            string batchId = editingBatchId;
            try
            {
                bool found = ScheduleRepository.UpdateSchedule(batchId, barangay, area, driver, category,
                    dtpDate.Value.Date, dtpTime.Value.TimeOfDay);

                ExitEditMode();
                ReloadData();      // refresh both grids immediately
                ShowSchedule();

                if (found)
                    MessageBox.Show("Batch " + batchId + " has been updated.", "Schedule updated",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Batch " + batchId + " no longer exists (it may have been deleted by someone else). Nothing was saved.",
                        "Schedule not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                SetMessage("Changes were not saved.", false);
                MessageBox.Show(FriendlyError("save your changes", ex), "Update failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ExitEditMode();
            ShowSchedule();
        }

        /// <summary>Switches the card between "Create" and "Edit" wording based on editingBatchId.</summary>
        private void ApplyMode()
        {
            bool editing = editingBatchId != null;
            lblAddTitle.Text = editing ? "Edit collection schedule" : "Create a collection schedule";
            lblAddSub.Text = editing
                ? "Update the service details for batch " + editingBatchId + "."
                : "Assign a collection team and set the service details for a new batch.";
            lblNextBatchCaption.Text = editing ? "Editing batch" : "Next batch number";
            lblAutoTag.Text = editing ? "Edit mode" : "Auto-incremented";
            btnPublish.Text = editing ? "Save changes   \u203A" : "Publish schedule   \u203A";
            btnCancelEdit.Visible = editing;
            lblAddMessage.Width = editing ? 238 : 400;   // leave room for the Cancel button
            if (editing) lblNextBatch.Text = editingBatchId;
        }

        /// <summary>Back to a blank Create form.</summary>
        private void ExitEditMode()
        {
            editingBatchId = null;
            ApplyMode();
            txtArea.Clear();
            cmbBarangay.Text = Session.Current != null ? Session.Current.Barangay : "";
            if (cmbDriver.Items.Count > 0) cmbDriver.SelectedIndex = 0;
            rdoBio.Checked = true;
            dtpDate.Value = DateTime.Today.AddDays(1);
            dtpTime.Value = DateTime.Today.AddHours(7);
            SetMessage("", true);
            RefreshNextBatch();
        }

        // ------------------------------------------------------------------ DELETE

        private void DeleteSelected(ScheduleView view)
        {
            ScheduleRow row = view.SelectedRow;
            if (row == null)
            {
                MessageBox.Show("Select a batch in the table first.", "Delete schedule",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete batch " + row.BatchId + "?\n\n" +
                row.Area + "  -  " + row.Category + "\n" +
                row.Date.ToString("MMM dd, yyyy") + "  (" + row.Status + ")\n\n" +
                "This permanently removes the schedule and its driver assignment. It can't be undone.",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;

            try
            {
                bool removed = ScheduleRepository.DeleteSchedule(row.BatchId);
                ReloadData();      // refresh both grids immediately

                if (removed)
                    MessageBox.Show("Batch " + row.BatchId + " has been deleted.", "Schedule deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Batch " + row.BatchId + " was already removed. The list has been refreshed.",
                        "Schedule deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // If that batch was open in the edit form, drop back to a blank create form.
                if (editingBatchId == row.BatchId) ExitEditMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show(FriendlyError("delete this batch", ex), "Delete failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>One place to turn exceptions into text a non-technical user can act on.</summary>
        private static string FriendlyError(string action, Exception ex)
        {
            if (ex is MySqlException)
                return "Could not " + action + " because of a database problem.\n\n" +
                       "Please make sure MySQL (XAMPP) is running and try again.\n\nDetails: " + ex.Message;
            return "Could not " + action + ".\n\nDetails: " + ex.Message;
        }
    }
}
