namespace Pomodoro
{
    public partial class Form1 : Form
    {

        int timeLeft = 1500; // Baþlangýç 25 dk
        bool isRunning = false; // Sayacýn çalýþýp çalýþmadýðýný kontrol eden flag
        List<Session> sessionList = new List<Session>(); // Recordlarý tutan list

        int initialTime = 0; // Sayacýn ilk baþladýðý deðeri tutacak

        public Form1()
        {
            InitializeComponent(); // Constructor (Yapýcý) method
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0) // Eðer süre sýfýrlanmadýysa - RESETE BASILMADIYSA
            {
                timeLeft--; // Süreyi 1 sn azalt (Sayaç)
                TimeSpan timeSpan = TimeSpan.FromSeconds(timeLeft); // Saniyeyi Saat:Dakika:Saniye formatýna çeviren sýnýf.
                labelTime.Text = timeSpan.ToString(@"hh\:mm\:ss"); // Yazdýr
            }
            else // Süre sýfýrlandýysa
            {
                timer1.Stop(); // Sayacý durdur
                // ...
                buttonStart.Enabled = true; // Butonlarýn durumunu güncelle
                buttonStop.Enabled = false;

                numericDuration.Enabled = true; // Süre deðiþtirme kilidini aç

                SaveSession(); // Biten eventi kaydet
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (buttonStart.Text == "Start") // Bu kontrolü yapmazsak Pause-Resume yapýnca süreyi bozarýz.
            {
                initialTime = timeLeft; // Örn: 1500 saniyeyi hafýzaya al
            }

            timer1.Start(); // Zamanlayýcýyý baþlat
            buttonStart.Enabled = false; // Zamanlayýcý aktifken starta tekrar basýlmasýn
            buttonStop.Enabled = true;

            buttonStop.Text = "Pause"; 
            numericDuration.Enabled = false; // Süre deðiþtirme kilidi kapalý
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            timer1.Stop(); // Sayacý durdur

            if (timeLeft < initialTime) // Sadece eðer Start'a basýlmýþsa (süre azalmýþsa) kaydet
            {
                SaveSession();
            }

            // Butonlarý baþlangýç ayarlarýna döndür.
            buttonStart.Enabled = true;
            buttonStart.Text = "Start";
            buttonStop.Enabled = false;
            buttonStop.Text = "Pause";
            buttonStop.BackColor = Color.LightGray;
            numericDuration.Enabled = true;
        }

        private void SaveSession()
        {
            string gorevAdi = textBoxTask.Text; // Text box'dan Event adýný al
            if (string.IsNullOrEmpty(gorevAdi)) gorevAdi = "Unnamed Event"; // Boþ býrakýldýysa

            int gecenSaniye = initialTime - timeLeft; // Ne kadar çalýþýldýðýný hesapla (Baþlangýç süresi - Kalan süre)
            if (gecenSaniye < 60) return; // 1 dakikadan azsa kaydetmesin
                                          // 
            TimeSpan t = TimeSpan.FromSeconds(gecenSaniye); // Saniyeyi saat-dakika parçalarýna ayýrýr
            string sureYazisi = ""; // Ýçine süreni yazýlacaðý boþ string oluþturulur

            if (t.Hours > 0) // Eðer saat varsa "X Hour" yaz
            {
                sureYazisi += $"{t.Hours} Hour";
            }

            else // Dakikayý da ekle
            {
                sureYazisi += $"{t.Minutes} Min";
            }

            //OOP KISMI
            Session newSession = new Session(); // Yeni bir Session nesnesi oluþtur
            newSession.TaskName = gorevAdi;
            newSession.Date = DateTime.Now;
            newSession.DurationMinutes = (int)t.TotalMinutes; // Toplam dakikayý sayý olarak tutabiliriz
            newSession.Type = "Work";

            sessionList.Add(newSession); // Listeye ekle (Veritabaný mantýðý). // session list ramdeki sanal dosya klasörü

            // Ekrana yazdýr: MATH => 1 hour 15 min
            listBoxHistory.Items.Add($"{gorevAdi.ToUpper()} => {sureYazisi}"); // Arayüzdeki listboxa ekle
        }

        private void EkraniOrtala()
        {
            // Formun geniþliðinden panelin geniþliðini çýkarýp 2'ye bölüyoruz (Yatay Ortalama)
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;

            // Formun yüksekliðinden panelin yüksekliðini çýkarýp 2'ye bölüyoruz (Dikey Ortalama)
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            buttonStop.Enabled = false; // Baþlangýçta mola verilemez
            buttonStop.Text = "Pause";  // Pause butonu deðiþken olduðu için baþlangýçta tanýmlýyoruz

            EkraniOrtala();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled == true) // Eðer Timer çalýþýyorsa -> DURDUR (PAUSE)
            {
                timer1.Stop();
                buttonStop.Text = "Resume"; // Stop'a basýldýðýnda yazýyý Resume yap
                buttonStop.BackColor = Color.LightSalmon; 
            }

            else  // Eðer Timer durmuþsa -> DEVAM ET (RESUME)
            {
                timer1.Start();
                buttonStop.Text = "Pause"; // Resume'ye basýldýðýnda yazýyý Stop yap
                buttonStop.BackColor = Color.LightBlue; 
            }
        }

        private void numericDuration_ValueChanged(object sender, EventArgs e) // Kutudaki deðeri alýp timeLeft'i günceller.
        {
            int dakika = (int)numericDuration.Value;
            timeLeft = dakika * 60;

            TimeSpan timeSpan = TimeSpan.FromSeconds(timeLeft);
            labelTime.Text = timeSpan.ToString(@"hh\:mm\:ss");
        }

        private void listBoxHistory_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listBoxHistory.SelectedIndex != -1) // Eðer boþ bir yere deðil de, bir satýra týklandýysa (-1 deðilse):
            {
                DialogResult cevap = MessageBox.Show("Are you sure you want to delete this record?", // Emin misin diye sor?
                                                     "Delete Record",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes)
                {
                    int secilenIndex = listBoxHistory.SelectedIndex;
                    sessionList.RemoveAt(secilenIndex); // Hem arka plandaki listeden (sessionList) sil
                    listBoxHistory.Items.RemoveAt(secilenIndex); // Hem de ekrandaki listeden (ListBox) sil.
                }
            }
        }

        private void Form1_Resize(object sender, EventArgs e) // Tam ekrana aldýðýmýzda ekranda ortalama saðlar
        {
            EkraniOrtala();
        }
    }

    public class Session
    {
        public string? TaskName { get; set; }  // (?) boþ olabilir  
        public DateTime Date { get; set; }
        public int DurationMinutes { get; set; }
        public string? Type { get; set; }  // (?) boþ olabilir        
    }
}
