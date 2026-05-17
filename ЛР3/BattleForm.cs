using System;
using System.Drawing;
using System.Windows.Forms;

namespace HeroTrainingApp
{
    public partial class BattleForm : Form
    {
        private int heroStrength;
        private int heroAgility;
        private int bossHealth = 100;
        private int maxBossHealth = 100;
        private Random rnd = new Random();

        private PictureBox picHero, picBoss;
        private Label lblHeroStats, lblBossHealth, lblDamageInfo;
        private Button btnAttack;
        private ProgressBar bossHealthBar;
        private RichTextBox txtBattleLog;
        private int hitCount = 0;

        public BattleForm(int strength, int agility)
        {
            heroStrength = strength;
            heroAgility = agility;
            InitializeComponent();
            SetupUI();
            UpdateUI();
        }

        private void SetupUI()
        {
            this.Text = "⚔️ АРЕНА - БИТВА С БОССОМ ⚔️";
            this.Size = new Size(700, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.DimGray;

            // Герой (синий квадрат)
            picHero = new PictureBox()
            {
                Location = new Point(50, 50),
                Size = new Size(100, 100),
                BackColor = Color.Blue,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Босс (красный квадрат)
            picBoss = new PictureBox()
            {
                Location = new Point(500, 50),
                Size = new Size(120, 120),
                BackColor = Color.Red,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Метки
            Label lblHero = new Label()
            {
                Text = "ГЕРОЙ",
                Location = new Point(70, 160),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };

            Label lblBoss = new Label()
            {
                Text = "БОСС",
                Location = new Point(540, 180),
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.OrangeRed,
                AutoSize = true
            };

            // Статистика героя
            lblHeroStats = new Label()
            {
                Location = new Point(50, 200),
                Size = new Size(200, 80),
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(64, 64, 64)
            };

            // Здоровье босса
            lblBossHealth = new Label()
            {
                Location = new Point(500, 210),
                Size = new Size(150, 30),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Text = $"Здоровье: {bossHealth}/{maxBossHealth}"
            };

            // Полоска здоровья босса
            bossHealthBar = new ProgressBar()
            {
                Location = new Point(500, 245),
                Size = new Size(150, 20),
                Minimum = 0,
                Maximum = maxBossHealth,
                Value = bossHealth,
                ForeColor = Color.Red
            };

            // Информация об уроне
            lblDamageInfo = new Label()
            {
                Location = new Point(250, 50),
                Size = new Size(200, 60),
                Font = new Font("Arial", 10),
                ForeColor = Color.Yellow,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Кнопка атаки
            btnAttack = new Button()
            {
                Text = "💥 УДАРИТЬ 💥",
                Location = new Point(250, 400),
                Size = new Size(180, 60),
                BackColor = Color.Orange,
                Font = new Font("Arial", 14, FontStyle.Bold)
            };
            btnAttack.Click += BtnAttack_Click;

            // Лог боя
            txtBattleLog = new RichTextBox()
            {
                Location = new Point(50, 310),
                Size = new Size(600, 80),
                ReadOnly = true,
                Font = new Font("Consolas", 9),
                BackColor = Color.Black,
                ForeColor = Color.LightGreen
            };

            this.Controls.Add(picHero);
            this.Controls.Add(picBoss);
            this.Controls.Add(lblHero);
            this.Controls.Add(lblBoss);
            this.Controls.Add(lblHeroStats);
            this.Controls.Add(lblBossHealth);
            this.Controls.Add(bossHealthBar);
            this.Controls.Add(lblDamageInfo);
            this.Controls.Add(btnAttack);
            this.Controls.Add(txtBattleLog);
        }

        private void UpdateUI()
        {
            lblHeroStats.Text = $"📊 ХАРАКТЕРИСТИКИ\n\n💪 Сила: {heroStrength}\n🏃 Ловкость: {heroAgility}\n⚔️ Урон: {heroStrength * 2}\n🎯 Крит шанс: {heroAgility}%";
            lblBossHealth.Text = $"Здоровье: {bossHealth}/{maxBossHealth}";
            bossHealthBar.Value = bossHealth;
        }

        private void BtnAttack_Click(object sender, EventArgs e)
        {
            hitCount++;
            int baseDamage = heroStrength * 2;
            int finalDamage = baseDamage;
            bool isCritical = false;

            // Расчет критического удара
            int critChance = Math.Min(heroAgility, 95); // Максимум 95% шанс крита
            int roll = rnd.Next(1, 101);

            if (roll <= critChance)
            {
                finalDamage = baseDamage * 2;
                isCritical = true;
            }

            bossHealth -= finalDamage;
            if (bossHealth < 0) bossHealth = 0;

            // Анимация урона
            lblDamageInfo.Text = isCritical ? $"💢 КРИТИЧЕСКИЙ УДАР! 💢\n-{finalDamage} урона!" : $"💥 Урон: -{finalDamage} HP";
            lblDamageInfo.ForeColor = isCritical ? Color.Red : Color.Yellow;

            // Запись в лог
            string logEntry = $"[Удар #{hitCount}] ";
            logEntry += isCritical ? "🔥 КРИТИЧЕСКИЙ! 🔥 " : "";
            logEntry += $"Урон: {baseDamage} → {finalDamage} | Здоровье босса: {bossHealth}/{maxBossHealth}";

            txtBattleLog.AppendText(logEntry + "\n");
            txtBattleLog.ScrollToCaret();

            UpdateUI();

            // Проверка победы
            if (bossHealth <= 0)
            {
                btnAttack.Enabled = false;
                MessageBox.Show($"🎉 ПОБЕДА! 🎉\n\nВы победили босса за {hitCount} ударов!\n\nСлава герою!",
                    "Победа!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                // Анимация дрожания босса
                Point originalPos = picBoss.Location;
                picBoss.Location = new Point(originalPos.X + 5, originalPos.Y);
                System.Threading.Thread.Sleep(50);
                picBoss.Location = originalPos;
            }
        }
    }
}