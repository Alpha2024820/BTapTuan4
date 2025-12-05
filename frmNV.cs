using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2Forms
{
    public partial class frmNV : Form
    {
        public delegate void delNV(string maNV, string tenNV, int luongCB);

        public event delNV OnNVSaved;

        private bool isEditing = false;
        private string currentMaNV = "";
        public frmNV()
        {
            InitializeComponent();
        }
        public frmNV(string maNV, string tenNV, int luongCB) : this()
        {
            txtMaNV.Text = maNV;
            txtTenNV.Text = tenNV;
            txtLuongCB.Text = luongCB.ToString();
            currentMaNV = maNV;
            isEditing = true;
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtTenNV.Text) || string.IsNullOrWhiteSpace(txtLuongCB.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!");
                return;
            }

            string maNV = txtMaNV.Text.Trim();
            string tenNV = txtTenNV.Text.Trim();
            int luongCB = int.Parse(txtLuongCB.Text);
            
            OnNVSaved?.Invoke(maNV, tenNV, luongCB);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnPass_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
