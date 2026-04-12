using System;
using System.Data;
using System.Diagnostics;
using System.Management;
using System.Printing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MorrisvilleIT
{
    public partial class Printers : Form
    {
        private readonly string _username;
        private readonly string _password;
        private DataTable _dt = new DataTable();

        public Printers(string username, string password)
        {
            InitializeComponent();
            _username = username;
            _password = password;
        }

        private async void Printers_Load(object sender, EventArgs e)
        {
            // Connect to the print share without putting credentials in a command-line argument
            await NetworkHelper.ConnectShareAsync(@"\\print", Main.DomainNetbios, _username, _password);
            try
            {
                GetAllPrinterList();
            }
            catch
            {
                MessageBox.Show(
                    "It seems we are having network issues at the moment. Please try again later.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }

        private void GetAllPrinterList()
        {
            printerList.GridLines = true;
            printerList.FullRowSelect = true;
            printerList.View = View.Details;
            printerList.Scrollable = true;
            printerList.MultiSelect = false;
            printerList.Columns.Add("Name");
            printerList.Columns.Add("Location");

            _dt.Columns.Add("Name", typeof(string));
            _dt.Columns.Add("FullName", typeof(string));
            _dt.Columns.Add("Location", typeof(string));

            var myPrintServer = new PrintServer(@"\\print");
            foreach (PrintQueue pq in myPrintServer.GetPrintQueues())
            {
                DataRow dr = _dt.NewRow();
                dr[0] = pq.Name;
                dr[1] = pq.FullName;
                dr[2] = pq.Location;
                _dt.Rows.Add(dr);
            }

            _dt.DefaultView.Sort = _dt.Columns[0].ColumnName + " ASC";
            _dt = _dt.DefaultView.ToTable();

            foreach (DataRow dr in _dt.Rows)
            {
                var item = new ListViewItem();
                item.SubItems[0].Text = dr[0].ToString();
                item.SubItems.Add(dr[2].ToString());
                printerList.Items.Add(item);
            }

            printerList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            printerList.Sort();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (printerList.SelectedItems.Count == 0) return;

            string selection = printerList.SelectedItems[0].Text;
            for (int i = 0; i < _dt.Rows.Count; i++)
            {
                if (_dt.Rows[i]["Name"].ToString() == selection)
                {
                    AddPrinter(_dt.Rows[i]["FullName"].ToString());
                    break;
                }
            }
        }

        private void AddPrinter(string printer)
        {
            using (var win32Printer = new ManagementClass("Win32_Printer"))
            using (ManagementBaseObject inputParam = win32Printer.GetMethodParameters("AddPrinterConnection"))
            {
                inputParam.SetPropertyValue("Name", printer);
                using (ManagementBaseObject result =
                    (ManagementBaseObject)win32Printer.InvokeMethod("AddPrinterConnection", inputParam, null))
                {
                    uint errorCode = (uint)result.Properties["returnValue"].Value;
                    switch (errorCode)
                    {
                        case 0:
                            MessageBox.Show("Successfully connected printer.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                        case 5:
                            MessageBox.Show("Access Denied.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 123:
                            MessageBox.Show("Invalid printer path syntax.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 1801:
                            MessageBox.Show($"Invalid Printer Name: {printer}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        case 1930:
                            MessageBox.Show("Incompatible Printer Driver.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        default:
                            // Fall back to the printui UI entry point for manual install
                            MessageBox.Show(
                                $"Automatic install failed (code {errorCode}). Attempting manual install...",
                                "Warning",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            var process = new Process
                            {
                                StartInfo = new ProcessStartInfo
                                {
                                    FileName = "rundll32.exe",
                                    Arguments = "printui.dll,PrintUIEntry /in /n" + printer,
                                    UseShellExecute = false,
                                    RedirectStandardOutput = true,
                                    CreateNoWindow = true
                                }
                            };
                            process.Start();
                            process.WaitForExit();
                            MessageBox.Show("Printer should now be installed.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                    }
                }
            }
        }
    }
}
