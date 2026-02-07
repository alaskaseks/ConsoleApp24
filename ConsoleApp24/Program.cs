using System;
using System.Timers;
using System.Windows.Forms;

namespace ConsoleApp24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tamagotchi pet = new Tamagotchi();
            pet.Start();

            while (pet.Alive)
            {
                System.Threading.Thread.Sleep(100);
            }
        }
    }

    public class Tamagotchi
    {
        private string[] _requests = { "Feed me", "Walk me", "Sleep", "Heal me", "Play with me" };
        private Random _rnd = new();
        private readonly Timer _timer;
        private string _lastRequest = "";
        private uint _ignored = 0;
        private bool _sick = false;

        public bool Alive { get; private set; } = true;

        public Tamagotchi()
        {
            _timer = new Timer(4000);
            _timer.Elapsed += Tick;
        }

        public void Start()
        {
            ShowPet("normal");
            _timer.Start();
        }

        private void Tick(object? sender, ElapsedEventArgs e)
        {
            if (!Alive) return;

            if (_sick)
            {
                ShowPet("sick");
                var r = MessageBox.Show("🤒 I am sick! Heal me?", "Tamagotchi", MessageBoxButtons.YesNo);
                if (r == DialogResult.Yes)
                {
                    _sick = false;
                    _ignored = 0;
                }
                else
                {
                    Die();
                }
                return;
            }

            string request;
            do
            {
                request = _requests[_rnd.Next(_requests.Length)];
            } while (request == _lastRequest);

            _lastRequest = request;

            ShowPet("normal");

            var response = MessageBox.Show($"🐾 My request: {request}", "Tamagotchi", MessageBoxButtons.YesNo);

            if (response == DialogResult.No)
            {
                _ignored++;
                if (_ignored >= 3)
                    _sick = true;
            }
            else
            {
                _ignored = 0;
            }
        }

        private void Die()
        {
            Alive = false;
            _timer.Stop();
            ShowPet("dead");
            MessageBox.Show("💀 Tamagotchi has died...", "Tamagotchi");
        }

        private void ShowPet(string state)
        {
            Console.Clear();

            if (state == "normal")
            {
                Console.WriteLine("   /\\_/\\");
                Console.WriteLine("  ( o.o )");
                Console.WriteLine("   > ^ <");
                Console.WriteLine("  /|     |\\");
                Console.WriteLine(" / |_____| \\");
                Console.WriteLine("    /   \\");
                Console.WriteLine("   /_____\\");

            }
            else if (state == "sick")
            {
                Console.WriteLine("   /\\_/\\");
                Console.WriteLine("  ( x.x )");
                Console.WriteLine("   > ~ <");
                Console.WriteLine("  /|     |\\");
                Console.WriteLine(" / |_____| \\");
                Console.WriteLine("    /   \\");
                Console.WriteLine("   /_____\\");

            }
            else if (state == "dead")
            {
                Console.WriteLine("   /\\_/\\");
                Console.WriteLine("  ( X.X )");
                Console.WriteLine("    ___");
                Console.WriteLine("   / R.I.P \\");
            }
        }
    }
}
