namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            FırınOluştur(new Size(50,50));
        }

        public void ButtonOluştur(Point lokasyon, Size ebat, string içerik)
        {
            var button = new Button();
            button.Text = içerik;
            button.Location = lokasyon;
            button.Size = ebat;

            this.Controls.Add(button);
        }

        public void FırınOluştur(Size ebat)
        {
            //KUTULAR 10x10 PİXEL OLACAK
            var kutuEbat = 80;
            var offset = 30;

            for (int x = 0; x< ebat.Width; x++)
            {   
                for(int y=0; y < ebat.Height; y++)
                {
                    ButtonOluştur(new Point((x * kutuEbat)+offset, (y * kutuEbat)+offset),new Size(kutuEbat,kutuEbat),$"x:{x} y:{y}");


                    // 0,0
                    // 0,80+30=110
                    // 0,110+30=140
                }
            } 
        }
    }
}
