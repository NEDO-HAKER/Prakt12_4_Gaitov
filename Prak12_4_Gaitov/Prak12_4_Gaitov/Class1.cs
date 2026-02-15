using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Prak12_4_Gaitov
{
    public class Room
    {
        public double wall_length;
        public double wall_width;
        public double wall_height;
        public int count_window;
        public double window_height;
        public double window_width;
        public double price_room_1m;


        public double Square_room()
        {
            double square = wall_width * wall_length;
            return square;
        }
        public double Volume_room()
        {
            double volume = wall_width * wall_height * wall_length;
            return volume;
        }
        public string Info_room()
        {
            return $"Длина стен: {wall_length} Ширина стен: {wall_width} Высота стен: {wall_height} Количество окон {count_window}";
        }
        public int Count_Wallpaper_10m()
        {
            double window_S = window_height * window_width;
            window_S *= count_window;
            double P = (wall_length + wall_width) * 2;
            double S = P * wall_height;
            S -= window_S;
            return (int)Math.Ceiling(S / 10);
        }
        public int Count_Wallpaper_15m()
        {
            double window_S = window_height * window_width;
            window_S *= count_window;
            double P = (wall_length + wall_width) * 2;
            double S = P * wall_height;
            S -= window_S;
            return (int)Math.Ceiling(S / 15);
        }
        public double Price_room()
        {
            double square = wall_width * wall_length;
            return square * price_room_1m;
        }
    }
}
