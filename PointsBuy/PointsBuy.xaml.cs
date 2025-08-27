using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PointsBuy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonStrUp_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxStr.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Strength";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxStrAd.Text);
            
            StatUp(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxStr.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtStrMod.Text = mod;
            TxtBoxStrTotal.Text = stat;
        }

        private void ButtonStrDown_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxStr.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Strength";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxStrAd.Text);

            StatDown(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxStr.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtStrMod.Text = mod;
            TxtBoxStrTotal.Text = stat;
        }

        private void ButtonDexUp_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxDex.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Dexterity";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxDexAd.Text);

            StatUp(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxDex.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtDexMod.Text = mod;
            TxtBoxDexTotal.Text = stat;
        }

        private void ButtonDexDown_Copy_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxDex.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Dexterity";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxDexAd.Text);

            StatDown(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxDex.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtDexMod.Text = mod;
            TxtBoxDexTotal.Text = stat;
        }

        private void ButtonConUp_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxCon.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Constitution";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxConAd.Text);

            StatUp(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxCon.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtConMod.Text = mod;
            TxtBoxConTotal.Text = stat;
        }

        private void ButtonConDown_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxCon.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Constitution";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxConAd.Text);

            StatDown(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxCon.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtConMod.Text = mod;
            TxtBoxConTotal.Text = stat;
        }

        private void ButtonIntUp_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxInt.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Intelligence";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxIntAd.Text);

            StatUp(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxInt.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtIntMod.Text = mod;
            TxtBoxIntTotal.Text = stat;
        }

        private void ButtonIntDown_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxInt.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Intelligence";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxIntAd.Text);

            StatDown(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxInt.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtIntMod.Text = mod;
            TxtBoxIntTotal.Text = stat;
        }

        private void ButtonWisUp_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxWis.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Wisdom";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxWisAd.Text);

            StatUp(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxWis.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtWisMod.Text = mod;
            TxtBoxWisTotal.Text = stat;
        }

        private void ButtonWisDown_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxWis.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Wisdom";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxWisAd.Text);

            StatDown(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxWis.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtWisMod.Text = mod;
            TxtBoxWisTotal.Text = stat;
        }

        private void ButtonChaUp_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxCha.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Charisma";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxChaAd.Text);

            StatUp(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxCha.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtChaMod.Text = mod;
            TxtBoxChaTotal.Text = stat;
        }

        private void ButtonChaDown_Click(object sender, RoutedEventArgs e)
        {
            int total = Convert.ToInt32(TxtBoxAvailablePoints.Text);
            int att = Convert.ToInt32(TxtBoxCha.Text);
            bool? checkStandard = RadioStandard.IsChecked;
            bool? checkFrank = RadioFrank.IsChecked;
            string ability = "Charisma";
            string message;
            string mod;
            string stat;
            int adj;

            ZeroCheck();

            adj = Convert.ToInt32(TxtBoxChaAd.Text);

            StatDown(checkStandard, checkFrank, att, total, ability, out att, out message, out total);
            Update(att, adj, out mod, out stat);

            TxtBoxCha.Text = Convert.ToString(att);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = message;
            TxtChaMod.Text = mod;
            TxtBoxChaTotal.Text = stat;

        }

        private void ButtonRandomize_Click(object sender, RoutedEventArgs e)
        {
            int total = 0;
            int[] values = new int[] { };
            int[] stats = new int[] { };
            int att1 = 0;
            int att2 = 0;
            int att3 = 0;
            int att4 = 0;
            int att5 = 0;
            int att6 = 0;
            string mod;
            string stat;
            ZeroCheck();
            int count = 0;

            if (RadioStandard.IsChecked == true)
            {
                Random rnd = new Random();
                total = 27;
                values = new int[] { 0, 1, 2, 3, 4, 5, 7, 9 };
                stats = new int[] { 8, 9, 10, 11, 12, 13, 14, 15 };
                
                do
                {
                    att1 = values[rnd.Next(8)];
                    att2 = values[rnd.Next(8)];
                    att3 = values[rnd.Next(8)];
                    att4 = values[rnd.Next(8)];
                    att5 = values[rnd.Next(8)];
                    att6 = values[rnd.Next(8)];

                } while (total - (att1 + att2 + att3 + att4 + att5 + att6) != 0);                               
            }
            else if (RadioFrank.IsChecked == true)
            {
                Random rnd = new Random();
                total = 33;
                values = new int[] { -3, -1, 0, 1, 2, 3, 4, 5, 7, 9, 11, 14 };
                stats = new int[] { 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17 };                
                
                do
                {
                    att1 = values[rnd.Next(12)];
                    att2 = values[rnd.Next(12)];
                    att3 = values[rnd.Next(12)];
                    att4 = values[rnd.Next(12)];
                    att5 = values[rnd.Next(12)];
                    att6 = values[rnd.Next(12)];
                    count++;

                } while (total - (att1 + att2 + att3 + att4 + att5 + att6) != 0);
            }

            total = 0;
            TxtBoxStr.Text = Convert.ToString(stats[Array.IndexOf(values, att1)]);
            TxtBoxDex.Text = Convert.ToString(stats[Array.IndexOf(values, att2)]);
            TxtBoxCon.Text = Convert.ToString(stats[Array.IndexOf(values, att3)]);
            TxtBoxInt.Text = Convert.ToString(stats[Array.IndexOf(values, att4)]);
            TxtBoxWis.Text = Convert.ToString(stats[Array.IndexOf(values, att5)]);
            TxtBoxCha.Text = Convert.ToString(stats[Array.IndexOf(values, att6)]);
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = "Stats Array Randomized. Tried " + count + " times.";
            Update(Convert.ToInt32(TxtBoxStr.Text), Convert.ToInt32(TxtBoxStrAd.Text), out mod, out stat);
            TxtStrMod.Text = mod;
            TxtBoxStrTotal.Text = stat;
            Update(Convert.ToInt32(TxtBoxDex.Text), Convert.ToInt32(TxtBoxDexAd.Text), out mod, out stat);
            TxtDexMod.Text = mod;
            TxtBoxDexTotal.Text = stat;
            Update(Convert.ToInt32(TxtBoxCon.Text), Convert.ToInt32(TxtBoxConAd.Text), out mod, out stat);
            TxtConMod.Text = mod;
            TxtBoxConTotal.Text = stat;
            Update(Convert.ToInt32(TxtBoxInt.Text), Convert.ToInt32(TxtBoxIntAd.Text), out mod, out stat);
            TxtIntMod.Text = mod;
            TxtBoxIntTotal.Text = stat;
            Update(Convert.ToInt32(TxtBoxWis.Text), Convert.ToInt32(TxtBoxWisAd.Text), out mod, out stat);
            TxtWisMod.Text = mod;
            TxtBoxWisTotal.Text = stat;
            Update(Convert.ToInt32(TxtBoxCha.Text), Convert.ToInt32(TxtBoxChaAd.Text), out mod, out stat);
            TxtChaMod.Text = mod;
            TxtBoxChaTotal.Text = stat;

        }

        private void ButtonReset_Click(object sender, RoutedEventArgs e)
        {
            int total = 0;
            if (RadioStandard.IsChecked == true)
                total = 27;
            else if (RadioFrank.IsChecked == true)
                total = 33;



            TxtBoxStr.Text = "8";
            TxtBoxDex.Text = "8";
            TxtBoxCon.Text = "8";
            TxtBoxInt.Text = "8";
            TxtBoxWis.Text = "8";
            TxtBoxCha.Text = "8";
            TxtStrMod.Text = "-1";
            TxtDexMod.Text = "-1";
            TxtConMod.Text = "-1";
            TxtIntMod.Text = "-1";
            TxtWisMod.Text = "-1";
            TxtChaMod.Text = "-1";
            TxtBoxStrTotal.Text = "8";
            TxtBoxDexTotal.Text = "8";
            TxtBoxConTotal.Text = "8";
            TxtBoxIntTotal.Text = "8";
            TxtBoxWisTotal.Text = "8";
            TxtBoxChaTotal.Text = "8";
            TxtBoxStrAd.Text = "0";
            TxtBoxDexAd.Text = "0";
            TxtBoxConAd.Text = "0";
            TxtBoxIntAd.Text = "0";
            TxtBoxWisAd.Text = "0";
            TxtBoxChaAd.Text = "0";
            TxtBoxAvailablePoints.Text = Convert.ToString(total);
            TxtBoxComment.Text = "Application reset to Default";
        }

        private void RadioStandard_Checked(object sender, RoutedEventArgs e)
        {
            ButtonReset_Click(sender, e);
            TxtBoxComment.Text = "Standard";
        }

        private void RadioFrank_Checked(object sender, RoutedEventArgs e)
        {
            ButtonReset_Click(sender, e);
            TxtBoxComment.Text = "Frank's Method";
        }

        private void ChkBoxAdvanced_Clicked(object sender, RoutedEventArgs e)
        {
            if (ChkBoxAdvanced.IsChecked == true)
            {
                TxtStrMod.Visibility = Visibility.Visible;
                TxtDexMod.Visibility = Visibility.Visible;
                TxtConMod.Visibility = Visibility.Visible;
                TxtIntMod.Visibility = Visibility.Visible;
                TxtWisMod.Visibility = Visibility.Visible;
                TxtChaMod.Visibility = Visibility.Visible;
                TxtBoxStrAd.Visibility = Visibility.Visible;
                TxtBoxDexAd.Visibility = Visibility.Visible;
                TxtBoxConAd.Visibility = Visibility.Visible;
                TxtBoxIntAd.Visibility = Visibility.Visible;
                TxtBoxWisAd.Visibility = Visibility.Visible;
                TxtBoxChaAd.Visibility = Visibility.Visible;
                TxtBoxStrTotal.Visibility = Visibility.Visible;
                TxtBoxDexTotal.Visibility = Visibility.Visible;
                TxtBoxConTotal.Visibility = Visibility.Visible;
                TxtBoxIntTotal.Visibility = Visibility.Visible;
                TxtBoxWisTotal.Visibility = Visibility.Visible;
                TxtBoxChaTotal.Visibility = Visibility.Visible;
                TxtMisc.Visibility = Visibility.Visible;
                TxtMod.Visibility = Visibility.Visible;
                TxtTotal.Visibility = Visibility.Visible;
                TxtInstructions.Visibility = Visibility.Visible;
            }
            else if (ChkBoxAdvanced.IsChecked == false)
            {
                TxtStrMod.Visibility = Visibility.Hidden;
                TxtDexMod.Visibility = Visibility.Hidden;
                TxtConMod.Visibility = Visibility.Hidden;
                TxtIntMod.Visibility = Visibility.Hidden;
                TxtWisMod.Visibility = Visibility.Hidden;
                TxtChaMod.Visibility = Visibility.Hidden;
                TxtBoxStrAd.Visibility = Visibility.Hidden;
                TxtBoxDexAd.Visibility = Visibility.Hidden;
                TxtBoxConAd.Visibility = Visibility.Hidden;
                TxtBoxIntAd.Visibility = Visibility.Hidden;
                TxtBoxWisAd.Visibility = Visibility.Hidden;
                TxtBoxChaAd.Visibility = Visibility.Hidden;
                TxtBoxStrTotal.Visibility = Visibility.Hidden;
                TxtBoxDexTotal.Visibility = Visibility.Hidden;
                TxtBoxConTotal.Visibility = Visibility.Hidden;
                TxtBoxIntTotal.Visibility = Visibility.Hidden;
                TxtBoxWisTotal.Visibility = Visibility.Hidden;
                TxtBoxChaTotal.Visibility = Visibility.Hidden;
                TxtMisc.Visibility = Visibility.Hidden;
                TxtMod.Visibility = Visibility.Hidden;
                TxtTotal.Visibility = Visibility.Hidden;
                TxtInstructions.Visibility = Visibility.Hidden;
            }
        }

        private void TxtBoxStrAd_TextChanged(object sender, TextChangedEventArgs e)
        {
            string mod;
            string stat;
            if (double.TryParse(TxtBoxStrAd.Text, out _) == true)
            {
                Update(Convert.ToInt32(TxtBoxStr.Text), Convert.ToInt32(TxtBoxStrAd.Text), out mod, out stat);

                TxtBoxStrTotal.Text = stat;
                TxtStrMod.Text = mod;
            }
            else if (double.TryParse(TxtBoxStrAd.Text, out _) == false && TxtBoxStrAd.Text != "" && TxtBoxStrAd.Text != "-")
                TxtBoxStrAd.Text = "0";
        }

        private void TxtBoxDexAd_TextChanged(object sender, TextChangedEventArgs e)
        {
            string mod;
            string stat;
            if (double.TryParse(TxtBoxDexAd.Text, out _) == true)
            {
                Update(Convert.ToInt32(TxtBoxDex.Text), Convert.ToInt32(TxtBoxDexAd.Text), out mod, out stat);

                TxtBoxDexTotal.Text = stat;
                TxtDexMod.Text = mod;
            }
            else if (double.TryParse(TxtBoxDexAd.Text, out _) == false && TxtBoxDexAd.Text != "" && TxtBoxDexAd.Text != "-")
                TxtBoxDexAd.Text = "0";
        }

        private void TxtBoxConAd_TextChanged(object sender, TextChangedEventArgs e)
        {
            string mod;
            string stat;
            if (double.TryParse(TxtBoxConAd.Text, out _) == true)
            {
                Update(Convert.ToInt32(TxtBoxCon.Text), Convert.ToInt32(TxtBoxConAd.Text), out mod, out stat);

                TxtBoxConTotal.Text = stat;
                TxtConMod.Text = mod;
            }
            else if (double.TryParse(TxtBoxConAd.Text, out _) == false && TxtBoxConAd.Text != "" && TxtBoxConAd.Text != "-")
                TxtBoxConAd.Text = "0";
        }

        private void TxtBoxIntAd_TextChanged(object sender, TextChangedEventArgs e)
        {
            string mod;
            string stat;
            if (double.TryParse(TxtBoxIntAd.Text, out _) == true)
            {
                Update(Convert.ToInt32(TxtBoxInt.Text), Convert.ToInt32(TxtBoxIntAd.Text), out mod, out stat);

                TxtBoxIntTotal.Text = stat;
                TxtIntMod.Text = mod;
            }
            else if (double.TryParse(TxtBoxIntAd.Text, out _) == false && TxtBoxIntAd.Text != "" && TxtBoxIntAd.Text != "-")
                TxtBoxIntAd.Text = "0";
        }

        private void TxtBoxWisAd_TextChanged(object sender, TextChangedEventArgs e)
        {
            string mod;
            string stat;
            if (double.TryParse(TxtBoxWisAd.Text, out _) == true)
            {
                Update(Convert.ToInt32(TxtBoxWis.Text), Convert.ToInt32(TxtBoxWisAd.Text), out mod, out stat);

                TxtBoxWisTotal.Text = stat;
                TxtWisMod.Text = mod;
            }
            else if (double.TryParse(TxtBoxWisAd.Text, out _) == false && TxtBoxWisAd.Text != "" && TxtBoxWisAd.Text != "-")
                TxtBoxWisAd.Text = "0";
        }

        private void TxtBoxChaAd_TextChanged(object sender, TextChangedEventArgs e)
        {
            string mod;
            string stat;
            if (double.TryParse(TxtBoxChaAd.Text, out _) == true)
            {
                Update(Convert.ToInt32(TxtBoxCha.Text), Convert.ToInt32(TxtBoxChaAd.Text), out mod, out stat);

                TxtBoxChaTotal.Text = stat;
                TxtChaMod.Text = mod;
            }
            else if (double.TryParse(TxtBoxChaAd.Text, out _) == false && TxtBoxChaAd.Text != "" && TxtBoxChaAd.Text != "-")
                TxtBoxChaAd.Text = "0";
        }

        static void StatUp(bool? checkStandard, bool? checkFrank, int att, int total, string ability, out int attribute, out string message, out int totalout)
        {
            int totalstart = total;
            int max = 0;
            message = "";

            if (checkStandard == true)
            {
                if (att >= 8 && att <= 12)
                    total = total - 1;
                else if (att >= 13 && att <= 14)
                    total = total - 2;
                max = 15;
            }
            else if (checkFrank == true)
            {
                if (att == 6)
                    total = total - 2;
                else if (att >= 7 && att <= 12)
                    total = total - 1;
                else if (att >= 13 && att <= 15)
                    total = total - 2;
                else if (att == 16)
                    total = total - 3;
                max = 17;
            }

            if (att == max)
                message = ("Cannot raise ability over " + max.ToString() + "!");
            else
            {
                if (total < 0)
                {
                    message = "Not enough points!";
                    total = totalstart;
                }
                else
                {
                    att = att + 1;
                    if (totalstart - total == 1)
                        message = ("Raised " + ability + " to " + att + " for " + (totalstart - total) + " point.");
                    else
                        message = ("Raised " + ability + " to " + att + " for " + (totalstart - total) + " points.");
                }
            }
            attribute = att;
            totalout = total;
        }

        static void StatDown(bool? checkStandard, bool? checkFrank, int att, int total, string ability, out int attribute, out string message, out int totalout)
        {
            int totalstart = total;
            int min = 0;
            message = "";

            if (checkStandard == true)
            {
                if (att >= 9 && att <= 13)
                    total = total + 1;
                else if (att >= 14 && att <= 15)
                    total = total + 2;
                min = 8;
            }
            else if (checkFrank == true)
            {
                if (att == 7)
                    total = total + 2;
                else if (att >= 8 && att <= 13)
                    total = total + 1;
                else if (att >= 14 && att <= 16)
                    total = total + 2;
                else if (att == 17)
                    total = total + 3;
                min = 6;
            }

            if (att == min)
                message = ("Cannot lower ability under " + min.ToString() + "!");
            else
            {
                att = att - 1;
                if (total - totalstart == 1)
                    message = ("Lowered " + ability + " to " + att + " for " + (total - totalstart) + " point.");
                else
                    message = ("Lowered " + ability + " to " + att + " for " + (total - totalstart) + " points.");
            }
            attribute = att;
            totalout = total;
        }    
        
        static void Update(int a, int b, out string mod, out string stat)
        {
            int att = (a + b);
            if (att >= 10)
                mod = ("+" + Convert.ToString((att - 10) / 2));
            else if (att == 9)
                mod = "-1";
            else
                mod = Convert.ToString((att - 10) / 2);
            stat = att.ToString();

        }
        public void ZeroCheck()
        {
            if (TxtBoxStrAd.Text == "" || TxtBoxStrAd.Text =="-")
                TxtBoxStrAd.Text = "0";
            if (TxtBoxDexAd.Text == "" || TxtBoxDexAd.Text == "-")
                TxtBoxDexAd.Text = "0";
            if (TxtBoxConAd.Text == "" || TxtBoxConAd.Text == "-")
                TxtBoxConAd.Text = "0";
            if (TxtBoxIntAd.Text == "" || TxtBoxIntAd.Text == "-")
                TxtBoxIntAd.Text = "0";
            if (TxtBoxWisAd.Text == "" || TxtBoxWisAd.Text == "-")
                TxtBoxWisAd.Text = "0";
            if (TxtBoxChaAd.Text == "" || TxtBoxChaAd.Text == "-")
                TxtBoxChaAd.Text = "0";
        }
    }
}
