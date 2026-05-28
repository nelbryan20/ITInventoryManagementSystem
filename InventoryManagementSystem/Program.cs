using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace InventoryManagementSystem
{
    public class InventoryItem
    {
        public int Id { get; set; }
        public string ItemName { get; set; }
        public string Product { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Condition { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public int Quantity { get; set; }
        public string StockWarning { get; set; }
        public string AddedBy { get; set; }

        public override string ToString()
        {
            return $"{Id}|{Clean(ItemName)}|{Clean(Product)}|{Clean(Brand)}|{Clean(Model)}|{Clean(SerialNumber)}|{Clean(Condition)}|{Clean(Location)}|{Clean(Status)}|{Quantity}|{Clean(AddedBy)}";
        }

        public static InventoryItem FromString(string line)
        {
            string[] parts = line.Split('|');
            int quantity = int.Parse(parts[9]);

            return new InventoryItem
            {
                Id = int.Parse(parts[0]),
                ItemName = parts[1],
                Product = parts[2],
                Brand = parts[3],
                Model = parts[4],
                SerialNumber = parts[5],
                Condition = parts[6],
                Location = parts[7],
                Status = parts[8],
                Quantity = quantity,
                StockWarning = quantity <= 5 ? "LOW STOCK" : "OK",
                AddedBy = parts[10]
            };
        }

        private static string Clean(string text)
        {
            if (text == null) return "";
            return text.Replace("|", " ");
        }
    }

    public class BorrowRequest
    {
        public int RequestId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string Product { get; set; }
        public string BorrowerName { get; set; }
        public string Department { get; set; }
        public string Purpose { get; set; }
        public string RequestDate { get; set; }
        public string ExpectedReturnDate { get; set; }
        public string RequestStatus { get; set; }

        public override string ToString()
        {
            return $"{RequestId}|{ItemId}|{Clean(ItemName)}|{Clean(Product)}|{Clean(BorrowerName)}|{Clean(Department)}|{Clean(Purpose)}|{Clean(RequestDate)}|{Clean(ExpectedReturnDate)}|{Clean(RequestStatus)}";
        }

        public static BorrowRequest FromString(string line)
        {
            string[] parts = line.Split('|');

            return new BorrowRequest
            {
                RequestId = int.Parse(parts[0]),
                ItemId = int.Parse(parts[1]),
                ItemName = parts[2],
                Product = parts[3],
                BorrowerName = parts[4],
                Department = parts[5],
                Purpose = parts[6],
                RequestDate = parts[7],
                ExpectedReturnDate = parts[8],
                RequestStatus = parts[9]
            };
        }

        private static string Clean(string text)
        {
            if (text == null) return "";
            return text.Replace("|", " ");
        }
    }

    public class RequestForm : Form
    {
        public string BorrowerName { get; private set; }
        public string Department { get; private set; }
        public string Purpose { get; private set; }
        public string ExpectedReturnDate { get; private set; }

        TextBox txtBorrowerName;
        TextBox txtDepartment;
        TextBox txtPurpose;
        DateTimePicker dtpExpectedReturn;
        Button btnSubmit;
        Button btnCancel;

        Color primaryBlue = Color.FromArgb(44, 128, 196);
        Color lightBack = Color.FromArgb(245, 247, 250);

        public RequestForm()
        {
            Text = "Borrow Request";
            Size = new Size(430, 340);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = lightBack;

            Panel topPanel = new Panel
            {
                BackColor = primaryBlue,
                Dock = DockStyle.Top,
                Height = 60
            };

            Label lblTitle = new Label
            {
                Text = "Borrow Request",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };

            topPanel.Controls.Add(lblTitle);

            Label lblBorrowerName = new Label
            {
                Text = "Borrower Name:",
                Location = new Point(35, 85),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtBorrowerName = new TextBox
            {
                Location = new Point(170, 82),
                Width = 200,
                Font = new Font("Segoe UI", 10)
            };

            Label lblDepartment = new Label
            {
                Text = "Department:",
                Location = new Point(35, 125),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtDepartment = new TextBox
            {
                Location = new Point(170, 122),
                Width = 200,
                Font = new Font("Segoe UI", 10)
            };

            Label lblPurpose = new Label
            {
                Text = "Purpose:",
                Location = new Point(35, 165),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtPurpose = new TextBox
            {
                Location = new Point(170, 162),
                Width = 200,
                Font = new Font("Segoe UI", 10)
            };

            Label lblExpectedReturn = new Label
            {
                Text = "Expected Return:",
                Location = new Point(35, 205),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            dtpExpectedReturn = new DateTimePicker
            {
                Location = new Point(170, 202),
                Width = 200,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10)
            };

            btnSubmit = new Button
            {
                Text = "Submit",
                Location = new Point(110, 255),
                Width = 100,
                Height = 35,
                BackColor = primaryBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnSubmit.FlatAppearance.BorderSize = 0;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(225, 255),
                Width = 100,
                Height = 35,
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            btnSubmit.Click += BtnSubmit_Click;
            btnCancel.Click += BtnCancel_Click;

            Controls.Add(topPanel);
            Controls.Add(lblBorrowerName);
            Controls.Add(txtBorrowerName);
            Controls.Add(lblDepartment);
            Controls.Add(txtDepartment);
            Controls.Add(lblPurpose);
            Controls.Add(txtPurpose);
            Controls.Add(lblExpectedReturn);
            Controls.Add(dtpExpectedReturn);
            Controls.Add(btnSubmit);
            Controls.Add(btnCancel);

            AcceptButton = btnSubmit;
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (txtBorrowerName.Text.Trim() == "" ||
                txtDepartment.Text.Trim() == "" ||
                txtPurpose.Text.Trim() == "")
            {
                MessageBox.Show("Please complete all request information.");
                return;
            }

            BorrowerName = txtBorrowerName.Text.Trim();
            Department = txtDepartment.Text.Trim();
            Purpose = txtPurpose.Text.Trim();
            ExpectedReturnDate = dtpExpectedReturn.Value.ToShortDateString();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    public class LoginForm : Form
    {
        TextBox txtUsername;
        TextBox txtPassword;
        ComboBox cmbRole;
        Button btnLogin;

        Color primaryBlue = Color.FromArgb(44, 128, 196);
        Color darkBlue = Color.FromArgb(25, 48, 92);
        Color backColor1 = Color.FromArgb(245, 247, 250);

        public LoginForm()
        {
            Text = "Login";
            Size = new Size(420, 320);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = backColor1;

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = darkBlue
            };

            Label lblTitle = new Label
            {
                Text = "Inventory Login",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(120, 18)
            };

            header.Controls.Add(lblTitle);

            Label lblUsername = new Label
            {
                Text = "Username:",
                Location = new Point(45, 95),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtUsername = new TextBox
            {
                Location = new Point(145, 92),
                Width = 200,
                Font = new Font("Segoe UI", 10)
            };

            Label lblPassword = new Label
            {
                Text = "Password:",
                Location = new Point(45, 135),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtPassword = new TextBox
            {
                Location = new Point(145, 132),
                Width = 200,
                PasswordChar = '*',
                Font = new Font("Segoe UI", 10)
            };

            Label lblRole = new Label
            {
                Text = "Role:",
                Location = new Point(45, 175),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            cmbRole = new ComboBox
            {
                Location = new Point(145, 172),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cmbRole.Items.Add("Technician");
            cmbRole.Items.Add("User");
            cmbRole.SelectedIndex = 0;

            btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(145, 220),
                Width = 200,
                Height = 38,
                BackColor = primaryBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            btnLogin.Click += BtnLogin_Click;

            Controls.Add(header);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblRole);
            Controls.Add(cmbRole);
            Controls.Add(btnLogin);

            AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.SelectedItem.ToString();

            if (role == "Technician")
            {
                if (username == "tech" && password == "12345")
                {
                    InventoryForm form = new InventoryForm(role);
                    form.Show();
                    Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Technician username or password.");
                }
            }
            else if (role == "User")
            {
                if (username == "user" && password == "12345")
                {
                    InventoryForm form = new InventoryForm(role);
                    form.Show();
                    Hide();
                }
                else
                {
                    MessageBox.Show("Invalid User username or password.");
                }
            }
        }
    }

    public class InventoryForm : Form
    {
        string role;
        string inventoryFile = "inventory.txt";
        string requestFile = "requests.txt";

        TextBox txtId;
        TextBox txtItemName;
        ComboBox cmbProduct;
        TextBox txtBrand;
        TextBox txtModel;
        TextBox txtSerialNumber;
        ComboBox cmbCondition;
        TextBox txtLocation;
        ComboBox cmbStatus;
        TextBox txtQuantity;
        TextBox txtSearch;

        Button btnAdd;
        Button btnUpdate;
        Button btnDelete;
        Button btnRequestBorrow;
        Button btnApproveRequest;
        Button btnRejectRequest;
        Button btnReturnItem;
        Button btnClear;
        Button btnSearch;
        Button btnRefresh;
        Button btnLogout;

        DataGridView dgvInventory;
        DataGridView dgvRequests;

        List<InventoryItem> items = new List<InventoryItem>();
        List<BorrowRequest> requests = new List<BorrowRequest>();

        Color primaryBlue = Color.FromArgb(44, 128, 196);
        Color darkBlue = Color.FromArgb(25, 48, 92);
        Color disabledBackColor = Color.LightGray;
        Color disabledForeColor = Color.DarkGray;
        Color pageBack = Color.FromArgb(240, 242, 245);

        public InventoryForm(string userRole)
        {
            role = userRole;

            Text = "IT Inventory Management System - " + role;
            Size = new Size(1450, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = pageBack;

            InitializeUI();
            LoadData();

            if (role == "User")
            {
                SetButtonState(btnAdd, false, primaryBlue);
                SetButtonState(btnUpdate, false, primaryBlue);
                SetButtonState(btnDelete, false, primaryBlue);
                SetButtonState(btnApproveRequest, false, primaryBlue);
                SetButtonState(btnRejectRequest, false, primaryBlue);
                SetButtonState(btnReturnItem, false, primaryBlue);

                txtItemName.Enabled = false;
                cmbProduct.Enabled = false;
                txtBrand.Enabled = false;
                txtModel.Enabled = false;
                txtSerialNumber.Enabled = false;
                cmbCondition.Enabled = false;
                txtLocation.Enabled = false;
                cmbStatus.Enabled = false;
                txtQuantity.Enabled = false;
            }

            if (role == "Technician")
            {
                SetButtonState(btnRequestBorrow, false, primaryBlue);
            }
        }

        private void InitializeUI()
        {
            Panel topHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = darkBlue
            };

            Label lblHeader = new Label
            {
                Text = "IT Inventory Management System",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, 18)
            };

            Label lblRole = new Label
            {
                Text = "Logged in as: " + role,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(1100, 25)
            };

            topHeader.Controls.Add(lblHeader);
            topHeader.Controls.Add(lblRole);

            Panel leftPanel = new Panel
            {
                BackColor = Color.White,
                Location = new Point(15, 85),
                Size = new Size(350, 655),
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel leftTitle = new Panel
            {
                BackColor = primaryBlue,
                Dock = DockStyle.Top,
                Height = 50
            };

            Label lblFormTitle = new Label
            {
                Text = "Inventory Details",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            };

            leftTitle.Controls.Add(lblFormTitle);

            int lx = 20;
            int tx = 135;
            int y = 70;
            int gap = 38;

            Label lblId = new Label { Text = "ID:", Location = new Point(lx, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtId = new TextBox { Location = new Point(tx, y - 3), Width = 180, ReadOnly = true, Font = new Font("Segoe UI", 10) };

            y += gap;
            Label lblItemName = new Label { Text = "Item Name:", Location = new Point(lx, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtItemName = new TextBox { Location = new Point(tx, y - 3), Width = 180, Font = new Font("Segoe UI", 10) };

            y += gap;
            Label lblProduct = new Label { Text = "Product:", Location = new Point(lx, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbProduct = new ComboBox
            {
                Location = new Point(tx, y - 3),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cmbProduct.Items.Add("Mouse");
            cmbProduct.Items.Add("Keyboard");
            cmbProduct.Items.Add("Monitor");
            cmbProduct.Items.Add("Printer");
            cmbProduct.Items.Add("Laptop");
            cmbProduct.Items.Add("System Unit");
            cmbProduct.Items.Add("Router");
            cmbProduct.Items.Add("Switch");
            cmbProduct.Items.Add("LAN Cable");
            cmbProduct.Items.Add("Ink");
            cmbProduct.Items.Add("Toner");
            cmbProduct.Items.Add("Projector");
            cmbProduct.Items.Add("Scanner");
            cmbProduct.Items.Add("Speaker");
            cmbProduct.Items.Add("Webcam");
            cmbProduct.Items.Add("Headset");
            cmbProduct.Items.Add("UPS");
            cmbProduct.Items.Add("External Hard Drive");
            cmbProduct.Items.Add("Flash Drive");
            cmbProduct.Items.Add("Other");
            cmbProduct.SelectedIndex = 0;

            y += gap;
            Label lblBrand = new Label { Text = "Brand:", Location = new Point(lx, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtBrand = new TextBox { Location = new Point(tx, y - 3), Width = 180, Font = new Font("Segoe UI", 10) };

            y += gap;
            Label lblModel = new Label { Text = "Model:", Location = new Point(lx, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtModel = new TextBox { Location = new Point(tx, y - 3), Width = 180, Font = new Font("Segoe UI", 10) };

            y += gap;
            Label lblSerialNumber = new Label { Text = "Serial No.:", Location = new Point(lx, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtSerialNumber = new TextBox { Location = new Point(tx, y - 3), Width = 180, ReadOnly = true, Font = new Font("Segoe UI", 10) };

            y += gap;
            Label lblCondition = new Label { Text = "Condition:", Location = new Point(lx, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbCondition = new ComboBox
            {
                Location = new Point(tx, y - 3),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cmbCondition.Items.Add("New");
            cmbCondition.Items.Add("Good");
            cmbCondition.Items.Add("Defective");
            cmbCondition.Items.Add("For Repair");
            cmbCondition.Items.Add("Disposed");
            cmbCondition.SelectedIndex = 0;

            y += gap;
            Label lblLocation = new Label { Text = "Location:", Location = new Point(lx, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtLocation = new TextBox { Location = new Point(tx, y - 3), Width = 180, Font = new Font("Segoe UI", 10) };

            y += gap;
            Label lblStatus = new Label { Text = "Status:", Location = new Point(lx, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbStatus = new ComboBox
            {
                Location = new Point(tx, y - 3),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cmbStatus.Items.Add("Available");
            cmbStatus.Items.Add("Borrowed");
            cmbStatus.Items.Add("Under Maintenance");
            cmbStatus.Items.Add("Defective");
            cmbStatus.SelectedIndex = 0;

            y += gap;
            Label lblQuantity = new Label { Text = "Quantity:", Location = new Point(lx, y), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtQuantity = new TextBox { Location = new Point(tx, y - 3), Width = 180, Font = new Font("Segoe UI", 10) };

            btnAdd = CreateButton("Add", primaryBlue, new Point(20, 470), 95);
            btnUpdate = CreateButton("Update", primaryBlue, new Point(125, 470), 95);
            btnDelete = CreateButton("Delete", primaryBlue, new Point(230, 470), 95);

            btnRequestBorrow = CreateButton("Request Borrow", primaryBlue, new Point(20, 515), 145);
            btnApproveRequest = CreateButton("Approve", primaryBlue, new Point(180, 515), 145);

            btnRejectRequest = CreateButton("Reject", primaryBlue, new Point(20, 560), 145);
            btnReturnItem = CreateButton("Return Item", primaryBlue, new Point(180, 560), 145);

            btnClear = CreateButton("Clear", primaryBlue, new Point(20, 605), 145);
            btnLogout = CreateButton("Logout", primaryBlue, new Point(180, 605), 145);

            leftPanel.Controls.Add(leftTitle);
            leftPanel.Controls.Add(lblId);
            leftPanel.Controls.Add(txtId);
            leftPanel.Controls.Add(lblItemName);
            leftPanel.Controls.Add(txtItemName);
            leftPanel.Controls.Add(lblProduct);
            leftPanel.Controls.Add(cmbProduct);
            leftPanel.Controls.Add(lblBrand);
            leftPanel.Controls.Add(txtBrand);
            leftPanel.Controls.Add(lblModel);
            leftPanel.Controls.Add(txtModel);
            leftPanel.Controls.Add(lblSerialNumber);
            leftPanel.Controls.Add(txtSerialNumber);
            leftPanel.Controls.Add(lblCondition);
            leftPanel.Controls.Add(cmbCondition);
            leftPanel.Controls.Add(lblLocation);
            leftPanel.Controls.Add(txtLocation);
            leftPanel.Controls.Add(lblStatus);
            leftPanel.Controls.Add(cmbStatus);
            leftPanel.Controls.Add(lblQuantity);
            leftPanel.Controls.Add(txtQuantity);
            leftPanel.Controls.Add(btnAdd);
            leftPanel.Controls.Add(btnUpdate);
            leftPanel.Controls.Add(btnDelete);
            leftPanel.Controls.Add(btnRequestBorrow);
            leftPanel.Controls.Add(btnApproveRequest);
            leftPanel.Controls.Add(btnRejectRequest);
            leftPanel.Controls.Add(btnReturnItem);
            leftPanel.Controls.Add(btnClear);
            leftPanel.Controls.Add(btnLogout);

            Panel rightTopPanel = new Panel
            {
                BackColor = Color.White,
                Location = new Point(380, 85),
                Size = new Size(1035, 65),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSearch = new Label
            {
                Text = "Search:",
                Location = new Point(20, 22),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtSearch = new TextBox
            {
                Location = new Point(80, 18),
                Width = 280,
                Font = new Font("Segoe UI", 10)
            };

            btnSearch = CreateButton("Search", primaryBlue, new Point(380, 15), 100);
            btnRefresh = CreateButton("Refresh", primaryBlue, new Point(490, 15), 100);

            rightTopPanel.Controls.Add(lblSearch);
            rightTopPanel.Controls.Add(txtSearch);
            rightTopPanel.Controls.Add(btnSearch);
            rightTopPanel.Controls.Add(btnRefresh);

            Panel inventoryPanel = new Panel
            {
                BackColor = Color.White,
                Location = new Point(380, 165),
                Size = new Size(1035, 275),
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel inventoryTitle = new Panel
            {
                BackColor = primaryBlue,
                Dock = DockStyle.Top,
                Height = 42
            };

            Label lblInventoryTitle = new Label
            {
                Text = "Inventory List",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 10)
            };

            inventoryTitle.Controls.Add(lblInventoryTitle);

            dgvInventory = new DataGridView
            {
                Location = new Point(10, 52),
                Size = new Size(1012, 210),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };

            StyleGrid(dgvInventory);

            inventoryPanel.Controls.Add(inventoryTitle);
            inventoryPanel.Controls.Add(dgvInventory);

            Panel requestPanel = new Panel
            {
                BackColor = Color.White,
                Location = new Point(380, 455),
                Size = new Size(1035, 285),
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel requestTitle = new Panel
            {
                BackColor = primaryBlue,
                Dock = DockStyle.Top,
                Height = 42
            };

            Label lblRequestTitle = new Label
            {
                Text = "Borrow Requests",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 10)
            };

            requestTitle.Controls.Add(lblRequestTitle);

            dgvRequests = new DataGridView
            {
                Location = new Point(10, 52),
                Size = new Size(1012, 220),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };

            StyleGrid(dgvRequests);

            requestPanel.Controls.Add(requestTitle);
            requestPanel.Controls.Add(dgvRequests);

            Controls.Add(topHeader);
            Controls.Add(leftPanel);
            Controls.Add(rightTopPanel);
            Controls.Add(inventoryPanel);
            Controls.Add(requestPanel);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRequestBorrow.Click += BtnRequestBorrow_Click;
            btnApproveRequest.Click += BtnApproveRequest_Click;
            btnRejectRequest.Click += BtnRejectRequest_Click;
            btnReturnItem.Click += BtnReturnItem_Click;
            btnClear.Click += BtnClear_Click;
            btnSearch.Click += BtnSearch_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnLogout.Click += BtnLogout_Click;
            dgvInventory.CellClick += DgvInventory_CellClick;
            dgvInventory.DataBindingComplete += DgvInventory_DataBindingComplete;
            dgvRequests.DataBindingComplete += DgvRequests_DataBindingComplete;

            AcceptButton = btnSearch;
        }

        private Button CreateButton(string text, Color backColor, Point location, int width)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = location;
            btn.Width = width;
            btn.Height = 35;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void SetButtonState(Button button, bool enabled, Color enabledColor)
        {
            button.Enabled = enabled;

            if (enabled)
            {
                button.BackColor = enabledColor;
                button.ForeColor = Color.White;
            }
            else
            {
                button.BackColor = disabledBackColor;
                button.ForeColor = disabledForeColor;
            }
        }

        private void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = darkBlue;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.ColumnHeadersHeight = 32;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);
        }

        private void LoadData()
        {
            if (!File.Exists(inventoryFile))
            {
                File.Create(inventoryFile).Close();
            }

            if (!File.Exists(requestFile))
            {
                File.Create(requestFile).Close();
            }

            items = File.ReadAllLines(inventoryFile)
                        .Where(line => !string.IsNullOrWhiteSpace(line))
                        .Select(line => InventoryItem.FromString(line))
                        .ToList();

            requests = File.ReadAllLines(requestFile)
                           .Where(line => !string.IsNullOrWhiteSpace(line))
                           .Select(line => BorrowRequest.FromString(line))
                           .ToList();

            DisplayInventory(items);
            DisplayRequests(requests);
        }

        private void SaveInventory()
        {
            File.WriteAllLines(inventoryFile, items.Select(item => item.ToString()));
        }

        private void SaveRequests()
        {
            File.WriteAllLines(requestFile, requests.Select(request => request.ToString()));
        }

        private void DisplayInventory(List<InventoryItem> data)
        {
            dgvInventory.DataSource = null;

            var displayData = data.Select(item => new InventoryItem
            {
                Id = item.Id,
                ItemName = item.ItemName,
                Product = item.Product,
                Brand = item.Brand,
                Model = item.Model,
                SerialNumber = item.SerialNumber,
                Condition = item.Condition,
                Location = item.Location,
                Status = item.Status,
                Quantity = item.Quantity,
                StockWarning = item.Quantity <= 5 ? "LOW STOCK" : "OK",
                AddedBy = item.AddedBy
            }).ToList();

            dgvInventory.DataSource = displayData;
        }

        private void DisplayRequests(List<BorrowRequest> data)
        {
            dgvRequests.DataSource = null;
            dgvRequests.DataSource = data.ToList();
        }

        private int GenerateItemId()
        {
            if (items.Count == 0)
                return 1;

            return items.Max(item => item.Id) + 1;
        }

        private string GenerateSerialNumber()
        {
            int nextNumber = GenerateItemId();
            return "SN-" + nextNumber.ToString("0000");
        }

        private int GenerateRequestId()
        {
            if (requests.Count == 0)
                return 1;

            return requests.Max(request => request.RequestId) + 1;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (txtItemName.Text.Trim() == "" ||
                txtBrand.Text.Trim() == "" ||
                txtModel.Text.Trim() == "" ||
                txtLocation.Text.Trim() == "" ||
                txtQuantity.Text.Trim() == "")
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text.Trim(), out quantity))
            {
                MessageBox.Show("Quantity must be a number.");
                return;
            }

            InventoryItem item = new InventoryItem
            {
                Id = GenerateItemId(),
                ItemName = txtItemName.Text.Trim(),
                Product = cmbProduct.SelectedItem.ToString(),
                Brand = txtBrand.Text.Trim(),
                Model = txtModel.Text.Trim(),
                SerialNumber = GenerateSerialNumber(),
                Condition = cmbCondition.SelectedItem.ToString(),
                Location = txtLocation.Text.Trim(),
                Status = cmbStatus.SelectedItem.ToString(),
                Quantity = quantity,
                StockWarning = quantity <= 5 ? "LOW STOCK" : "OK",
                AddedBy = role
            };

            items.Add(item);
            SaveInventory();
            LoadData();
            ClearFields();

            MessageBox.Show("Item added successfully.");
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "")
            {
                MessageBox.Show("Please select an item.");
                return;
            }

            if (txtItemName.Text.Trim() == "" ||
                txtBrand.Text.Trim() == "" ||
                txtModel.Text.Trim() == "" ||
                txtLocation.Text.Trim() == "" ||
                txtQuantity.Text.Trim() == "")
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text.Trim(), out quantity))
            {
                MessageBox.Show("Quantity must be a number.");
                return;
            }

            int id = int.Parse(txtId.Text.Trim());
            InventoryItem item = items.FirstOrDefault(x => x.Id == id);

            if (item != null)
            {
                item.ItemName = txtItemName.Text.Trim();
                item.Product = cmbProduct.SelectedItem.ToString();
                item.Brand = txtBrand.Text.Trim();
                item.Model = txtModel.Text.Trim();
                item.Condition = cmbCondition.SelectedItem.ToString();
                item.Location = txtLocation.Text.Trim();
                item.Status = cmbStatus.SelectedItem.ToString();
                item.Quantity = quantity;
                item.StockWarning = quantity <= 5 ? "LOW STOCK" : "OK";

                SaveInventory();
                LoadData();
                ClearFields();

                MessageBox.Show("Item updated successfully.");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "")
            {
                MessageBox.Show("Please select an item.");
                return;
            }

            int id = int.Parse(txtId.Text.Trim());
            InventoryItem item = items.FirstOrDefault(x => x.Id == id);

            if (item != null)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this item?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    items.Remove(item);
                    SaveInventory();
                    LoadData();
                    ClearFields();

                    MessageBox.Show("Item deleted successfully.");
                }
            }
        }

        private void BtnRequestBorrow_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "")
            {
                MessageBox.Show("Please select an item to request.");
                return;
            }

            int itemId = int.Parse(txtId.Text.Trim());
            InventoryItem item = items.FirstOrDefault(x => x.Id == itemId);

            if (item == null)
            {
                MessageBox.Show("Item not found.");
                return;
            }

            if (item.Quantity <= 0)
            {
                MessageBox.Show("This item is currently out of stock.");
                return;
            }

            if (item.Status == "Defective" || item.Status == "Under Maintenance")
            {
                MessageBox.Show("This item is not available for borrowing.");
                return;
            }

            RequestForm requestForm = new RequestForm();

            if (requestForm.ShowDialog() == DialogResult.OK)
            {
                BorrowRequest request = new BorrowRequest
                {
                    RequestId = GenerateRequestId(),
                    ItemId = item.Id,
                    ItemName = item.ItemName,
                    Product = item.Product,
                    BorrowerName = requestForm.BorrowerName,
                    Department = requestForm.Department,
                    Purpose = requestForm.Purpose,
                    RequestDate = DateTime.Now.ToShortDateString(),
                    ExpectedReturnDate = requestForm.ExpectedReturnDate,
                    RequestStatus = "Pending"
                };

                requests.Add(request);
                SaveRequests();
                LoadData();

                MessageBox.Show("Borrow request submitted successfully.");
            }
        }

        private void BtnApproveRequest_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a request to approve.");
                return;
            }

            int requestId = Convert.ToInt32(dgvRequests.SelectedRows[0].Cells["RequestId"].Value);
            BorrowRequest request = requests.FirstOrDefault(x => x.RequestId == requestId);

            if (request == null)
            {
                MessageBox.Show("Request not found.");
                return;
            }

            if (request.RequestStatus != "Pending")
            {
                MessageBox.Show("Only pending requests can be approved.");
                return;
            }

            InventoryItem item = items.FirstOrDefault(x => x.Id == request.ItemId);

            if (item == null)
            {
                MessageBox.Show("Inventory item not found.");
                return;
            }

            if (item.Quantity <= 0)
            {
                MessageBox.Show("Cannot approve. Item quantity is already zero.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Approve this request?\n\nQuantity will decrease by 1.",
                "Approve Request",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                item.Quantity = item.Quantity - 1;
                item.StockWarning = item.Quantity <= 5 ? "LOW STOCK" : "OK";

                if (item.Quantity == 0)
                {
                    item.Status = "Borrowed";
                }

                request.RequestStatus = "Approved";

                SaveInventory();
                SaveRequests();
                LoadData();
                ClearFields();

                MessageBox.Show("Request approved successfully.");
            }
        }

        private void BtnRejectRequest_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a request to reject.");
                return;
            }

            int requestId = Convert.ToInt32(dgvRequests.SelectedRows[0].Cells["RequestId"].Value);
            BorrowRequest request = requests.FirstOrDefault(x => x.RequestId == requestId);

            if (request == null)
            {
                MessageBox.Show("Request not found.");
                return;
            }

            if (request.RequestStatus != "Pending")
            {
                MessageBox.Show("Only pending requests can be rejected.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Reject this request?",
                "Reject Request",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                request.RequestStatus = "Rejected";
                SaveRequests();
                LoadData();

                MessageBox.Show("Request rejected successfully.");
            }
        }

        private void BtnReturnItem_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an approved request to return.");
                return;
            }

            int requestId = Convert.ToInt32(dgvRequests.SelectedRows[0].Cells["RequestId"].Value);
            BorrowRequest request = requests.FirstOrDefault(x => x.RequestId == requestId);

            if (request == null)
            {
                MessageBox.Show("Request not found.");
                return;
            }

            if (request.RequestStatus != "Approved")
            {
                MessageBox.Show("Only approved items can be returned.");
                return;
            }

            InventoryItem item = items.FirstOrDefault(x => x.Id == request.ItemId);

            if (item == null)
            {
                MessageBox.Show("Inventory item not found.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Return this borrowed item?\n\nQuantity will increase by 1.",
                "Return Item",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                item.Quantity = item.Quantity + 1;
                item.StockWarning = item.Quantity <= 5 ? "LOW STOCK" : "OK";
                item.Status = "Available";

                request.RequestStatus = "Returned";

                SaveInventory();
                SaveRequests();
                LoadData();
                ClearFields();

                MessageBox.Show("Item returned successfully.");
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            var inventoryResult = items
                .Where(item =>
                    item.ItemName.ToLower().Contains(keyword) ||
                    item.Product.ToLower().Contains(keyword) ||
                    item.Brand.ToLower().Contains(keyword) ||
                    item.Model.ToLower().Contains(keyword) ||
                    item.SerialNumber.ToLower().Contains(keyword) ||
                    item.Condition.ToLower().Contains(keyword) ||
                    item.Location.ToLower().Contains(keyword) ||
                    item.Status.ToLower().Contains(keyword) ||
                    item.AddedBy.ToLower().Contains(keyword))
                .ToList();

            var requestResult = requests
                .Where(request =>
                    request.ItemName.ToLower().Contains(keyword) ||
                    request.Product.ToLower().Contains(keyword) ||
                    request.BorrowerName.ToLower().Contains(keyword) ||
                    request.Department.ToLower().Contains(keyword) ||
                    request.Purpose.ToLower().Contains(keyword) ||
                    request.RequestStatus.ToLower().Contains(keyword))
                .ToList();

            DisplayInventory(inventoryResult);
            DisplayRequests(requestResult);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
            ClearFields();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            Close();
        }

        private void DgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex];

                txtId.Text = row.Cells["Id"].Value.ToString();
                txtItemName.Text = row.Cells["ItemName"].Value.ToString();
                cmbProduct.Text = row.Cells["Product"].Value.ToString();
                txtBrand.Text = row.Cells["Brand"].Value.ToString();
                txtModel.Text = row.Cells["Model"].Value.ToString();
                txtSerialNumber.Text = row.Cells["SerialNumber"].Value.ToString();
                cmbCondition.Text = row.Cells["Condition"].Value.ToString();
                txtLocation.Text = row.Cells["Location"].Value.ToString();
                cmbStatus.Text = row.Cells["Status"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
            }
        }

        private void DgvInventory_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.Cells["StockWarning"].Value != null &&
                    row.Cells["StockWarning"].Value.ToString() == "LOW STOCK")
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }

                if (row.Cells["Status"].Value != null &&
                    row.Cells["Status"].Value.ToString() == "Defective")
                {
                    row.DefaultCellStyle.BackColor = Color.Gainsboro;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }

                if (row.Cells["Status"].Value != null &&
                    row.Cells["Status"].Value.ToString() == "Under Maintenance")
                {
                    row.DefaultCellStyle.BackColor = Color.LemonChiffon;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void DgvRequests_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvRequests.Rows)
            {
                if (row.Cells["RequestStatus"].Value != null)
                {
                    string status = row.Cells["RequestStatus"].Value.ToString();

                    if (status == "Pending")
                    {
                        row.DefaultCellStyle.BackColor = Color.LemonChiffon;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                    else if (status == "Approved")
                    {
                        row.DefaultCellStyle.BackColor = Color.Honeydew;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                    else if (status == "Rejected")
                    {
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                    else if (status == "Returned")
                    {
                        row.DefaultCellStyle.BackColor = Color.AliceBlue;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }

        private void ClearFields()
        {
            txtId.Clear();
            txtItemName.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            txtSerialNumber.Clear();
            txtLocation.Clear();
            txtQuantity.Clear();

            cmbProduct.SelectedIndex = 0;
            cmbCondition.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
        }
    }

    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}