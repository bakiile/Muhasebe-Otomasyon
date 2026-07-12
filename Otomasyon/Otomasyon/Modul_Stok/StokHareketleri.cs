using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Otomasyon.StokModul
{
    public partial class frm_StokHareketleri : DevExpress.XtraEditors.XtraForm
    {
        Fonksiyonlar.StokDatabaseDataContext db = Fonksiyonlar.DbContextFactory.Create();
        Fonksiyonlar.FormYonetici formRouter = new Fonksiyonlar.FormYonetici();
        string stokKodu = "";

        public frm_StokHareketleri()
        {
            InitializeComponent();
        }

        private void Frm_StokHareketleri_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Txt_StokKodu_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            formRouter.StokListesiAc(true);
            int stokId = frm_Anasayfa.AktarilanID;
            frm_Anasayfa.AktarilanID = -1;

            if (stokId > -1)
            {
                var stok = db.TBL_STOKLAR.First(t => t.STOKID == stokId);
                stokKodu = stok.STOKKODU;
                txt_StokKodu.Text = stok.STOKKODU;
                txt_StokAdi.Text = stok.STOKADI;
                Listele();
            }
        }

        private void Btn_TumunuGoster_Click(object sender, EventArgs e)
        {
            stokKodu = "";
            txt_StokKodu.Text = "";
            txt_StokAdi.Text = "";
            Listele();
        }

        void Listele()
        {
            var liste = from t in db.TBL_STOKHAREKETLERI
                        where stokKodu == "" || t.STOKKODU == stokKodu
                        orderby t.SAVEDATE descending
                        select t;
            gridControl1.DataSource = liste.ToList();
        }
    }
}
