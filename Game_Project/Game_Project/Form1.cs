using EZInput;

namespace Game_Project
{
    public partial class Form1 : Form
    {
        // ================= 1. VARIABLES (sab se upar) =================

        // Player ki goliyon (bullets) ki list
        List<PictureBox> FireList = new List<PictureBox>();

        // Images ek hi baar load hongi, phir bar bar yahi use hongi
        Image fireImg = Properties.Resources.Fire_;           // Fire nazar aaye to Fire likho
        Image enemyFireImg1 = Properties.Resources.enemyLaser01;
        Image enemyFireImg2 = Properties.Resources.enemyLazer02;
        Image rockImg1 = Properties.Resources.meteo01;
        Image rockImg2 = Properties.Resources.meteor02;
        Image rockImg3 = Properties.Resources.meteorSmall01;

        int fireDelay = 0;    // goli ke beech ka waqfa

        // Dono enemy
        PictureBox enemyBlack;
        PictureBox enemyBlue;

        // Enemy kis taraf ja raha hai
        string enemyBlackDirection = "MovingRight";
        string enemyBlueDirection = "MovingLeft";

        // Enemy zinda hai ya nahi
        bool isBlackLive = true;
        bool isBlueLive = true;

        // Enemy ki random jagah chunne ke liye
        Random rand = new Random();

        // Enemy ki goliyan aur patthar (rocks) ki lists
        List<PictureBox> EnemyFireList = new List<PictureBox>();
        List<PictureBox> RockList = new List<PictureBox>();

        // Counter: kitni tick baad nayi cheez banni hai
        int enemyFireCounter = 0;
        int rockCounter = 0;

        // Player ki health
        int playerHealth = 100;

        public bool Won = false;    // start form ko pata chale jeeti ya haari
        int level;                  // abhi kaun sa level hai

        // ================= 2. CONSTRUCTOR =================
        public Form1(int gameLevel)
        {
            InitializeComponent();
            GameTheme.Apply(this);
            this.DoubleBuffered = true;
            level = gameLevel;
            // Game shuru hote hi dono enemy bana kar form par lagao
            enemyBlack = createEnemy(Properties.Resources.enemyBlack);
            enemyBlue = createEnemy(Properties.Resources.enemyBlue);
            this.Controls.Add(enemyBlack);
            this.Controls.Add(enemyBlue);
        }

        // Agar tumhare paas Form1_Load pehle se hai to isko yunhi khali rehne do
        // (delete karoge to Designer file mein error aa sakta hai)
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // ================= 3. GAME LOOP (timer ka Tick) =================
        // Har tick par ye 6 kaam ek ek karke hote hain
        private void timer1_Tick(object sender, EventArgs e)
        {
            MovePlayer();            // player ko hilao
            FireBullet();            // space par goli banao
            MoveBullets();           // goliyan upar bhejo, bahar jaane par hatao
            MoveEnemies();           // zinda enemies ko hilao
            CheckBulletHitsEnemy();  // goli enemy ko lagi?
                                     // ---- naya hissa ----
            CreateEnemyFire();                        // enemy goli banaye
            CreateRock();                             // patthar gire
            MoveDown(EnemyFireList, 10);              // enemy ki goliyan neeche
            MoveDown(RockList, 6);                    // patthar neeche
            CheckBulletHitsRock();                    // <-- ye nayi line
            CheckPlayerHit(EnemyFireList);            // goli player ko lagi?
            CheckPlayerHit(RockList);                 // patthar player ko laga?
            this.Text = "Health: " + playerHealth;    // title bar mein health

            CheckWin();
            CheckGameOver();
        }

        // ================= 4. PLAYER =================
        private void MovePlayer()
        {
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                myPlayer.Left -= 10;
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                myPlayer.Left += 10;
            }
            if (Keyboard.IsKeyPressed(Key.UpArrow))
            {
                myPlayer.Top -= 10;
            }
            if (Keyboard.IsKeyPressed(Key.DownArrow))
            {
                myPlayer.Top += 10;
            }
        }

        // ================= 5. BULLETS =================

        // Space dabane par nayi goli banti hai
        private void FireBullet()
        {
            fireDelay++;    // har tick par barhao

            // Space dabi ho aur kam az kam 5 tick guzar chuki hon
            if (Keyboard.IsKeyPressed(Key.Space) && fireDelay >= 5)
            {
                fireDelay = 0;

                PictureBox Fire = new PictureBox();
                Fire.Width = 10;
                Fire.Height = 20;
                Fire.BackColor = Color.Transparent;
                Fire.SizeMode = PictureBoxSizeMode.StretchImage;
                Fire.Image = fireImg;

                Fire.Left = myPlayer.Left + (myPlayer.Width / 2) - 5;
                Fire.Top = myPlayer.Top;

                FireList.Add(Fire);
                this.Controls.Add(Fire);
            }
        }

        // Goliyan upar bhejo, aur jo screen se nikal jayen unhe hata do
        private void MoveBullets()
        {
            // Loop peeche se aage (Count-1 se 0 tak) chalta hai.
            // Is se remove karte waqt koi goli skip nahi hoti.
            for (int i = FireList.Count - 1; i >= 0; i--)
            {
                FireList[i].Top -= 20;

                // Poori goli screen ke upar se nikal gayi
                if (FireList[i].Bottom < 0)
                {
                    RemoveBullet(i);
                }
            }
        }

        // Ek goli ko poori tarah khatam karta hai (3 jagah se)
        private void RemoveBullet(int index)
        {
            PictureBox bullet = FireList[index];
            this.Controls.Remove(bullet);   // 1. form (screen) se hatao
            bullet.Dispose();               // 2. memory (RAM) khali karo
            FireList.RemoveAt(index);       // 3. list se hatao
        }

        // ================= 6. ENEMIES =================

        // Enemy banane ka function
        private PictureBox createEnemy(Image img)
        {
            PictureBox pbEnemy = new PictureBox();

            // Enemy form ke andar hi aaye (right kinare se bahar nahi)
            int left = rand.Next(30, this.ClientSize.Width - img.Width);
            int top = rand.Next(5, img.Height + 20);

            pbEnemy.Left = left;
            pbEnemy.Top = top;
            pbEnemy.Height = img.Height;
            pbEnemy.Width = img.Width;
            pbEnemy.BackColor = Color.Transparent;
            pbEnemy.Image = img;
            return pbEnemy;
        }

        // Sirf zinda enemies hilao
        private void MoveEnemies()
        {
            if (isBlackLive)
            {
                moveEnemy(enemyBlack, ref enemyBlackDirection);
            }
            if (isBlueLive)
            {
                moveEnemy(enemyBlue, ref enemyBlueDirection);
            }
        }

        // Enemy left se right aur right se left chalta hai
        private void moveEnemy(PictureBox enemy, ref string enemyDirection)
        {
            if (enemyDirection == "MovingRight")
            {
                enemy.Left = enemy.Left + 10;
            }
            if (enemyDirection == "MovingLeft")
            {
                enemy.Left = enemy.Left - 10;
            }
            if ((enemy.Left + enemy.Width) > this.ClientSize.Width)
            {
                enemyDirection = "MovingLeft";
            }
            if (enemy.Left <= 2)
            {
                enemyDirection = "MovingRight";
            }
        }

        // Enemy ko form aur memory se hatao, aur sound bajao
        private void DestroyEnemy(PictureBox enemy)
        {
            this.Controls.Remove(enemy);
            enemy.Dispose();
            System.Media.SystemSounds.Exclamation.Play();   // destroy sound
        }

        // ================= 7. COLLISION (takrao) =================
        private void CheckBulletHitsEnemy()
        {
            // Har goli ko dekho (peeche se aage, taake remove karna safe ho)
            for (int i = FireList.Count - 1; i >= 0; i--)
            {
                bool hit = false;   // is goli ne kisi ko maara?

                if (isBlackLive && FireList[i].Bounds.IntersectsWith(enemyBlack.Bounds))
                {
                    DestroyEnemy(enemyBlack);
                    isBlackLive = false;
                    hit = true;
                }
                else if (isBlueLive && FireList[i].Bounds.IntersectsWith(enemyBlue.Bounds))
                {
                    DestroyEnemy(enemyBlue);
                    isBlueLive = false;
                    hit = true;
                }

                // Goli ne enemy ko maara to goli bhi khatam
                if (hit)
                {
                    RemoveBullet(i);
                }
            }
        }

        // ---------- Enemy ki fire ----------
        private void CreateEnemyFire()
        {
            enemyFireCounter++;
            if (enemyFireCounter < 30)
            {
                return;
            }
            enemyFireCounter = 0;

            if (isBlackLive)
            {
                AddEnemyFire(enemyBlack, enemyFireImg1);   // black ki goli
            }
            if (isBlueLive)
            {
                AddEnemyFire(enemyBlue, enemyFireImg2);    // blue ki goli
            }
        }

        // Ab ye function goli ki image bhi leta hai
        private void AddEnemyFire(PictureBox enemy, Image img)
        {
            PictureBox fire = new PictureBox();
            fire.Width = 10;
            fire.Height = 20;
            fire.BackColor = Color.Transparent;
            fire.SizeMode = PictureBoxSizeMode.StretchImage;
            fire.Image = img;

            fire.Left = enemy.Left + (enemy.Width / 2) - 5;
            fire.Top = enemy.Bottom;

            EnemyFireList.Add(fire);
            this.Controls.Add(fire);
        }

        // ---------- Rocks (patthar) ----------
        private void CreateRock()
        {
            rockCounter++;
            if (rockCounter < 50)
            {
                return;
            }
            rockCounter = 0;

            // 0, 1 ya 2 random chuno, us se rock ki image chuno
            int pick = rand.Next(0, 3);
            Image img;
            if (pick == 0)
            {
                img = rockImg1;
            }
            else if (pick == 1)
            {
                img = rockImg2;
            }
            else
            {
                img = rockImg3;
            }

            PictureBox rock = new PictureBox();
            rock.Width = img.Width;       // rock apni asli size mein aaye
            rock.Height = img.Height;
            rock.BackColor = Color.Transparent;
            rock.SizeMode = PictureBoxSizeMode.StretchImage;
            rock.Image = img;

            rock.Left = rand.Next(0, this.ClientSize.Width - rock.Width);
            rock.Top = 0;

            RockList.Add(rock);
            this.Controls.Add(rock);
        }

        // ---------- Kisi bhi list ko neeche bhejo, bahar jaye to hatao ----------
        private void MoveDown(List<PictureBox> list, int speed)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                list[i].Top += speed;

                // Screen ke neeche se nikal gaya
                if (list[i].Top > this.ClientSize.Height)
                {
                    RemoveFromList(list, i);
                }
            }
        }

        // ---------- Player ko lagne ka check ----------
        private void CheckPlayerHit(List<PictureBox> list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i].Bounds.IntersectsWith(myPlayer.Bounds))
                {
                    RemoveFromList(list, i);                    // cheez khatam
                    playerHealth -= 10;                         // health kam
                    System.Media.SystemSounds.Hand.Play();      // blast sound
                }
            }
        }

        // ---------- Kisi bhi list se ek cheez poori tarah hatao ----------
        private void RemoveFromList(List<PictureBox> list, int index)
        {
            PictureBox p = list[index];
            this.Controls.Remove(p);    // screen se
            p.Dispose();                // RAM se
            list.RemoveAt(index);       // list se
        }

        // Player ki goli rock ko lage to dono khatam
        private void CheckBulletHitsRock()
        {
            // Pehle har rock dekho
            for (int i = RockList.Count - 1; i >= 0; i--)
            {
                // Phir us rock ke liye har goli dekho
                for (int j = FireList.Count - 1; j >= 0; j--)
                {
                    if (RockList[i].Bounds.IntersectsWith(FireList[j].Bounds))
                    {
                        RemoveFromList(RockList, i);    // rock khatam
                        RemoveBullet(j);                // goli khatam
                        System.Media.SystemSounds.Asterisk.Play();   // rock tootne ki awaz
                        break;                          // rock hat gaya, ab is ke liye aage nahi dekhna
                    }
                }
            }
        }

        // ---------- Game haarna ----------
        private void CheckGameOver()
        {
            if (playerHealth <= 0)
            {
                timer1.Enabled = false;
                MessageBox.Show("Game Over");
                this.Close();
            }
        }

        // ================= 8. GAME JEETNA =================
        private void CheckWin()
        {
            if (isBlackLive == false && isBlueLive == false)
            {
                timer1.Enabled = false;
                Won = true;           // naya
                this.Close();
            }
        }
    }
}