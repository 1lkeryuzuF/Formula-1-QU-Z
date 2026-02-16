using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bilgi_Yarismasi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
          
            InitializeComponent();
        }
        int soruno = 0, dogru = 0, yanlis = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = true;
            label6.Text = button1.Text;
            if (label6.Text == label7.Text)
            { dogru++;
                label5.Text = dogru.ToString();
                pictureBox3.Visible = true;
            }
            else
            { yanlis++;
                label4.Text = yanlis.ToString();
                pictureBox2.Visible = true;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = true;
            label6.Text = button2.Text;
            if (label6.Text == label7.Text)
            {
                dogru++;
                label5.Text = dogru.ToString();
                pictureBox3.Visible = true;
            }
            else
            {
                yanlis++;
                label4.Text = yanlis.ToString();
                pictureBox2.Visible = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1.Enabled=false;
            button2.Enabled=false;
            button3.Enabled=false;
            button4.Enabled=false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            button1.Enabled=true;
            button2.Enabled=true;
            button3.Enabled=true;
            button4.Enabled=true;
            button5.Enabled=false;
            pictureBox2.Visible=false;
            pictureBox3.Visible=false;
            soruno++;
            label8.Text=soruno.ToString();
            if (soruno == 1)
            {
                richTextBox1.Text = "Formula1' de en son emekli olan pilot kimdir ve hangi sezonda emekli olmuştur?";
                button1.Text = "2021-22: Sebastian Vettel";
                button2.Text = "2010-11: Lewis Hamilton";
                button3.Text = "1999-00: Kimi Räikonenn";
                button4.Text = "2023-24: Fernando Alonso";
                label7.Text = "2021-22: Sebastian Vettel";
            }
            if (soruno == 2)
            {
                richTextBox1.Text = "″Buz Adam″ lakabıyla tanılan Formula1 pilotu kimdir?";
                button1.Text = "Aryton Senna";
                button2.Text = "Max Vertappen";
                button3.Text = "Kimi Räikonenn";
                button4.Text = "Michael Schumaher";
                label7.Text = "Kimi Räikonenn";
            }
            if (soruno == 3)
            {
                richTextBox1.Text = "Formula1 2022-2023 sezonunu kim ve hangi takım kazandı?";
                button1.Text = "Fernando Alonso (Aston Martin F1 Team)";
                button2.Text = "Max Verstappen (Red Bull Racing)";
                button3.Text = "Lewis Hamilton (Mercedes AMG F1 Team";
                button4.Text = "Charles Leclerc (Scuderia Ferrari)";
                label7.Text = "Max Verstappen (Red Bull Racing)";
            }
            if (soruno == 4)
            {
                richTextBox1.Text = "7 sezon üst üste şampiyon olan pilot kimdir?";
                button1.Text = "Max Verstappen";
                button2.Text = "Charles Leclerc";
                button3.Text = "Lewis Hamilton";
                button4.Text = "Lando Norris";
                label7.Text = "Lewis Hamilton";
            }
            if (soruno == 5)
            {
                richTextBox1.Text = "Dünya'da ″Formula1″ denince ilk akla gelen F1 pilotu kimdir?";
                button1.Text = "Michael Schumaher";
                button2.Text = "Daniel Riccardo";
                button3.Text = "Oscar Piastri";
                button4.Text = "Lando Norris";
                label7.Text = "Michael Schumaher";
            }
            if (soruno == 6)
            {
                richTextBox1.Text = "Formula1 Türkiye'deki ilk yarış hangi sezondu?";
                button1.Text = "2004-2005";
                button2.Text = "2007-2008";
                button3.Text = "2019-2020";
                button4.Text = "20010-2011";
                label7.Text = "2004-2005";
            }
            if (soruno == 7)
            {
                richTextBox1.Text = "Formula1 2022-2023 sezonu hangi ülkede bitti?";
                button1.Text = "Almanya";
                button2.Text = "BAE (Birleşik Arap Emirlikleri)";
                button3.Text = "İtalya";
                button4.Text = "Japonya";
                label7.Text = "BAE (Birleşik Arap Emirlikleri)";
            }
            if (soruno == 8)
            {
                richTextBox1.Text = "Formula1'in en eski takımı hangisidir?";
                button1.Text = "Mercedes";
                button2.Text = "Ferrari";
                button3.Text = "Williams";
                button4.Text = "Alpine";
                label7.Text = "Ferrari";
            }
            if (soruno == 9)
            {
                richTextBox1.Text = "Formula1 tarihindeki ilk yarış hangi yıl düzenlendi?";
                button1.Text = "1945";
                button2.Text = "1968";
                button3.Text = "1980";
                button4.Text = "1950";
                label7.Text = "1950";
            }
            if (soruno == 10)
            {
                richTextBox1.Text = "Tüm zamanların en iyi Formula1 takımı hangi takımdır?";
                button1.Text = "Alpine F1 Team";
                button2.Text = "Williams Racing";
                button3.Text = "Mercedes AMG F1 Team";
                button4.Text = "Mclaren F1 Team";
                label7.Text = "Williams Racing";
            }
            if (soruno == 11)
            {
                richTextBox1.Text = "Formula1 kaç takım vardır?";
                button1.Text = "20";
                button2.Text = "10";
                button3.Text = "5";
                button4.Text = "15";
                label7.Text = "10";
            }
            if (soruno == 12)
            {
                richTextBox1.Text = "Formula1'deki en hızlı pit-stop kaç saniyedir?";
                button1.Text = "2.0sn";
                button2.Text = "5.4sn";
                button3.Text = "1.8sn";
                button4.Text = "3.9sn";
                label7.Text = "1.8sn";
            }
            if (soruno == 13)
            {
                richTextBox1.Text = "Formula1'deki en 'YAVAŞ' pit-stop süresi ne kadardır?";
                button1.Text = "43 saat";
                button2.Text = "10.5sn";
                button3.Text = "30dk";
                button4.Text = "24 saat";
                label7.Text = "43 saat";
            }
            if (soruno == 14)
            {
                richTextBox1.Text = "Formula1'deki en yaşlı pilot kimdir?";
                button1.Text = "Juan Manuel Fangio";
                button2.Text = "Niki Lauda";
                button3.Text = "Fernando Alonso";
                button4.Text = "Daniel Riccardo";
                label7.Text = "Juan Manuel Fangio";
            }
            if (soruno == 15)
            {
                richTextBox1.Text = "Formula1 2022-2023 sezonu hangi ülkede başladı?";
                button1.Text = "Amerika";
                button2.Text = "Bahreyn";
                button3.Text = "Hindistan";
                button4.Text = "Danimarka";
                label7.Text = "Bahreyn";
            }
            if (soruno == 16)
            {
                richTextBox1.Text = "Formula1' de kullanılan lastik sayısı kaçtır?";
                button1.Text = "5";
                button2.Text = "2";
                button3.Text = "3";
                button4.Text = "6";
                label7.Text = "5";
            }
            if (soruno == 17)
            {
                richTextBox1.Text = "YARŞINIZ BİTTİ" + " " + label5.Text + " " + "DOĞRU" + " " + label4.Text + " " + "YANLIŞ" + " " + "TEBRİKLER";
                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = true;
                label8.Text = null;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        
        private void button3_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = true;
            label6.Text = button3.Text;
            if (label6.Text == label7.Text)
            {
                dogru++;
                label5.Text = dogru.ToString();
                pictureBox3.Visible = true;
            }
            else
            {
                yanlis++;
                label4.Text = yanlis.ToString();
                pictureBox2.Visible = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = true;
            label6.Text = button4.Text;
            if (label6.Text == label7.Text)
            {
                dogru++;
                label5.Text = dogru.ToString();
                pictureBox3.Visible = true;
            }
            else
            {
                yanlis++;
                label4.Text = yanlis.ToString();
                pictureBox2.Visible = true;
            }
        }
    }
}
