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
    public partial class frmListView : Form
    {
        private ListViewItem _itemDangSua = null;

        public frmListView()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _itemDangSua = null;
            frmNV frm = new frmNV();
            frm.OnNVSaved += Frm_OnNVSaved;
            frm.ShowDialog();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            _itemDangSua = lvNV.SelectedItems[0];

            string maNV = _itemDangSua.SubItems[0].Text;
            string tenNV = _itemDangSua.SubItems[1].Text;
            int luongCB = int.TryParse(_itemDangSua.SubItems[2].Text, out int l) ? l : 0;

            frmNV frm = new frmNV(maNV, tenNV, luongCB);
            frm.OnNVSaved += Frm_OnNVSaved;
            frm.ShowDialog();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if(lvNV.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui long chon NV de xoa!");
                return;
            }

            if(MessageBox.Show("Ban co chac muon xoa NV nay?","xac nhan",
               MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                lvNV.Items.Remove(lvNV.SelectedItems[0]);
            }
        }
        private void Frm_OnNVSaved(string maNV, string tenNV, int luongCB)
        {
            //throw new NotImplementedException();
            if (_itemDangSua != null)
            {
                // Sửa: cập nhật SubItems của item hiện tại
                _itemDangSua.SubItems[0].Text = maNV;
                _itemDangSua.SubItems[1].Text = tenNV;
                _itemDangSua.SubItems[2].Text = luongCB.ToString();
                _itemDangSua = null;
            }
            else
            {
                // Thêm mới: tạo ListViewItem mới
                string[] arr = { maNV, tenNV, luongCB.ToString() };
                ListViewItem item = new ListViewItem(arr);
                lvNV.Items.Add(item);
            }
        }
    }
}
