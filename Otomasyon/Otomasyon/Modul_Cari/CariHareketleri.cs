using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Otomasyon.CariModul
{
    public partial class frm_CariHareketleri : DevExpress.XtraEditors.XtraForm
    {
        Fonksiyonlar.StokDatabaseDataContext db = Fonksiyonlar.DbContextFactory.Create();
        Fonksiyonlar.FormYonetici formRouter = new Fonksiyonlar.FormYonetici();
        int cariID = -1;

        public frm_CariHareketleri()
        {
            InitializeComponent();
        }

        private void Frm_CariHareketleri_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Txt_CariKodu_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            formRouter.CariListesiAc(true);
            cariID = frm_Anasayfa.AktarilanID;
            frm_Anasayfa.AktarilanID = -1;

            if (cariID > -1)
            {
                var cari = db.TBL_CARILER.First(t => t.CARIID == cariID);
                txt_CariKodu.Text = cari.CARIKODU;
                txt_CariAdi.Text = cari.CARIADI;
                Listele();
            }
        }

        private void Btn_TumunuGoster_Click(object sender, EventArgs e)
        {
            cariID = -1;
            txt_CariKodu.Text = "";
            txt_CariAdi.Text = "";
            Listele();
        }

        void Listele()
        {
            var liste = from h in db.TBL_CARIHAREKETLERI
                        join c in db.TBL_CARILER on h.CARIID equals c.CARIID into cariJoin
                        from c in cariJoin.DefaultIfEmpty()
                        where cariID == -1 || h.CARIID == cariID
                        orderby h.TARIH descending
                        select new
                        {
                            h.ID,
                            c.CARIKODU,
                            c.CARIADI,
                            h.EVRAKTURU,
                            h.TARIH,
                            h.BORC,
                            h.ALACAK,
                            h.TIP,
                            h.ACIKLAMA
                        };
            gridControl1.DataSource = liste.ToList();
        }
    }
}
