using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Prak12_4_Gaitov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "" && textBox5.Text != "" && textBox6.Text != "" && textBox7.Text != "")
                {
                    if (Convert.ToDouble(textBox1.Text) > 0 && Convert.ToDouble(textBox2.Text) > 0 && Convert.ToDouble(textBox3.Text) > 0 && Convert.ToDouble(textBox4.Text) >= 0 && Convert.ToDouble(textBox5.Text) >= 0 && Convert.ToDouble(textBox6.Text) >= 0 && Convert.ToDouble(textBox7.Text) > 0)
                    {
                        Room room1 = new Room();
                        Room room2 = new Room();
                        Room room3 = new Room();
                        Room room4 = new Room();
                        Room room5 = new Room();
                        Room room6 = new Room();
                        Room room7 = new Room();
                        Room room8 = new Room();
                        Room room9 = new Room();
                        Room room10 = new Room();
                        Room[] A = new Room[10];
                        if (radioButton1.Checked)
                        {
                            room1.wall_length = Convert.ToDouble(textBox1.Text);
                            room1.wall_width = Convert.ToDouble(textBox2.Text);
                            room1.wall_height = Convert.ToDouble(textBox3.Text);
                            room1.count_window = Convert.ToInt32(textBox4.Text);
                            room1.window_height = Convert.ToDouble(textBox5.Text);
                            room1.window_width = Convert.ToDouble(textBox6.Text);
                            room1.price_room_1m = Convert.ToDouble(textBox7.Text);
                            label10.Text = $"{room1.Square_room()} м^2";
                            label11.Text = $"{room1.Volume_room()} м^3";
                            label12.Text = $"{room1.Info_room()}";
                            label13.Text = $"{room1.Count_Wallpaper_10m()} рулонов";
                            label14.Text = $"{room1.Price_room()} цена комнаты";

                        }
                        else if (radioButton2.Checked)
                        {
                            room1.wall_length = Convert.ToDouble(textBox1.Text);
                            room1.wall_width = Convert.ToDouble(textBox2.Text);
                            room1.wall_height = Convert.ToDouble(textBox3.Text);
                            room1.count_window = Convert.ToInt32(textBox4.Text);
                            room1.window_height = Convert.ToDouble(textBox5.Text);
                            room1.window_width = Convert.ToDouble(textBox6.Text);
                            room1.price_room_1m = Convert.ToDouble(textBox7.Text);
                            label10.Text = $"{room1.Square_room()} м^2";
                            label11.Text = $"{room1.Volume_room()} м^3";
                            label12.Text = $"{room1.Info_room()}";
                            label13.Text = $"{room1.Count_Wallpaper_15m()} рулонов";
                            label14.Text = $"{room1.Price_room()} цена комнаты";
                        }
                        else MessageBox.Show("Выберите длину рулона обоев", "Ошибка");
                        label9.Visible = true;
                    }
                    else MessageBox.Show("Данные не могут быть отрицательными", "Ошибка");
                }
                else MessageBox.Show("Заполните пустые поля", "Ошибка");
            }
            catch
            {
                MessageBox.Show("Данные ведены некорректно", "Ошибка");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex > -1)
            {
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox7.Text = "";
                label10.Text = "";
                label11.Text = "";
                label12.Text = "";
                label13.Text = "";
                label14.Text = "";

            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
