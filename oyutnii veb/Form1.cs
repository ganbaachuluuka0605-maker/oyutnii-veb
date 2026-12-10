using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Oyutan_veb
{
    public partial class Form1 : Form
    {
        private TextBox txtCode = null!;
        private CheckBox chkScholarship = null!;
        private RadioButton rbDay = null!;
        private RadioButton rbEvening = null!;
        private GroupBox grpSubjects = null!;
        private List<CheckBox> subjectChecks = new List<CheckBox>();
        private NumericUpDown numAge = null!;
        private ComboBox cmbGroup = null!;
        private TextBox txtPhone = null!;
        private DateTimePicker dtpBirthDate = null!;
        private Button btnRegister = null!;

        private Label lblTotal = null!;
        private LinkLabel lnkClear = null!;
        private ListBox lstLanguages = null!;
        private DataGridView dgvStudents = null!;
        private PictureBox picAvatar = null!;
        private TreeView tvDepartments = null!;
        private RichTextBox rtbSummary = null!;

        private int totalCount = 0;

        public Form1()
        {
            InitializeComponent();

            Text = "Form1";
            Size = new Size(920, 620);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = SystemColors.Control;

            BuildFormControls();
            PopulateDepartmentsTree();
            LoadSampleOrDefaultData();
        }

        private void BuildFormControls()
        {
            // ЗҮҮН БАГАНА: Оюутны код, Тэтгэлэг, Сургалт, Хичээл, Нас, Анги, Утас, Төрсөн өдөр, Бүртгэх
            txtCode = new TextBox
            {
                Location = new Point(25, 22),
                Size = new Size(135, 25),
                Font = new Font("Segoe UI", 10),
                Text = "M.IT24D013"
            };

            chkScholarship = new CheckBox
            {
                Text = "тэтгэлэгтэй",
                Location = new Point(25, 58),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            rbDay = new RadioButton
            {
                Text = "Өдрийн сургалт",
                Location = new Point(25, 92),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                Checked = true
            };

            rbEvening = new RadioButton
            {
                Text = "Оройн сургалт",
                Location = new Point(25, 122),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            grpSubjects = new GroupBox
            {
                Location = new Point(25, 155),
                Size = new Size(155, 145),
                Font = new Font("Segoe UI", 9.5f)
            };

            string[] subjects = { "Программчлал", "Өгөгдлийн бүтэц", "Алгоритм", "Өгөгдлийн сан", "Сүлжээ" };
            for (int i = 0; i < subjects.Length; i++)
            {
                var cb = new CheckBox
                {
                    Text = subjects[i],
                    Location = new Point(10, 14 + i * 25),
                    AutoSize = true
                };
                subjectChecks.Add(cb);
                grpSubjects.Controls.Add(cb);
            }

            numAge = new NumericUpDown
            {
                Location = new Point(25, 315),
                Size = new Size(115, 26),
                Font = new Font("Segoe UI", 10),
                Minimum = 15,
                Maximum = 80,
                Value = 20
            };

            cmbGroup = new ComboBox
            {
                Location = new Point(25, 352),
                Size = new Size(115, 26),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbGroup.Items.AddRange(new object[] { "МЗБ-1", "МЗБ-2", "МЗБ-3", "МЗБ-4" });

            txtPhone = new TextBox
            {
                Location = new Point(25, 392),
                Size = new Size(135, 25),
                Font = new Font("Segoe UI", 10),
                Text = "95773397"
            };

            dtpBirthDate = new DateTimePicker
            {
                Location = new Point(25, 432),
                Size = new Size(195, 26),
                Font = new Font("Segoe UI", 9.5f),
                Format = DateTimePickerFormat.Long,
                Value = new DateTime(2006, 6, 5)
            };

            btnRegister = new Button
            {
                Text = "Бүртгэх",
                Location = new Point(25, 478),
                Size = new Size(135, 36),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White
            };
            btnRegister.Click += BtnRegister_Click;

            // ДУНД ХЭСЭГ: Нийт тоо, Цэвэрлэх, Хэлний жагсаалт, Зураг
            lblTotal = new Label
            {
                Text = "Нийт: 0",
                Location = new Point(255, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5f)
            };

            lnkClear = new LinkLabel
            {
                Text = "Цэвэрлэх",
                Location = new Point(365, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5f)
            };
            lnkClear.Click += (s, e) =>
            {
                dgvStudents.Rows.Clear();
                rtbSummary.Clear();
                totalCount = 0;
                lblTotal.Text = "Нийт: 0";
            };

            lstLanguages = new ListBox
            {
                Location = new Point(255, 65),
                Size = new Size(110, 145),
                Font = new Font("Segoe UI", 10)
            };
            lstLanguages.Items.AddRange(new object[]
            {
                "Монгол", "Англи", "Орос", "Хятад", "Япон", "Солонгос"
            });
            lstLanguages.SelectedIndex = 0;

            picAvatar = new PictureBox
            {
                Location = new Point(235, 230),
                Size = new Size(145, 210),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Gainsboro,
                Cursor = Cursors.Hand
            };
            picAvatar.Click += (s, e) => SelectAvatarImage();

            // БАРУУН ХЭСЭГ: DataGridView, TreeView, Дэлгэрэнгүй тайлангийн талбар
            dgvStudents = new DataGridView
            {
                Location = new Point(400, 65),
                Size = new Size(475, 115),
                BackgroundColor = Color.White,
                AllowUserToAddRows = true,
                RowHeadersWidth = 28
            };
            dgvStudents.Columns.Add("FullName", "Овог нэр");
            dgvStudents.Columns.Add("Phone", "Утас");
            dgvStudents.Columns.Add("Age", "Нас");

            tvDepartments = new TreeView
            {
                Location = new Point(470, 200),
                Size = new Size(235, 145),
                Font = new Font("Segoe UI", 9.5f)
            };

            rtbSummary = new RichTextBox
            {
                Location = new Point(400, 355),
                Size = new Size(475, 215),
                Font = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = SystemColors.Control
            };

            Controls.AddRange(new Control[]
            {
                txtCode, chkScholarship, rbDay, rbEvening, grpSubjects,
                numAge, cmbGroup, txtPhone, dtpBirthDate, btnRegister,
                lblTotal, lnkClear, lstLanguages, picAvatar,
                dgvStudents, tvDepartments, rtbSummary
            });

            picAvatar.BringToFront();
        }

        private void PopulateDepartmentsTree()
        {
            tvDepartments.Nodes.Clear();

            TreeNode csNode = new TreeNode("Компьютерийн ухаан");
            csNode.Nodes.Add("Мэдээллийн технологи");
            csNode.Nodes.Add("Программ хангамж");

            TreeNode sciNode = new TreeNode("Байгалийн ухааны сургууль");
            sciNode.Nodes.Add("Математик");
            sciNode.Nodes.Add("Физик");

            csNode.Nodes.Add(sciNode);
            tvDepartments.Nodes.Add(csNode);
            tvDepartments.ExpandAll();

            if (csNode.Nodes.Count > 0)
                tvDepartments.SelectedNode = csNode.Nodes[0]; // Мэдээллийн технологи
        }

        private void LoadSampleOrDefaultData()
        {
            totalCount = 1;
            lblTotal.Text = $"Нийт: {totalCount}";

            rtbSummary.Text =
                "Оюутны бүртгэл\n" +
                $"Код: {txtCode.Text}\n" +
                $"Утас: {txtPhone.Text}\n" +
                $"Нас: {numAge.Value}\n" +
                $"Төрсөн өдөр: {dtpBirthDate.Value:yyyy-MM-dd}\n" +
                "Сургалт: Өдрийн\n" +
                "Тэнхим: Мэдээллийн технологи\n" +
                "Тэтгэлэг: Тийм\n" +
                "Хичээл: Программчлал, Өгөгдлийн бүтэц\n" +
                "Хэл: Монгол";
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            totalCount++;
            lblTotal.Text = $"Нийт: {totalCount}";

            string studyType = rbDay.Checked ? "Өдрийн" : "Оройн";
            string department = tvDepartments.SelectedNode?.Text ?? "Мэдээллийн технологи";
            string scholarship = chkScholarship.Checked ? "Тийм" : "Үгүй";
            string selectedSubjects = string.Join(", ", subjectChecks.Where(c => c.Checked).Select(c => c.Text));
            if (string.IsNullOrEmpty(selectedSubjects))
                selectedSubjects = "Сонгоогүй";

            string language = lstLanguages.SelectedItem?.ToString() ?? "Монгол";

            dgvStudents.Rows.Add(txtCode.Text, txtPhone.Text, numAge.Value.ToString());

            rtbSummary.Text =
                "Оюутны бүртгэл\n" +
                $"Код: {txtCode.Text}\n" +
                $"Утас: {txtPhone.Text}\n" +
                $"Нас: {numAge.Value}\n" +
                $"Төрсөн өдөр: {dtpBirthDate.Value:yyyy-MM-dd}\n" +
                $"Сургалт: {studyType}\n" +
                $"Тэнхим: {department}\n" +
                $"Тэтгэлэг: {scholarship}\n" +
                $"Хичээл: {selectedSubjects}\n" +
                $"Хэл: {language}";
        }

        private void SelectAvatarImage()
        {
            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Оюутны зураг сонгох";
            dialog.Filter = "Зургийн файл (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                picAvatar.Image?.Dispose();
                picAvatar.Image = Image.FromFile(dialog.FileName);
            }
        }

        private void InitializeComponent()
        {
        }
    }
}