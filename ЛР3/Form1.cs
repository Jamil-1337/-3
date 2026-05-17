using System;
using System.Drawing;
using System.Windows.Forms;

namespace HeroTrainingApp
{
    public partial class Form1 : Form
    {
        // Характеристики героя
        private int strength = 5;
        private int agility = 5;
        private int gold = 50;
        private int energy = 100;

        // Таймер для энергии
        private Timer energyTimer;

        // Элементы управления
        private Label lblStrengthValue, lblAgilityValue, lblGoldValue, lblEnergyValue;
        private Button btnTrain, btnWork, btnFight, btnBuy;
        private ComboBox cmbShop;
        private Label lblSelectedPrice;

        // Класс для товаров
        private class ShopItem
        {
            public string Name { get; set; }
            public int Price { get; set; }
            public string Stat { get; set; }
            public int Bonus { get; set; }

            public override string ToString()
            {
                return $"{Name} - {Price} золота (+{Bonus} к {GetStatName()})";
            }

            private string GetStatName()
            {
                return Stat == "strength" ? "Силе" : "Ловкости";
            }
        }

        private ShopItem[] shopItems = new ShopItem[]
        {
            new ShopItem { Name = "Гантели", Price = 30, Stat = "strength", Bonus = 5 },
            new ShopItem { Name = "Витамины", Price = 20, Stat = "agility", Bonus = 5 },
            new ShopItem { Name = "Тренажер", Price = 50, Stat = "strength", Bonus = 10 },
            new ShopItem { Name = "Энергетик", Price = 15, Stat = "agility", Bonus = 3 }
        };

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            StartEnergyTimer();
            UpdateStatsDisplay();
        }

        private void SetupUI()
        {
            this.Text = "Тренировка Героя";
            this.Size = new Size(550, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightGray;

            // Заголовок
            Label lblTitle = new Label()
            {
                Text = "⚔️ ТРЕНИРОВОЧНЫЙ ЗАЛ ⚔️",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Location = new Point(130, 20),
                AutoSize = true,
                ForeColor = Color.DarkBlue
            };

            // Панель статистики
            GroupBox gbStats = new GroupBox()
            {
                Text = "Характеристики героя",
                Location = new Point(30, 70),
                Size = new Size(300, 150),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            Label lblStrength = new Label() { Text = "💪 Сила:", Location = new Point(20, 30), Size = new Size(100, 25), Font = new Font("Arial", 11) };
            Label lblAgility = new Label() { Text = "🏃 Ловкость:", Location = new Point(20, 60), Size = new Size(100, 25), Font = new Font("Arial", 11) };
            Label lblGold = new Label() { Text = "💰 Золото:", Location = new Point(20, 90), Size = new Size(100, 25), Font = new Font("Arial", 11) };
            Label lblEnergy = new Label() { Text = "⚡ Энергия:", Location = new Point(20, 120), Size = new Size(100, 25), Font = new Font("Arial", 11) };

            lblStrengthValue = new Label() { Text = strength.ToString(), Location = new Point(140, 30), Size = new Size(100, 25), Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.DarkGreen };
            lblAgilityValue = new Label() { Text = agility.ToString(), Location = new Point(140, 60), Size = new Size(100, 25), Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.DarkGreen };
            lblGoldValue = new Label() { Text = gold.ToString(), Location = new Point(140, 90), Size = new Size(100, 25), Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.Goldenrod };
            lblEnergyValue = new Label() { Text = energy.ToString(), Location = new Point(140, 120), Size = new Size(100, 25), Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.DarkRed };

            gbStats.Controls.Add(lblStrength);
            gbStats.Controls.Add(lblAgility);
            gbStats.Controls.Add(lblGold);
            gbStats.Controls.Add(lblEnergy);
            gbStats.Controls.Add(lblStrengthValue);
            gbStats.Controls.Add(lblAgilityValue);
            gbStats.Controls.Add(lblGoldValue);
            gbStats.Controls.Add(lblEnergyValue);

            // Кнопки действий
            btnTrain = new Button()
            {
                Text = "🏋️ Тренироваться (+1 Сила)",
                Location = new Point(350, 80),
                Size = new Size(170, 45),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnTrain.Click += BtnTrain_Click;

            btnWork = new Button()
            {
                Text = "💼 Работать (+10 Золота)",
                Location = new Point(350, 140),
                Size = new Size(170, 45),
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnWork.Click += BtnWork_Click;

            // Магазин
            GroupBox gbShop = new GroupBox()
            {
                Text = "Магазин",
                Location = new Point(30, 240),
                Size = new Size(490, 150),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            Label lblShopItems = new Label()
            {
                Text = "Предметы:",
                Location = new Point(20, 30),
                Size = new Size(70, 25),
                Font = new Font("Arial", 10)
            };

            cmbShop = new ComboBox()
            {
                Location = new Point(100, 30),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10)
            };

            foreach (var item in shopItems)
            {
                cmbShop.Items.Add(item);
            }
            cmbShop.SelectedIndex = 0;
            cmbShop.SelectedIndexChanged += CmbShop_SelectedIndexChanged;

            Label lblPrice = new Label()
            {
                Text = "Цена:",
                Location = new Point(20, 70),
                Size = new Size(50, 25),
                Font = new Font("Arial", 10)
            };

            lblSelectedPrice = new Label()
            {
                Text = shopItems[0].Price.ToString(),
                Location = new Point(80, 70),
                Size = new Size(60, 25),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Goldenrod
            };

            btnBuy = new Button()
            {
                Text = "КУПИТЬ",
                Location = new Point(170, 65),
                Size = new Size(100, 35),
                BackColor = Color.Gold,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnBuy.Click += BtnBuy_Click;

            gbShop.Controls.Add(lblShopItems);
            gbShop.Controls.Add(cmbShop);
            gbShop.Controls.Add(lblPrice);
            gbShop.Controls.Add(lblSelectedPrice);
            gbShop.Controls.Add(btnBuy);

            // Кнопка "В бой!"
            btnFight = new Button()
            {
                Text = "⚔️ В БОЙ! ⚔️",
                Location = new Point(150, 420),
                Size = new Size(250, 60),
                BackColor = Color.Red,
                ForeColor = Color.White,
                Font = new Font("Arial", 16, FontStyle.Bold)
            };
            btnFight.Click += BtnFight_Click;

            // Добавляем все элементы на форму
            this.Controls.Add(lblTitle);
            this.Controls.Add(gbStats);
            this.Controls.Add(btnTrain);
            this.Controls.Add(btnWork);
            this.Controls.Add(gbShop);
            this.Controls.Add(btnFight);
        }

        private void StartEnergyTimer()
        {
            energyTimer = new Timer();
            energyTimer.Interval = 1000;
            energyTimer.Tick += EnergyTimer_Tick;
            energyTimer.Start();
        }

        private void EnergyTimer_Tick(object sender, EventArgs e)
        {
            if (energy > 0)
            {
                energy--;
                UpdateStatsDisplay();

                if (energy == 0)
                {
                    btnTrain.Enabled = false;
                    btnTrain.BackColor = Color.Gray;
                    MessageBox.Show("⚠️ Энергия закончилась! Подождите, она восстановится.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (energy < 100)
            {
                energy++;
                UpdateStatsDisplay();

                if (energy == 1 && !btnTrain.Enabled)
                {
                    btnTrain.Enabled = true;
                    btnTrain.BackColor = Color.LightGreen;
                }
            }
        }

        private void UpdateStatsDisplay()
        {
            lblStrengthValue.Text = strength.ToString();
            lblAgilityValue.Text = agility.ToString();
            lblGoldValue.Text = gold.ToString();
            lblEnergyValue.Text = energy.ToString();
        }

        private void BtnTrain_Click(object sender, EventArgs e)
        {
            if (energy <= 0)
            {
                MessageBox.Show("Недостаточно энергии! Отдохните немного.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            strength++;
            energy -= 5;
            if (energy < 0) energy = 0;

            UpdateStatsDisplay();
            MessageBox.Show($"✅ Тренировка прошла успешно!\n\nСила: {strength}\nОсталось энергии: {energy}",
                "Тренировка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnWork_Click(object sender, EventArgs e)
        {
            gold += 10;
            UpdateStatsDisplay();
            MessageBox.Show($"💰 Вы заработали 10 золота!\n\nВсего золота: {gold}", "Работа",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CmbShop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbShop.SelectedItem is ShopItem selected)
            {
                lblSelectedPrice.Text = selected.Price.ToString();
            }
        }

        private void BtnBuy_Click(object sender, EventArgs e)
        {
            if (cmbShop.SelectedItem is ShopItem selected)
            {
                if (gold >= selected.Price)
                {
                    gold -= selected.Price;

                    if (selected.Stat == "strength")
                    {
                        strength += selected.Bonus;
                        MessageBox.Show($"✅ Вы купили {selected.Name}!\n\n💪 Сила +{selected.Bonus} (теперь: {strength})\n💰 Осталось золота: {gold}",
                            "Покупка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        agility += selected.Bonus;
                        MessageBox.Show($"✅ Вы купили {selected.Name}!\n\n🏃 Ловкость +{selected.Bonus} (теперь: {agility})\n💰 Осталось золота: {gold}",
                            "Покупка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    UpdateStatsDisplay();
                }
                else
                {
                    MessageBox.Show($"❌ Недостаточно золота!\n\nНужно: {selected.Price}\nУ вас: {gold}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnFight_Click(object sender, EventArgs e)
        {
            energyTimer.Stop();
            BattleForm battleForm = new BattleForm(strength, agility);
            battleForm.ShowDialog();
            energyTimer.Start();
        }
    }
}