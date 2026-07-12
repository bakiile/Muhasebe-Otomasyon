using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Otomasyon
{
    public partial class frm_BaglantiAyar : DevExpress.XtraEditors.XtraForm
    {
        public frm_BaglantiAyar()
        {
            InitializeComponent();
        }

        private void Chk_YeniGiris_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = chk_YeniGiris.Checked;
            txt_VeriTabani.Enabled = enabled;
            txt_Sifre.Enabled = enabled;
            txt_Sunucu.Enabled = enabled;
            txt_KullaniciID.Enabled = enabled;
            btn_YeniAyar.Enabled = enabled;
        }

        private void Btn_YeniAyar_Click(object sender, EventArgs e)
        {
            Fonksiyonlar.ConnectionHelper.SaveConnectionSettings(
                txt_Sunucu.Text.Trim(),
                txt_VeriTabani.Text.Trim(),
                txt_KullaniciID.Text.Trim(),
                txt_Sifre.Text.Trim());
            this.Close();
        }

        private void Frm_BaglantiAyar_Load(object sender, EventArgs e)
        {
            labelControl6.Text = Fonksiyonlar.ConnectionHelper.BuildDisplayConnectionString();
        }
    }
}
