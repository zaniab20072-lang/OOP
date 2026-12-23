using EZInput;

namespace Game_Project
{
    public partial class Form1 : Form
    {
        // ================= 1. VARIABLES =================

        // ---- Images (ek hi baar load hongi, phir bar bar yahi use hongi) ----
        Image playerShipImg = Properties.Resources.SpaceShip;          // player ka jahaz
        Image enemyShipImg = Properties.Resources.Enemyspaceship;      // enemy ka jahaz
        Image playerBulletImg = Properties.Resources.playerBullet;     // player ki goli
        Image enemyBulletImg = Properties.Resources.Fire_;              // enemy ki goli
        Image rockImg1 = Properties.Resources.meteo01;                 // bara patthar
        Image rockImg2 = Properties.Resources.meteor02;                // grey patthar
        Image rockImg3 = Properties.Resources.meteorSmall01;           // chhota patthar

        // ---- Lists (jo cheezen screen par hain) ----
        List<PictureBox> PlayerFireList = new List<PictureBox>();   // player ki goliyan
        List<PictureBox> EnemyFireList = new List<PictureBox>();    // enemy ki goliyan
        List<PictureBox> RockList = new List<PictureBox>();         // patthar

        // ---- Dono enemy ----
        PictureBox enemy1;
        PictureBox enemy2;
        string enemy1Direction = "MovingRight";
        string enemy2Direction = "MovingLeft";
        bool isEnemy1Live = true;
        bool isEnemy2Live = true;

        // ---- Counters (kitni tick baad nayi cheez banni hai) ----
        int fireDelay = 0;           // player ki goli ke beech ka waqfa
        int enemyFireCounter = 0;    // enemy ki goli ke liye
        int rockCounter = 0;         // patthar ke liye

        // ---- Player aur level ----
        int playerHealth = 100;
        int level;                   // abhi kaun sa level hai
        public bool Won = false;     // Start form ko pata chale jeeti ya haari

        Random rand = new Random();

        // ================= 2. CONSTRUCTOR =================
        public Form1(int gameLevel)
        {
            InitializeComponent();
            GameTheme.Apply(this);
            this.DoubleBuffered = true;

            level = gameLevel;

            // Player ka jahaz lagao
            myPlayer.Image = playerShipImg;

            // Dono enemy bana kar form par lagao
            enemy1 = createEnemy(enemyShipImg);
            enemy2 = createEnemy(enemyShipImg);
            this.Controls.Add(enemy1);
            this.Controls.Add(enemy2);
        }

        // Isko khali rehne do (delete karoge to Designer mein error aa sakta hai)
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // ================= 3. GAME LOOP =================
        private void timer1_Tick(object sender, EventArgs e)
        {
            MovePlayer();                       // player hilao
            FirePlayerBullet();                 // space par goli banao
            MoveUp(PlayerFireList, 20);         // player ki goliyan upar

            MoveEnemies();                      // enemies hilao
            CreateEnemyFire();                  // enemy goli banaye
            MoveDown(EnemyFireList, 10);        // enemy ki goliyan neeche

            CreateRock();                       // patthar banao
            MoveDown(RockList, 6);              // patthar neeche

            CheckBulletHitsEnemy();             // player ki goli enemy ko lagi?
            CheckBulletHitsRock();              // player ki goli patthar ko lagi?
            CheckPlayerHit(EnemyFireList);      // enemy ki goli player ko lagi?
            CheckPlayerHit(RockList);           // patthar player ko laga?

            this.Text = "Health: " + playerHealth;   // title bar mein health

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

        // Space dabane par player ki goli banti hai
        private void FirePlayerBullet()
        {
            fireDelay++;

            // Space dabi ho aur kam az kam 5 tick guzar chuki hon
            if (Keyboard.IsKeyPressed(Key.Space) && fireDelay >= 5)
            {
                fireDelay = 0;

                PictureBox bullet = new PictureBox();
                bullet.Width = 10;
                bullet.Height = 20;
                bullet.BackColor = Color.Transparent;
                bullet.SizeMode = PictureBoxSizeMode.StretchImage;
                bullet.Image = playerBulletImg;

                // Goli player ke beech se nikle
                bullet.Left = myPlayer.Left + (myPlayer.Width / 2) - 5;
                bullet.Top = myPlayer.Top;

                PlayerFireList.Add(bullet);
                this.Controls.Add(bullet);
            }
        }

        // ================= 5. ENEMIES =================

        // Enemy banane ka function
        private PictureBox createEnemy(Image img)
        {
            PictureBox pbEnemy = new PictureBox();

            // Enemy ki size khud rakho (image kitni bhi bari ho)
            pbEnemy.Width = 80;
            pbEnemy.Height = 80;
            pbEnemy.SizeMode = PictureBoxSizeMode.Zoom;    // shakal na bigre
            pbEnemy.BackColor = Color.Transparent;
            pbEnemy.Image = img;

            // Form ke andar random jagah
            int maxLeft = this.ClientSize.Width - pbEnemy.Width;
            pbEnemy.Left = rand.Next(30, maxLeft);
            pbEnemy.Top = rand.Next(5, 60);

            return pbEnemy;
        }

        // Sirf zinda enemies hilao
        private void MoveEnemies()
        {
            if (isEnemy1Live)
            {
                moveEnemy(enemy1, ref enemy1Direction);
            }
            if (isEnemy2Live)
            {
                moveEnemy(enemy2, ref enemy2Direction);
            }
        }

        // Enemy left se right aur right se left chalta hai
        private void moveEnemy(PictureBox enemy, ref string enemyDirection)
        {
            if (enemyDirection == "MovingRight")
            {
                enemy.Left += 10;
            }
            if (enemyDirection == "MovingLeft")
            {
                enemy.Left -= 10;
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

        // Har 30 tick baad zinda enemies goli chalate hain
        private void CreateEnemyFire()
        {
            enemyFireCounter++;
            if (enemyFireCounter < 30)
            {
                return;
            }
            enemyFireCounter = 0;

            if (isEnemy1Live)
            {
                AddEnemyFire(enemy1);
            }
            if (isEnemy2Live)
            {
                AddEnemyFire(enemy2);
            }
        }

        private void AddEnemyFire(PictureBox enemy)
        {
            PictureBox fire = new PictureBox();
            fire.Width = 10;
            fire.Height = 20;
            fire.BackColor = Color.Transparent;
            fire.SizeMode = PictureBoxSizeMode.StretchImage;
            fire.Image = enemyBulletImg;

            // Goli enemy ke neeche beech se nikle
            fire.Left = enemy.Left + (enemy.Width / 2) - 5;
            fire.Top = enemy.Bottom;

            EnemyFireList.Add(fire);
            this.Controls.Add(fire);
        }

        // ================= 6. ROCKS (patthar) =================
        private void CreateRock()
        {
            rockCounter++;
            if (rockCounter < 50)       // 50 tick baad ek patthar
            {
                return;
            }
            rockCounter = 0;

            // Teen mein se random ek image chuno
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
            rock.Width = 50;
            rock.Height = 50;
            rock.BackColor = Color.Transparent;
            rock.SizeMode = PictureBoxSizeMode.StretchImage;
            rock.Image = img;

            rock.Left = rand.Next(0, this.ClientSize.Width - rock.Width);
            rock.Top = 0;

            RockList.Add(rock);
            this.Controls.Add(rock);
        }

        // ================= 7. MOVE (upar / neeche) =================

        // List ki cheezen upar bhejo, screen se nikal jayen to hatao
        private void MoveUp(List<PictureBox> list, int speed)
        {
            // Loop peeche se aage chalta hai taake remove karte waqt koi cheez skip na ho
            for (int i = list.Count - 1; i >= 0; i--)
            {
                list[i].Top -= speed;

                if (list[i].Bottom < 0)
                {
                    RemoveFromList(list, i);
                }
            }
        }

        // List ki cheezen neeche bhejo, screen se nikal jayen to hatao
        private void MoveDown(List<PictureBox> list, int speed)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                list[i].Top += speed;

                if (list[i].Top > this.ClientSize.Height)
                {
                    RemoveFromList(list, i);
                }
            }
        }

        // ================= 8. COLLISION (takrao) =================

        // Player ki goli enemy ko lage
        private void CheckBulletHitsEnemy()
        {
            for (int i = PlayerFireList.Count - 1; i >= 0; i--)
            {
                bool hit = false;

                if (isEnemy1Live && PlayerFireList[i].Bounds.IntersectsWith(enemy1.Bounds))
                {
                    DestroyEnemy(enemy1);
                    isEnemy1Live = false;
                    hit = true;
                }
                else if (isEnemy2Live && PlayerFireList[i].Bounds.IntersectsWith(enemy2.Bounds))
                {
                    DestroyEnemy(enemy2);
                    isEnemy2Live = false;
                    hit = true;
                }

                // Goli ne enemy ko maara to goli bhi khatam
                if (hit)
                {
                    RemoveFromList(PlayerFireList, i);
                }
            }
        }

        // Player ki goli patthar ko lage
        private void CheckBulletHitsRock()
        {
            for (int i = RockList.Count - 1; i >= 0; i--)
            {
                for (int j = PlayerFireList.Count - 1; j >= 0; j--)
                {
                    if (RockList[i].Bounds.IntersectsWith(PlayerFireList[j].Bounds))
                    {
                        RemoveFromList(RockList, i);          // patthar khatam
                        RemoveFromList(PlayerFireList, j);    // goli khatam
                        System.Media.SystemSounds.Asterisk.Play();
                        break;      // patthar hat gaya, ab aage nahi dekhna
                    }
                }
            }
        }

        // Enemy ki goli ya patthar player ko lage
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

        // ================= 9. HELPER =================

        // Kisi bhi list se ek cheez poori tarah hatao (3 jagah se)
        private void RemoveFromList(List<PictureBox> list, int index)
        {
            PictureBox p = list[index];
            this.Controls.Remove(p);    // 1. screen se
            p.Dispose();                // 2. RAM se
            list.RemoveAt(index);       // 3. list se
        }

        // ================= 10. WIN / GAME OVER =================
        private void CheckWin()
        {
            if (isEnemy1Live == false && isEnemy2Live == false)
            {
                timer1.Enabled = false;
                Won = true;
                this.Close();
            }
        }

        private void CheckGameOver()
        {
            if (playerHealth <= 0)
            {
                timer1.Enabled = false;
                MessageBox.Show("Game Over");
                this.Close();
            }
        }
    }
}